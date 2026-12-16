using System;
using System.Diagnostics;
using System.IO;

namespace MashaPilot
{
    /// <summary>Проверяет декодер и состояние по независимо созданным MAVLink-кадрам.</summary>
    internal static class TelemetryChecks
    {
        /// <summary>Проверяет целостность кадров, выбор аппарата и устаревание данных.</summary>
        private static int Main(string[] args)
        {
            try
            {
                if (args.Length != 1) throw new ArgumentException("Укажите каталог синтетических кадров.");
                var frames = new TelemetryFrames();
                var state = new TelemetryState();
                long now = Stopwatch.GetTimestamp();
                state.Start();
                Require(!state.Snapshot(now).LinkFresh, "нет связи до HEARTBEAT");
                Require(Read(frames, args[0], "bad.bin") == null, "повреждённая CRC");
                Require(Read(frames, args[0], "signed.bin") == null && frames.SignedRejected == 1, "подпись не принимается без проверки");
                frames.ResetPartial();
                var hb1 = Read(frames, args[0], "hb1.bin");
                Require(hb1 != null && hb1.msgid == 0 && hb1.sysid == 42, "MAVLink 1 после повреждения");
                state.Accept(hb1, now);
                Require(state.Snapshot(now).LinkFresh && state.Snapshot(now).SystemId == 42, "распознан выбранный автопилот");
                state.Accept(Read(frames, args[0], "other.bin"), now);
                Require(state.Snapshot(now).SystemId == 42, "другой аппарат не подменяет источник");
                state.Accept(Read(frames, args[0], "sys.bin"), now);
                state.Accept(Read(frames, args[0], "hud.bin"), now);
                var s = state.Snapshot(now);
                Require(s.SystemFresh && s.HudFresh && s.Voltage == 11800, "напряжение и свежие данные");
                Require((s.Healthy & 4) == 0 && (s.Healthy & 1) != 0, "исправный гироскоп и ошибка компаса");
                Require(Math.Abs(s.Altitude - 123.4) < 0.01 && Math.Abs(s.GroundSpeed - 12.5) < 0.01, "высота и путевая скорость");
                state.Accept(Read(frames, args[0], "armed.bin"), now);
                Require(state.Snapshot(now).Armed, "флаг армирования");
                state.Accept(Read(frames, args[0], "hb2.bin"), now);
                Require(!state.Snapshot(now).Armed, "разармированный HEARTBEAT MAVLink 2");
                var stale = state.Snapshot(now + 6 * Stopwatch.Frequency);
                Require(!stale.LinkFresh && !stale.SystemFresh && !stale.HudFresh, "данные просрочены");
                state.Stop(null);
                Require(!state.Snapshot(now).LinkFresh, "после закрытия нет связи");
                Console.WriteLine("Проверки телеметрии: пройдены."); return 0;
            }
            catch (Exception ex) { Console.Error.WriteLine("Ошибка проверки телеметрии: " + ex); return 1; }
        }
        /// <summary>Подаёт байты из тестового файла и возвращает последний кадр.</summary>
        private static MAVLink.MAVLinkMessage Read(TelemetryFrames frames, string root, string file)
        {
            MAVLink.MAVLinkMessage result = null;
            foreach (byte value in File.ReadAllBytes(Path.Combine(root, file)))
            {
                var message = frames.Feed(value); if (message != null) result = message;
            }
            return result;
        }
        /// <summary>Останавливает проверку при нарушении условия.</summary>
        private static void Require(bool condition, string name) { if (!condition) throw new InvalidOperationException(name); }
    }
}
