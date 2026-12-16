using System;
using System.IO;
using System.Threading;

namespace MashaPilot
{
    /// <summary>Проверяет реальный запуск только безопасного тестового процесса.</summary>
    internal static class RealLaunchChecks
    {
        /// <summary>Запускает тестовый EXE из нового каталога и проверяет его отметку.</summary>
        private static int Main(string[] arguments)
        {
            try
            {
                if (arguments.Length != 1 || !Directory.Exists(arguments[0]))
                    throw new ArgumentException("Укажите тестовый каталог.");
                string directory = Path.GetFullPath(arguments[0]);
                string executable = Path.Combine(directory, "MissionPlanner.exe");
                string marker = Path.Combine(directory, "launch-probe.txt");
                if (File.Exists(marker))
                    throw new InvalidOperationException("Отметка уже существует; нужен новый каталог.");

                // Тестовый исполняемый файл только создаёт отметку в этом каталоге.
                var launcher = new ClassicLauncher(new SystemProcessStarter());
                string error;
                if (!launcher.TryStart(executable, out error))
                    throw new InvalidOperationException(error);

                DateTime deadline = DateTime.UtcNow.AddSeconds(10);
                string actual = null;
                while (DateTime.UtcNow < deadline)
                {
                    try
                    {
                        if (File.Exists(marker))
                            actual = File.ReadAllText(marker);
                    }
                    catch (IOException)
                    {
                        // Дочерний процесс ещё не закончил записывать отметку.
                    }
                    if (String.Equals(actual, directory, StringComparison.OrdinalIgnoreCase))
                        break;
                    Thread.Sleep(50);
                }
                if (!String.Equals(actual, directory, StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException("Нет корректной отметки с рабочим каталогом.");
                Console.WriteLine("Проверка реального запуска тестового процесса: пройдена.");
                return 0;
            }
            catch (Exception exception)
            {
                Console.Error.WriteLine("Ошибка проверки запуска: " + exception.Message);
                return 1;
            }
        }
    }
}
