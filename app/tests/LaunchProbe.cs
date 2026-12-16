using System;
using System.IO;

namespace MashaPilot.Tests
{
    /// <summary>Безопасный тестовый процесс вместо настоящего Mission Planner.</summary>
    internal static class LaunchProbe
    {
        /// <summary>Создаёт отметку в своём рабочем каталоге и завершается.</summary>
        private static int Main()
        {
            try
            {
                using (var stream = new FileStream("launch-probe.txt", FileMode.CreateNew, FileAccess.Write))
                using (var writer = new StreamWriter(stream))
                    writer.Write(Environment.CurrentDirectory);
                return 0;
            }
            catch (Exception exception)
            {
                Console.Error.WriteLine(exception.Message);
                return 1;
            }
        }
    }
}
