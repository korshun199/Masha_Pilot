#!/usr/bin/env python3
"""Предложить раздел нового интерфейса для каждого события исходного указателя."""

import argparse
import json
import sys
from collections import Counter, defaultdict
from pathlib import Path

# Исходный индекс и новые файлы находятся в каталоге документации проекта.
PROJECT = Path(__file__).resolve().parents[1]
DOCS = PROJECT / "docs"


def route(row):
    """Вернуть предварительный раздел и основание распределения события."""
    source = row["source"].lower()
    token = " ".join((row["control"], row["handler"], row["caption"])).lower()
    if source.startswith("gcsviews/flightdata"):
        if any(s in token for s in ("log", "matlab", "georef", "bintolog")):
            return "Журналы", "FlightData: журнал или экспорт"
        if any(s in token for s in ("gimbal", "camera", "video", "mjpeg", "gstreamer")):
            return "Оборудование и видео", "FlightData: камера или видео"
        return "Полёт и телеметрия", "Экран FlightData"
    if source.startswith("gcsviews/flightplanner") or source.startswith(("grid/", "extlibs/missionplanner.gridv2/")):
        return "Карта и миссии", "Планировщик или генератор маршрута"
    if source.startswith("gcsviews/sitl"):
        return "Симуляция", "Экран SITL"
    if source.startswith("gcsviews/configurationview/configplanner"):
        return "Настройки программы", "Настройки Mission Planner"
    if source.startswith("gcsviews/configurationview/"):
        if any(s in source for s in ("firmware", "secureap")):
            return "Прошивка и обслуживание", "Настройка прошивки"
        if any(s in source for s in ("rawparams", "param", "pids", "arducopter", "arduplane", "ardurover")):
            return "Параметры и тонкая настройка", "Параметры или tuning"
        return "Настройка и оборудование", "Страница ConfigurationView"
    if source.startswith(("gcsviews/initialsetup", "gcsviews/softwareconfig")):
        return "Настройка и оборудование", "Регистрация страниц настройки"
    if source.startswith(("log/", "georef/")):
        return "Журналы", "Журналы или геопривязка"
    if source.startswith(("plugins/", "plugin/")):
        return "Расширения и плагины", "Код плагина или примера"
    if source.startswith("temp."):
        return "Дополнительные инструменты", "Окно Ctrl+F"
    if source.startswith("joystick/"):
        return "Настройка и оборудование", "Джойстик"
    if source.startswith("swarm/"):
        return "Дополнительные инструменты", "Многоаппаратная работа; требует разбора"
    if source.startswith(("sikradio/", "radio/", "antenna/")):
        return "Настройка и оборудование", "Радио или антенна"
    if source.startswith("mainv2.") or "connectioncontrol" in source:
        return "Подключение и главное окно", "Главное окно или подключение"
    if source.startswith("controls/"):
        if any(s in source for s in ("mavlinkinspector", "dronecaninspector", "dronecansubscriber")):
            return "Дополнительные инструменты", "Инспектор или диагностика"
        if any(s in source for s in ("camera", "gimbal", "video")):
            return "Оборудование и видео", "Камера, подвес или видео"
        return "Общие элементы: разобрать", "Общий компонент; сценарий не установлен"
    if source.startswith("extlibs/"):
        return "Библиотеки: разобрать принадлежность", "Код библиотеки или вспомогательного проекта"
    return "Дополнительные средства: разобрать", "Требуется ручная классификация"


def main():
    """Прочитать индекс и создать новые, не перезаписываемые файлы маршрутизации."""
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--input", type=Path, default=DOCS / "ui-events.json", help="Исходный указатель JSON")
    parser.add_argument("--output", type=Path, default=DOCS, help="Новый каталог результатов")
    args = parser.parse_args()
    index = args.input
    target_json = args.output / "routes.json"
    target_md = args.output / "routes.md"
    if not index.is_file():
        raise RuntimeError(f"Не найден исходный указатель: {index}")
    for path in (target_json, target_md):
        if path.exists():
            raise RuntimeError(f"Файл уже существует; не перезаписываю: {path}")
    data = json.loads(index.read_text(encoding="utf-8"))
    args.output.mkdir(parents=True, exist_ok=True)
    groups = defaultdict(list)
    entries = []
    for row in data["events"]:
        destination, reason = route(row)
        item = dict(row, destination=destination, route_reason=reason, status="предварительно")
        entries.append(item)
        groups[destination].append(item)
    result = {"revision": data["revision"], "events": entries}
    with target_json.open("x", encoding="utf-8", newline="\n") as stream:
        json.dump(result, stream, ensure_ascii=False, indent=2)
        stream.write("\n")
    with target_md.open("x", encoding="utf-8", newline="\n") as stream:
        stream.write("# Предварительное распределение событий по новому интерфейсу\n\n")
        stream.write(f"Исходники: `{data['revision']}`; записей: {len(entries)}.\n\n")
        stream.write("Распределение автоматически предложено по пути и имени элемента. ")
        stream.write("Одна подписка не равна одной функции; многие записи — служебные, ")
        stream.write("условные, сторонние или примеры. Это не доказательство доступности ")
        stream.write("и не полный перечень динамических действий. Каждую функцию ")
        stream.write("нужно проверить и вручную подтвердить маршрут.\n\n")
        for group in sorted(groups):
            stream.write(f"\n## {group}: {len(groups[group])}\n\n")
            for item in groups[group]:
                label = item["caption"] or item["control"]
                label = " ".join(label.split()).replace("`", "'")
                stream.write(f"- {label}: `{item['source']}:{item['line']}` ")
                stream.write(f"— `{item['event']}`; {item['route_reason']}.\n")
    print(f"Записей распределено: {len(entries)}")
    for group, count in sorted(Counter(e["destination"] for e in entries).items()):
        print(f"{group}: {count}")
    print(f"Указатель: {target_md}\nДанные: {target_json}")


if __name__ == "__main__":
    try:
        main()
    except (OSError, ValueError, KeyError, RuntimeError) as error:
        print(f"Ошибка: {error}", file=sys.stderr)
        sys.exit(1)
