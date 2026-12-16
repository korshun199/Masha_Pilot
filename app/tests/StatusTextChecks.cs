using System;
using System.Diagnostics;
using System.IO;

namespace MashaPilot
{
    /// <summary>Проверяет сообщения MAVLink с независимо созданными кадрами.</summary>
    internal static class StatusTextChecks
    {
        /// <summary>Проверяет источник, сборку фрагментов, тайм-аут и границу истории.</summary>
        private static int Main(string[] args)
        {
            try
            {
                if (args.Length != 1) throw new ArgumentException("Нужен каталог тестовых кадров.");
                var state = new TelemetryState(); var frames = new TelemetryFrames();
                long now = Stopwatch.GetTimestamp(); state.Start();
                Feed(state, frames, args[0], "short.bin", now);
                Require(state.Snapshot(now).Messages.Length == 0, "до выбора автопилота сообщений нет");
                Feed(state, frames, args[0], "hb.bin", now);
                Feed(state, frames, args[0], "short.bin", now);
                Feed(state, frames, args[0], "info.bin", now);
                Feed(state, frames, args[0], "other.bin", now);
                var messages = state.Snapshot(now).Messages;
                Require(messages.Length == 2, "другой аппарат исключён");
                Require(messages[0].Text == "PreArm: GPS fix required" && messages[0].Severity == 4 && messages[0].Complete, "текст pre-arm и важность");
                Require(messages[1].Text == "Calibration complete", "сообщение MAVLink 1");
                Feed(state, frames, args[0], "long1.bin", now);
                Require(state.Snapshot(now).Messages.Length == 2, "неполный текст не объявляется полным");
                Feed(state, frames, args[0], "child0.bin", now);
                Feed(state, frames, args[0], "long0.bin", now);
                messages = state.Snapshot(now).Messages;
                Require(messages.Length == 3 && messages[2].Complete && messages[2].Text == "PreArm: " + new String('a', 41) + "Ж - compass calibration needed", "фрагменты не по порядку и UTF-8");
                Feed(state, frames, args[0], "child1.bin", now);
                Feed(state, frames, args[0], "child-short.bin", now);
                messages = state.Snapshot(now).Messages;
                Require(messages.Length == 5 && messages[3].ComponentId == 154 && messages[3].Text == "Peripheral: " + new String('z', 45) + " second component message", "одинаковые ID сообщений разных компонентов разделены");
                Require(messages[4].ComponentId == 154 && messages[4].Text == "Camera connected", "сообщение компонента выбранного аппарата");
                Feed(state, frames, args[0], "missing1.bin", now);
                messages = state.Snapshot(now + 3 * Stopwatch.Frequency).Messages;
                Require(messages.Length == 6 && !messages[5].Complete && messages[5].Text.Contains("missing first chunk"), "пропущенный фрагмент помечен");
                for (int i = 0; i < 105; i++) Feed(state, frames, args[0], "short.bin", now);
                Require(state.Snapshot(now).Messages.Length == 100, "история ограничена");
                Feed(state, frames, args[0], "missing1.bin", now);
                state.Stop(null);
                messages = state.Snapshot(now).Messages;
                Require(messages.Length == 100 && !messages[99].Complete, "при отключении незавершённое сообщение сохраняется с отметкой");
                state.Start();
                Require(state.Snapshot(now).Messages.Length == 0, "новая сессия не наследует историю");
                Console.WriteLine("Проверки сообщений автопилота: пройдены."); return 0;
            }
            catch (Exception ex) { Console.Error.WriteLine("Ошибка сообщений: " + ex); return 1; }
        }
        /// <summary>Передаёт состояние проверенные тестовые кадры.</summary>
        private static void Feed(TelemetryState state, TelemetryFrames frames, string root, string file, long now)
        {
            foreach (byte value in File.ReadAllBytes(Path.Combine(root, file)))
            { var message = frames.Feed(value); if (message != null) state.Accept(message, now); }
        }
        /// <summary>Сообщает о нарушенном условии.</summary>
        private static void Require(bool value, string name) { if (!value) throw new InvalidOperationException(name); }
    }
}
