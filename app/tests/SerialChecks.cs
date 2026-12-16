using System;
using System.Diagnostics;
using System.Threading;

namespace MashaPilot
{
    /// <summary>Проверяет последовательный приём на заранее созданной паре виртуальных портов.</summary>
    internal static class SerialChecks
    {
        /// <summary>Ждёт синтетические данные и проверяет закрытие соединения.</summary>
        private static int Main(string[] args)
        {
            if (args.Length != 1) { Console.Error.WriteLine("Нужен путь тестового виртуального порта."); return 1; }
            var state = new TelemetryState();
            try
            {
                using (var receiver = new SerialTelemetry(state))
                {
                    receiver.Start(args[0], 115200);
                    long deadline = Stopwatch.GetTimestamp() + 8 * Stopwatch.Frequency;
                    while (Stopwatch.GetTimestamp() < deadline)
                    {
                        var snapshot = state.Snapshot(Stopwatch.GetTimestamp());
                        if (snapshot.LinkFresh && snapshot.SystemFresh && snapshot.HudFresh && snapshot.Voltage == 11800)
                        { Console.WriteLine("Приём через виртуальный последовательный порт: пройден."); return 0; }
                        if (!snapshot.PortOpen) throw new InvalidOperationException(snapshot.Error ?? "Порт закрылся");
                        Thread.Sleep(50);
                    }
                    throw new TimeoutException("Синтетическая телеметрия не получена.");
                }
            }
            catch (Exception ex) { Console.Error.WriteLine("Ошибка виртуального порта: " + ex); return 1; }
        }
    }
}
