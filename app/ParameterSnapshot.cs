using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace MashaPilot
{
    /// <summary>Одно значение, прочитанное из файла параметров.</summary>
    internal sealed class ParameterValue
    {
        // Число, разобранное в формате Mission Planner.
        internal readonly double Value;
        // Признак служебного имени, которое исходный загрузчик пропускает.
        internal readonly bool IgnoredByMissionPlanner;

        /// <summary>Сохраняет значение и признак служебного параметра.</summary>
        internal ParameterValue(double value, bool ignoredByMissionPlanner)
        {
            Value = value;
            IgnoredByMissionPlanner = ignoredByMissionPlanner;
        }
    }

    /// <summary>Снимок параметров и предупреждения при чтении файла.</summary>
    internal sealed class ParameterSnapshot
    {
        // Имена, которые ParamFile.loadParamFile исходного снимка не импортирует.
        private static readonly HashSet<string> skippedNames = new HashSet<string>(StringComparer.Ordinal)
        {
            "SYSID_SW_MREV", "WP_TOTAL", "CMD_TOTAL", "FENCE_TOTAL", "SYS_NUM_RESETS",
            "ARSPD_OFFSET", "GND_ABS_PRESS", "GND_TEMP", "BARO1_GND_PRESS",
            "BARO2_GND_PRESS", "BARO3_GND_PRESS", "BARO_GND_TEMP", "CMD_INDEX",
            "LOG_LASTFILE", "FORMAT_VERSION"
        };

        // Значения хранятся с точным регистром имён, как в исходном загрузчике.
        internal readonly Dictionary<string, ParameterValue> Values = new Dictionary<string, ParameterValue>(StringComparer.Ordinal);
        // Предупреждения содержат только номера строк, без вывода значений в журнал.
        internal readonly List<string> Warnings = new List<string>();

        /// <summary>Открывает локальный файл только для чтения.</summary>
        internal static ParameterSnapshot ReadFile(string path)
        {
            if (String.IsNullOrWhiteSpace(path))
                throw new ArgumentException("Файл параметров не выбран.");
            using (var reader = new StreamReader(path))
                return Read(reader);
        }

        /// <summary>Читает параметры, проверяя числа, повторы и неполные строки.</summary>
        internal static ParameterSnapshot Read(TextReader reader)
        {
            if (reader == null)
                throw new ArgumentNullException("reader");

            var result = new ParameterSnapshot();
            string line;
            int lineNumber = 0;
            while ((line = reader.ReadLine()) != null)
            {
                lineNumber++;
                if (String.IsNullOrWhiteSpace(line) || line.TrimStart().StartsWith("#", StringComparison.Ordinal))
                    continue;

                string[] items = line.Split(new[] { ' ', ',', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                if (items.Length < 2)
                {
                    result.Warnings.Add("Строка " + lineNumber + ": нет значения; пропущена.");
                    continue;
                }

                double value;
                if (!Double.TryParse(items[1], NumberStyles.Float, CultureInfo.InvariantCulture, out value) ||
                    Double.IsNaN(value) || Double.IsInfinity(value))
                    throw new FormatException("Строка " + lineNumber + ": некорректное числовое значение.");

                if (items.Length > 2)
                    result.Warnings.Add("Строка " + lineNumber + ": дополнительные поля не учитываются.");
                if (result.Values.ContainsKey(items[0]))
                    result.Warnings.Add("Строка " + lineNumber + ": повтор имени; используется последнее значение.");
                if (Math.Abs(value) > 9007199254740991D)
                    result.Warnings.Add("Строка " + lineNumber + ": возможна потеря точности большого числа.");

                result.Values[items[0]] = new ParameterValue(value, skippedNames.Contains(items[0]));
            }

            if (result.Values.Count == 0)
                throw new FormatException("В файле не найдено параметров со значениями.");
            return result;
        }
    }

    /// <summary>Результат сравнения имени параметра в двух файлах.</summary>
    internal enum ComparisonState
    {
        Equal,
        Changed,
        OnlyFirst,
        OnlySecond
    }

    /// <summary>Строка сравнения двух снимков параметров.</summary>
    internal sealed class ParameterDifference
    {
        // Имя параметра.
        internal readonly string Name;
        // Значение в первом файле или отсутствие записи.
        internal readonly ParameterValue First;
        // Значение во втором файле или отсутствие записи.
        internal readonly ParameterValue Second;
        // Итог точного числового сравнения.
        internal readonly ComparisonState State;

        /// <summary>Создаёт строку с результатом сравнения.</summary>
        internal ParameterDifference(string name, ParameterValue first, ParameterValue second, ComparisonState state)
        {
            Name = name;
            First = first;
            Second = second;
            State = state;
        }
    }

    /// <summary>Сравнивает локальные снимки без обращения к устройству.</summary>
    internal static class ParameterComparison
    {
        /// <summary>Возвращает все имена и точные числовые различия по алфавиту.</summary>
        internal static List<ParameterDifference> Compare(ParameterSnapshot first, ParameterSnapshot second)
        {
            if (first == null)
                throw new ArgumentNullException("first");
            if (second == null)
                throw new ArgumentNullException("second");

            var names = first.Values.Keys.Union(second.Values.Keys, StringComparer.Ordinal).OrderBy(name => name, StringComparer.Ordinal);
            var result = new List<ParameterDifference>();
            foreach (string name in names)
            {
                ParameterValue firstValue;
                ParameterValue secondValue;
                bool inFirst = first.Values.TryGetValue(name, out firstValue);
                bool inSecond = second.Values.TryGetValue(name, out secondValue);
                ComparisonState state = !inFirst ? ComparisonState.OnlySecond :
                    !inSecond ? ComparisonState.OnlyFirst :
                    firstValue.Value.Equals(secondValue.Value) ? ComparisonState.Equal : ComparisonState.Changed;
                result.Add(new ParameterDifference(name, firstValue, secondValue, state));
            }
            return result;
        }
    }
}
