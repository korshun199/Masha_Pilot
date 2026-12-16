using System;
using System.Collections.Generic;
using System.Linq;

namespace MashaPilot
{
    /// <summary>Хранит название и описание одного раздела.</summary>
    internal sealed class Section
    {
        // Название раздела.
        internal readonly string Name;
        // Краткое описание задачи.
        internal readonly string Description;
        // Путь к возможностям исходной программы.
        internal readonly string Hint;
        // Дополнительные слова для поиска.
        private readonly string keywords;

        /// <summary>Создаёт запись навигации и её поисковые слова.</summary>
        internal Section(string name, string description, string hint, string searchWords)
        {
            Name = name;
            Description = description;
            Hint = hint;
            keywords = searchWords;
        }

        /// <summary>Проверяет запрос в названии, описании и поисковых словах.</summary>
        internal bool Matches(string query)
        {
            return String.IsNullOrEmpty(query) ||
                Name.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
                Description.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
                Hint.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
                keywords.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        /// <summary>Возвращает отображаемое название раздела.</summary>
        public override string ToString()
        {
            return Name;
        }
    }

    /// <summary>Содержит утверждённые разделы и выполняет локальный поиск.</summary>
    internal static class NavigationCatalog
    {
        // Постоянные записи сохраняют выбор при обновлении поискового списка.
        private static readonly Section[] sections =
        {
            new Section("Главная", "Начните с подключения или откройте нужный инструмент.", "Подключение и состояние аппарата доступны в Mission Planner.", "usb порт связь"),
            new Section("Настройка", "Датчики, пульт, режимы, защита и параметры.", "В Mission Planner откройте начальную настройку или конфигурацию.", "калибровка акселерометр failsafe"),
            new Section("Проверка", "Проверьте сообщения, входы, выходы и состояние датчиков.", "Команды двигателям и выходам выполняются в Mission Planner.", "моторы сервоприводы предупреждения"),
            new Section("Полёт", "Телеметрия, приборы, сообщения и управление полётом.", "В Mission Planner откройте экран полётных данных.", "hud камера видео"),
            new Section("Карта и миссии", "Маршруты, геозоны, точки сбора и инструменты карты.", "Для редактирования и передачи откройте планировщик Mission Planner.", "полигон сетка облёт точки"),
            new Section("Оборудование", "Прошивка, батарея, компас, приёмник и другие устройства.", "Настройка оборудования выполняется в Mission Planner.", "аккумулятор питание dronecan gps"),
            new Section("Журналы", "Записи телеметрии, журналы контроллера и их анализ.", "Для загрузки и анализа откройте соответствующий раздел Mission Planner.", "логи dataflash tlog график"),
            new Section("Симуляция", "Учебные и проверочные сценарии без реального полёта.", "Доступность симуляции зависит от установки Mission Planner.", "sitl тренировка"),
            new Section("Дополнительно", "Параметры, плагины, терминал и служебные инструменты.", "Расширения и их настройки остаются в выбранной установке Mission Planner.", "скрипты расширения файлы mavftp")
        };

        /// <summary>Возвращает подходящие разделы; пустой запрос показывает все.</summary>
        internal static IEnumerable<Section> Find(string query)
        {
            // Пробелы по краям не должны скрывать совпадения.
            string normalized = (query ?? String.Empty).Trim();
            return sections.Where(section => section.Matches(normalized));
        }
    }
}
