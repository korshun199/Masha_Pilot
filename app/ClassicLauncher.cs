using System;
using System.Diagnostics;
using System.IO;

namespace MashaPilot
{
    /// <summary>Граница запуска программы; позволяет проверить вызов без запуска EXE.</summary>
    internal interface IProcessStarter
    {
        /// <summary>Запускает выбранный процесс и сообщает, создан ли он.</summary>
        bool Start(ProcessStartInfo information);
    }

    /// <summary>Запускает процесс штатными средствами операционной системы.</summary>
    internal sealed class SystemProcessStarter : IProcessStarter
    {
        /// <summary>Запускает процесс без изменения системного окружения.</summary>
        public bool Start(ProcessStartInfo information)
        {
            using (var process = Process.Start(information))
                return process != null;
        }
    }

    /// <summary>Проверяет выбранный EXE и открывает классический Mission Planner.</summary>
    internal sealed class ClassicLauncher
    {
        // Запуск вынесен за границу, чтобы проверять ошибки без открытия программы.
        private readonly IProcessStarter starter;

        /// <summary>Создаёт средство запуска с указанным исполнителем.</summary>
        internal ClassicLauncher(IProcessStarter processStarter)
        {
            if (processStarter == null)
                throw new ArgumentNullException("processStarter");
            starter = processStarter;
        }

        /// <summary>Проверяет путь и возвращает нормализованный путь или описание ошибки.</summary>
        internal static bool TryValidate(string selectedPath, out string fullPath, out string error)
        {
            fullPath = null;
            error = null;
            if (String.IsNullOrWhiteSpace(selectedPath))
            {
                error = "Сначала выберите файл MissionPlanner.exe.";
                return false;
            }

            try
            {
                fullPath = Path.GetFullPath(selectedPath);
                if (!String.Equals(Path.GetFileName(fullPath), "MissionPlanner.exe",
                    StringComparison.OrdinalIgnoreCase))
                {
                    error = "Выберите именно файл MissionPlanner.exe.";
                    return false;
                }

                if (!File.Exists(fullPath))
                {
                    error = "Файл MissionPlanner.exe не найден. Выберите его заново.";
                    return false;
                }
                return true;
            }
            catch (Exception exception)
            {
                error = "Не удалось проверить путь: " + exception.Message;
                return false;
            }
        }

        /// <summary>Запускает выбранный файл из его каталога только по действию пользователя.</summary>
        internal bool TryStart(string selectedPath, out string error)
        {
            string fullPath;
            if (!TryValidate(selectedPath, out fullPath, out error))
                return false;

            try
            {
                // Рабочий каталог нужен исходной программе для её ресурсов и расширений.
                var information = new ProcessStartInfo
                {
                    FileName = fullPath,
                    WorkingDirectory = Path.GetDirectoryName(fullPath),
                    UseShellExecute = true
                };
                if (!starter.Start(information))
                {
                    error = "Windows не подтвердила запуск Mission Planner.";
                    return false;
                }
                error = null;
                return true;
            }
            catch (Exception exception)
            {
                error = "Не удалось открыть Mission Planner: " + exception.Message;
                return false;
            }
        }
    }
}
