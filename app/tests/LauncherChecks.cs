using System;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace MashaPilot
{
    /// <summary>Проверяет границу запуска без открытия Mission Planner и устройств.</summary>
    internal static class LauncherChecks
    {
        /// <summary>Запускает проверки в новом каталоге, переданном аргументом.</summary>
        private static int Main(string[] arguments)
        {
            try
            {
                if (arguments.Length != 1 || !Directory.Exists(arguments[0]))
                    throw new ArgumentException("Укажите существующий пустой каталог проверки.");

                // Тестовый файл не выполняется: его использует только фиктивный запускатель.
                string path = Path.Combine(arguments[0], "MissionPlanner.exe");
                using (var stream = new FileStream(path, FileMode.CreateNew, FileAccess.Write))
                    stream.WriteByte(0);

                var fake = new FakeStarter();
                var launcher = new ClassicLauncher(fake);
                string error;
                Require(!launcher.TryStart(null, out error) && !String.IsNullOrEmpty(error), "пустой путь");
                Require(!launcher.TryStart(Path.Combine(arguments[0], "Other.exe"), out error), "другое имя");
                Require(!launcher.TryStart(Path.Combine(arguments[0], "missing", "MissionPlanner.exe"), out error), "отсутствующий файл");
                Require(fake.Count == 0, "запуск не должен вызываться для неверного пути");

                Require(launcher.TryStart(path, out error), "существующий файл");
                Require(error == null && fake.Count == 1, "ровно один запрос запуска");
                Require(fake.Information.FileName == Path.GetFullPath(path), "полный путь к файлу");
                Require(fake.Information.WorkingDirectory == Path.GetDirectoryName(Path.GetFullPath(path)), "рабочий каталог");
                Require(fake.Information.UseShellExecute, "штатный запуск приложения");

                fake.Result = false;
                Require(!launcher.TryStart(path, out error) && !String.IsNullOrEmpty(error), "отказ запуска");
                fake.Throw = true;
                Require(!launcher.TryStart(path, out error) && !String.IsNullOrEmpty(error), "исключение запуска");
                Require(NavigationCatalog.Find("").Count() == 9, "все разделы без фильтра");
                Require(NavigationCatalog.Find("  АККУМУЛЯТОР  ").Any(section => section.Name == "Оборудование"), "поиск без учёта регистра и пробелов");
                Require(!NavigationCatalog.Find("несуществующийраздел").Any(), "отсутствие результата поиска");
                Console.WriteLine("Проверки выбора и запуска: пройдены.");
                return 0;
            }
            catch (Exception exception)
            {
                Console.Error.WriteLine("Ошибка проверки: " + exception.Message);
                return 1;
            }
        }

        /// <summary>Прерывает тест, если наблюдаемый результат не соответствует требованию.</summary>
        private static void Require(bool condition, string description)
        {
            if (!condition)
                throw new InvalidOperationException(description);
        }

        /// <summary>Запоминает параметры запуска, не создавая процесс.</summary>
        private sealed class FakeStarter : IProcessStarter
        {
            // Счётчик вызовов.
            internal int Count;
            // Последние параметры запуска.
            internal ProcessStartInfo Information;
            // Результат, возвращаемый тестовой границей.
            internal bool Result = true;
            // Признак имитации исключения.
            internal bool Throw;

            /// <summary>Запоминает вызов и возвращает настроенный результат.</summary>
            public bool Start(ProcessStartInfo information)
            {
                Count++;
                Information = information;
                if (Throw)
                    throw new InvalidOperationException("искусственный отказ");
                return Result;
            }
        }
    }
}
