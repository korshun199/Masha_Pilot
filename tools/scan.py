#!/usr/bin/env python3
"""Создать указатель пользовательских событий Mission Planner без изменения исходников."""

import argparse
import json
import re
import subprocess
import sys
import xml.etree.ElementTree as ET
from collections import Counter
from pathlib import Path

# Пути относятся к отдельному локальному проекту, а не к Windows-копии.
PROJECT = Path(__file__).resolve().parents[1]
SOURCE = PROJECT / "MissionPlanner"
OUTPUT = PROJECT / "docs"
EVENT = re.compile(
    r"(?P<control>(?:this\.)?[\w.]+)\."
    r"(?P<event>Click|DoubleClick|LinkClicked|CheckedChanged|"
    r"SelectedIndexChanged|ValueChanged|CellClick|CellContentClick|"
    r"CellDoubleClick|KeyDown|KeyUp|MouseClick|MouseDoubleClick)\s*\+="
)
HANDLER = re.compile(r"\(\s*(?:this\.)?(\w+)\s*\)\s*;")


def git(*args):
    """Прочитать данные checkout и явно сообщить об ошибке Git."""
    result = subprocess.run(
        ["git", "-C", str(SOURCE), *args], capture_output=True, check=False
    )
    if result.returncode:
        raise RuntimeError(result.stderr.decode("utf-8", "replace").strip())
    return result.stdout.decode("utf-8", "surrogateescape")


def resources(designer):
    """Извлечь подписи элементов из ресурсов; неоднозначности не разрешать."""
    # Русский перевод может быть неполным, поэтому основа — обычный resx.
    stem = re.sub(r"\.designer\.cs$", "", str(designer), flags=re.IGNORECASE)
    labels = {}
    issues = []
    for suffix in (".resx", ".ru-RU.resx"):
        path = Path(stem + suffix)
        if not path.is_file():
            continue
        try:
            tree = ET.parse(path)
            seen = set()
            for entry in tree.getroot().findall("data"):
                name = entry.get("name", "")
                if not name.endswith(".Text"):
                    continue
                if name in seen:
                    issues.append(f"{path.relative_to(SOURCE)}: {name}")
                    continue
                seen.add(name)
                value = entry.findtext("value") or ""
                if value.strip():
                    labels[name[:-5]] = " ".join(value.split())[:180]
        except (OSError, ET.ParseError) as exc:
            issues.append(f"{path.relative_to(SOURCE)}: ошибка чтения {exc}")
    return labels, issues


def scan():
    """Просканировать отслеживаемые C# файлы и сформировать указатель."""
    revision = git("rev-parse", "HEAD").strip()
    dirty = git("status", "--porcelain", "--untracked-files=no").strip()
    paths = [p for p in git("ls-files", "-z", "*.cs").split("\0") if p]
    rows = []
    resource_issues = []
    failures = []
    designer_count = 0
    for relative in paths:
        path = SOURCE / relative
        designer = relative.lower().endswith(".designer.cs")
        if designer:
            designer_count += 1
            labels, issues = resources(path)
            resource_issues.extend(issues)
        else:
            labels = {}
        try:
            lines = path.read_text(encoding="utf-8-sig", errors="replace").splitlines()
        except OSError as exc:
            failures.append(f"{relative}: {exc}")
            continue
        for line_no, line in enumerate(lines, 1):
            # Строки комментариев не считать действующими обработчиками.
            if line.lstrip().startswith(("//", "*", "/*")):
                continue
            found = EVENT.search(line)
            if not found:
                continue
            control = found.group("control").removeprefix("this.")
            handler = HANDLER.search(line[found.end():])
            rows.append(
                {
                    "source": relative,
                    "line": line_no,
                    "kind": "designer" if designer else "dynamic_or_other",
                    "control": control,
                    "event": found.group("event"),
                    "handler": handler.group(1) if handler else "",
                    "caption": labels.get(control, ""),
                    "statement": line.strip()[:400],
                }
            )
    return {
        "revision": revision,
        "tracked_source_dirty": bool(dirty),
        "tracked_csharp_files": len(paths),
        "designer_files": designer_count,
        "events": rows,
        "resource_issues": sorted(set(resource_issues)),
        "read_failures": failures,
    }


def main():
    """Создать новые файлы отчёта, не перезаписывая существующие."""
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--output", type=Path, default=OUTPUT, help="Новый каталог результатов")
    args = parser.parse_args()
    if not SOURCE.is_dir():
        raise RuntimeError(f"Нет каталога исходников: {SOURCE}")
    json_path = args.output / "ui-events.json"
    md_path = args.output / "ui-events.md"
    for path in (json_path, md_path):
        if path.exists():
            raise RuntimeError(f"Файл уже существует; не перезаписываю: {path}")
    report = scan()
    if report["read_failures"]:
        raise RuntimeError("Ошибки чтения исходников: " + "; ".join(report["read_failures"]))
    args.output.mkdir(parents=True, exist_ok=True)
    with json_path.open("x", encoding="utf-8", newline="\n") as stream:
        json.dump(report, stream, ensure_ascii=False, indent=2)
        stream.write("\n")
    counts = Counter(row["kind"] for row in report["events"])
    with md_path.open("x", encoding="utf-8", newline="\n") as stream:
        stream.write("# Указатель событий интерфейса Mission Planner\n\n")
        stream.write(f"Исходники: `{report['revision']}`. ")
        stream.write(f"C# файлов: {report['tracked_csharp_files']}; ")
        stream.write(f"Designer-файлов: {report['designer_files']}; ")
        stream.write(f"найдено подписок: {len(report['events'])} ")
        stream.write(f"(Designer: {counts['designer']}, прочий код: {counts['dynamic_or_other']}).\n\n")
        stream.write("Это машинный указатель, а не список подтверждённых функций. ")
        stream.write("Он включает примеры, сторонний код и неактивные ветви; ")
        stream.write("не охватывает все динамические меню, клавиши, плагины, ")
        stream.write("многострочные подписки и действия без подписок. ")
        stream.write("Подписи ресурсов справочные, при дублях нужна ручная проверка.\n\n")
        stream.write(f"Замечаний по проверенным текстовым подписям: {len(report['resource_issues'])}; ")
        stream.write("это не проверка всех ресурсов. Подробности и исходные строки сохранены в `ui-events.json`.\n\n")
        previous = None
        for row in report["events"]:
            if row["source"] != previous:
                previous = row["source"]
                stream.write(f"\n## `{previous}`\n\n")
            caption = row["caption"].replace("`", "'")
            handler = row["handler"] or "см. исходную строку"
            stream.write(
                f"- {row['line']}: `{row['control']}.{row['event']}`"
                f" → `{handler}`" + (f" — {caption}" if caption else "") + "\n"
            )
    print(f"Коммит: {report['revision']}")
    print(f"C# файлов: {report['tracked_csharp_files']}; событий: {len(report['events'])}")
    print(f"Указатель: {md_path}\nДанные: {json_path}")


if __name__ == "__main__":
    try:
        main()
    except (OSError, RuntimeError, subprocess.SubprocessError) as error:
        print(f"Ошибка: {error}", file=sys.stderr)
        sys.exit(1)
