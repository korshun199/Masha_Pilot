using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;

namespace MashaPilot
{
    /// <summary>Проверяет представление синтетической телеметрии без открытия портов.</summary>
    internal static class TelemetryUiChecks
    {
        /// <summary>Проверяет цвета, подписи, числовые показания и устаревание.</summary>
        [STAThread]
        private static int Main(string[] args)
        {
            try
            {
                if (args.Length != 1) throw new ArgumentException("Укажите каталог кадров.");
                Application.EnableVisualStyles();
                using (var view = new DashboardView())
                {
                    var type = typeof(DashboardView);
                    var state = (TelemetryState)type.GetField("telemetry", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(view);
                    var update = type.GetMethod("RefreshTelemetry", BindingFlags.NonPublic | BindingFlags.Instance);
                    var labels = (Dictionary<uint, Label>)type.GetField("sensorLabels", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(view);
                    var all = Descendants(view).ToArray();
                    var button = all.OfType<Button>().Single(c => c.Name == "connectionStatus");
                    var arm = all.OfType<Label>().Single(c => c.Name == "armUnknown");
                    state.Start(); long now = Stopwatch.GetTimestamp();
                    var frames = new TelemetryFrames();
                    foreach (string file in new [] { "hb2.bin", "sys.bin", "hud.bin" })
                        foreach (byte value in File.ReadAllBytes(Path.Combine(args[0], file)))
                        { var message = frames.Feed(value); if (message != null) state.Accept(message, now); }
                    update.Invoke(view, new object[] { null, EventArgs.Empty });
                    Require(button.Text.Contains("ПОДКЛЮЧЕНО"), "связь отображена");
                    Require(arm.Text.Contains("ПРОЙДЕНЫ"), "проверки отображены");
                    Require(labels[1].Text.Contains("Работает") && labels[1].ForeColor.G > labels[1].ForeColor.R, "рабочий гироскоп зелёный");
                    Require(labels[4].Text.Contains("Ошибка") && labels[4].ForeColor.R > labels[4].ForeColor.G, "ошибка компаса красная");
                    Require(all.OfType<Label>().Any(c => c.Text.Contains("11,80") || c.Text.Contains("11.80")), "напряжение отображено");
                    foreach (byte value in File.ReadAllBytes(Path.Combine(args[0], "armed.bin")))
                    { var message = frames.Feed(value); if (message != null) state.Accept(message, now); }
                    update.Invoke(view, new object[] { null, EventArgs.Empty });
                    Require(arm.Text.Contains("ВКЛЮЧЁН") && arm.ForeColor.R > arm.ForeColor.G, "армированный аппарат не показан как готовый к ARM");
                    var old = now - 6 * Stopwatch.Frequency;
                    foreach (byte value in File.ReadAllBytes(Path.Combine(args[0], "sys.bin")))
                    { var message = frames.Feed(value); if (message != null) state.Accept(message, old); }
                    foreach (byte value in File.ReadAllBytes(Path.Combine(args[0], "hb2.bin")))
                    { var message = frames.Feed(value); if (message != null) state.Accept(message, now); }
                    update.Invoke(view, new object[] { null, EventArgs.Empty });
                    Require(button.Text.Contains("ПОДКЛЮЧЕНО") && arm.Text.Contains("НЕТ ДАННЫХ"), "свежая связь не делает старый pre-arm актуальным");
                    foreach (byte value in File.ReadAllBytes(Path.Combine(args[0], "hb2.bin")))
                    { var message = frames.Feed(value); if (message != null) state.Accept(message, old); }
                    update.Invoke(view, new object[] { null, EventArgs.Empty });
                    Require(!button.Text.Contains("·  ПОДКЛЮЧЕНО") && arm.Text.Contains("НЕТ ДАННЫХ"), "устаревшая связь красная");
                    Require(labels[1].Text.Contains("Нет данных") && labels[1].ForeColor.R > labels[1].ForeColor.G, "устаревший датчик красный");
                }
                Console.WriteLine("Проверки панели телеметрии: пройдены."); return 0;
            }
            catch (Exception ex) { Console.Error.WriteLine("Ошибка панели: " + ex); return 1; }
        }
        /// <summary>Перечисляет элементы тестового окна.</summary>
        private static IEnumerable<Control> Descendants(Control parent)
        {
            foreach (Control child in parent.Controls) { yield return child; foreach (var nested in Descendants(child)) yield return nested; }
        }
        /// <summary>Проверяет утверждение теста.</summary>
        private static void Require(bool value, string name) { if (!value) throw new InvalidOperationException(name); }
    }
}
