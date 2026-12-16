using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;

namespace MashaPilot
{
    /// <summary>Проверяет главную страницу и окно истории по синтетическим данным.</summary>
    internal static class MessageUiChecks
    {
        [STAThread]
        private static int Main(string[] args)
        {
            try
            {
                if (args.Length != 1) throw new ArgumentException("Укажите каталог кадров.");
                Application.EnableVisualStyles();
                using (var dashboard = new DashboardView())
                using (var viewer = new MessageViewerForm())
                {
                    var type = typeof(DashboardView);
                    var state = (TelemetryState)type.GetField("telemetry", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(dashboard);
                    var update = type.GetMethod("RefreshTelemetry", BindingFlags.NonPublic | BindingFlags.Instance);
                    var controls = Descendants(dashboard).ToArray();
                    Require(controls.OfType<Button>().Any(c => c.Name == "openMessages"), "кнопка истории доступна");
                    var summary = controls.OfType<Label>().Single(c => c.Name == "messageSummary");
                    Require(summary.Text.Contains("пока нет"), "пустая история");
                    var frames = new TelemetryFrames(); long now = Stopwatch.GetTimestamp(); state.Start();
                    foreach (string file in new [] { "hb.bin", "short.bin", "info.bin", "missing1.bin" })
                        foreach (byte value in File.ReadAllBytes(Path.Combine(args[0], file)))
                        { var msg = frames.Feed(value); if (msg != null) state.Accept(msg, now); }
                    update.Invoke(dashboard, new object[] { null, EventArgs.Empty });
                    Require(summary.Text.Contains("Calibration complete") && summary.Text.Contains("Получено"), "последнее сообщение с временем");
                    var snapshot = state.Snapshot(now + 3 * Stopwatch.Frequency);
                    viewer.UpdateMessages(snapshot.Messages, snapshot.MessageVersion);
                    var children = Descendants(viewer).ToArray();
                    var table = children.OfType<DataGridView>().Single();
                    var filter = children.OfType<CheckBox>().Single();
                    Require(table.Rows.Count == 3 && table.Rows[0].Cells[3].Value.ToString().Contains("[неполное]"), "неполный текст обозначен в истории");
                    filter.Checked = true;
                    Require(table.Rows.Count == 1 && table.Rows[0].Cells[3].Value.ToString().Contains("PreArm:"), "фильтр PreArm");
                    filter.Checked = false;
                    Require(table.Rows.Count == 3, "фильтр не удаляет сообщения");
                    state.Stop(null); state.Start(); snapshot = state.Snapshot(now);
                    viewer.UpdateMessages(snapshot.Messages, snapshot.MessageVersion);
                    Require(table.Rows.Count == 0, "история очищена только при новой сессии");
                }
                Console.WriteLine("Проверки окна сообщений: пройдены."); return 0;
            }
            catch (Exception ex) { Console.Error.WriteLine("Ошибка окна сообщений: " + ex); return 1; }
        }
        /// <summary>Перечисляет элементы окна.</summary>
        private static IEnumerable<Control> Descendants(Control parent)
        {
            foreach (Control child in parent.Controls) { yield return child; foreach (var nested in Descendants(child)) yield return nested; }
        }
        /// <summary>Останавливает проверку при нарушении условия.</summary>
        private static void Require(bool value, string name) { if (!value) throw new InvalidOperationException(name); }
    }
}
