using System;
using System.Globalization;
using System.IO;
using System.Linq;

namespace MashaPilot
{
    /// <summary>Проверяет чтение и сравнение синтетических файлов параметров.</summary>
    internal static class ParameterChecks
    {
        /// <summary>Выполняет проверки без подключения и записи в устройство.</summary>
        private static int Main()
        {
            try
            {
                // Используем русскую локаль, чтобы проверить независимость формата файла от неё.
                CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("ru-RU");
                var first = Read("# описание\nANGLE_MAX,4500\nMOT_X 0.125\nBAT_VAL\t1e-3\nSYSID_SW_MREV,120\nBAD_LINE\nDUP,1\nDUP,2\nEXTRA,3,ignored\n");
                Require(first.Values.Count == 6, "число прочитанных параметров");
                Require(first.Values["MOT_X"].Value == 0.125, "десятичная точка");
                Require(first.Values["BAT_VAL"].Value == 0.001, "экспоненциальная запись");
                Require(first.Values["DUP"].Value == 2, "последнее повторное значение");
                Require(first.Values["SYSID_SW_MREV"].IgnoredByMissionPlanner, "служебный параметр");
                Require(first.Warnings.Count == 3, "предупреждения о неполной, повторной и длинной строках");

                var second = Read("ANGLE_MAX,4501\nMOT_X,0.125\nADDED,7\n");
                var differences = ParameterComparison.Compare(first, second);
                Require(differences.Single(item => item.Name == "ANGLE_MAX").State == ComparisonState.Changed, "изменённое значение");
                Require(differences.Single(item => item.Name == "MOT_X").State == ComparisonState.Equal, "одинаковое значение");
                Require(differences.Single(item => item.Name == "ADDED").State == ComparisonState.OnlySecond, "только второй файл");
                Require(differences.Single(item => item.Name == "BAT_VAL").State == ComparisonState.OnlyFirst, "только первый файл");
                Require(differences.SequenceEqual(differences.OrderBy(item => item.Name, StringComparer.Ordinal)), "стабильный порядок имён");

                RequireFails("X,abc\n", "некорректное число");
                RequireFails("X,NaN\n", "нечисловое значение");
                RequireFails("# только комментарий\n", "пустой файл");
                Console.WriteLine("Проверки файлов параметров: пройдены.");
                return 0;
            }
            catch (Exception exception)
            {
                Console.Error.WriteLine("Ошибка проверки параметров: " + exception.Message);
                return 1;
            }
        }

        /// <summary>Читает параметры из синтетической строки.</summary>
        private static ParameterSnapshot Read(string text)
        {
            using (var reader = new StringReader(text))
                return ParameterSnapshot.Read(reader);
        }

        /// <summary>Проверяет отказ чтения неверного файла.</summary>
        private static void RequireFails(string text, string description)
        {
            try
            {
                Read(text);
            }
            catch (FormatException)
            {
                return;
            }
            throw new InvalidOperationException(description);
        }

        /// <summary>Сообщает об ошибке, если условие проверки не выполнено.</summary>
        private static void Require(bool condition, string description)
        {
            if (!condition)
                throw new InvalidOperationException(description);
        }
    }
}
