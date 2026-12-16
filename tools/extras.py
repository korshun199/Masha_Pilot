#!/usr/bin/env python3
"""Найти в исходниках возможные горячие клавиши, динамические меню и плагины."""

import argparse
import re
import subprocess
import sys
from pathlib import Path

# Отдельный список дополняет указатель событий, но не заменяет ручной разбор.
PROJECT = Path(__file__).resolve().parents[1]
SOURCE = PROJECT / "MissionPlanner"
PATTERNS = {
    "Горячие клавиши": re.compile(
        r"(?:(?:keyData\s*==|KeyCode\s*==|KeyData\s*==|ShortcutKeys\s*=).*Keys\.|case\s+Keys\.)"
    ),
    "Динамические меню и страницы": re.compile(
        r"(?:new\s+(?:[\w.]+\.)?ToolStripMenuItem\s*\(|"
        r"\.DropDownItems\.Add\s*\(|AddPluginViewPage\s*\()"
    ),
}


def git(*args):
    """Выполнить чтение Git и сообщить об ошибке без изменения checkout."""
    result = subprocess.run(["git", "-C", str(SOURCE), *args], capture_output=True, check=False)
    if result.returncode:
        raise RuntimeError(result.stderr.decode("utf-8", "replace").strip())
    return result.stdout.decode("utf-8", "surrogateescape")


def main():
    """Создать новый отчёт, не перезаписывая существующие данные."""
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--output", type=Path, default=PROJECT / "docs", help="Новый каталог результатов")
    args = parser.parse_args()
    target = args.output / "extras.md"
    if target.exists():
        raise RuntimeError(f"Файл уже существует; не перезаписываю: {target}")
    revision = git("rev-parse", "HEAD").strip()
    paths = [p for p in git("ls-files", "-z", "*.cs").split("\0") if p]
    matches = {name: [] for name in PATTERNS}
    plugin_files = []
    for relative in paths:
        path = SOURCE / relative
        if relative.lower().startswith(("plugins/", "plugin/")):
            plugin_files.append(relative)
        try:
            lines = path.read_text(encoding="utf-8-sig", errors="replace").splitlines()
        except OSError as exc:
            raise RuntimeError(f"Не удалось прочитать {relative}: {exc}") from exc
        for line_no, line in enumerate(lines, 1):
            if line.lstrip().startswith(("//", "*", "/*")):
                continue
            for name, pattern in PATTERNS.items():
                if pattern.search(line):
                    matches[name].append((relative, line_no, line.strip()[:400]))
    args.output.mkdir(parents=True, exist_ok=True)
    with target.open("x", encoding="utf-8", newline="\n") as stream:
        stream.write("# Кандидаты: сочетания клавиш, динамические меню и плагины\n\n")
        stream.write(f"Исходный коммит: `{revision}`. Проверено C# файлов: {len(paths)}.\n\n")
        stream.write("Механический поиск по строкам: встречаются служебный код, примеры, ")
        stream.write("ветви под условиями и неактивные фрагменты. Многострочные выражения, ")
        stream.write("другие способы добавления меню и внешние плагины могут быть пропущены. ")
        stream.write("Каждая запись требует ручной проверки. Код не исполнялся.\n")
        for name, rows in matches.items():
            stream.write(f"\n## {name}: {len(rows)}\n\n")
            for relative, line_no, text in rows:
                stream.write(f"- `{relative}:{line_no}` — `{text.replace('`', chr(39))}`\n")
        stream.write(f"\n## C# файлы каталогов плагинов: {len(plugin_files)}\n\n")
        stream.write("Файлы с `example` в имени — примеры; наличие остальных файлов ")
        stream.write("не доказывает, что они собраны, загружены или совместимы.\n\n")
        for relative in plugin_files:
            stream.write(f"- `{relative}`\n")
    print(f"Коммит: {revision}")
    for name, rows in matches.items():
        print(f"{name}: {len(rows)}")
    print(f"C# файлов плагинов: {len(plugin_files)}")
    print(f"Указатель: {target}")


if __name__ == "__main__":
    try:
        main()
    except (OSError, RuntimeError, subprocess.SubprocessError) as error:
        print(f"Ошибка: {error}", file=sys.stderr)
        sys.exit(1)
