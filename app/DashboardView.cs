using System;
using System.Drawing;
using System.Diagnostics;
using System.Collections.Generic;
using System.Globalization;
using System.IO.Ports;
using System.Windows.Forms;

namespace MashaPilot
{
    /// <summary>Главная страница: явно показывает отсутствие телеметрии.</summary>
    internal sealed class DashboardView : UserControl
    {
        // Цвета информационных карточек и состояний.
        private static readonly Color Ink = Color.FromArgb(25, 39, 61);
        private static readonly Color Muted = Color.FromArgb(102, 119, 142);
        private static readonly Color Red = Color.FromArgb(190, 53, 65);
        private static readonly Color Canvas = Color.FromArgb(241, 245, 251);
        private static readonly Color Green = Color.FromArgb(28, 140, 91);
        // Модель и приёмник существуют только в этой работающей программе.
        private readonly TelemetryState telemetry = new TelemetryState();
        private readonly SerialTelemetry receiver;
        private readonly Timer timer = new Timer();
        private readonly Dictionary<uint, Label> sensorLabels = new Dictionary<uint, Label>();
        private Button linkButton;
        private Label armValue, armExplanation, batteryValue, altitudeValue, speedValue, footerState, sensorSummary;
        private Label messageSummary;
        private MessageViewerForm messageViewer;

        /// <summary>Событие открытия локального просмотра параметров.</summary>
        internal event EventHandler OpenParameters;

        /// <summary>Строит страницу без доступа к устройству или сети.</summary>
        internal DashboardView()
        {
            receiver = new SerialTelemetry(telemetry);
            Name = "dashboard";
            AccessibleName = "Главная: состояние аппарата";
            BackColor = Canvas;
            AutoScroll = true;
            var layout = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true, ColumnCount = 1, RowCount = 7, Padding = new Padding(30, 20, 30, 20), BackColor = Canvas };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 180));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 105));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 250));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
            Controls.Add(layout);

            var eyebrow = Label("МАША ПИЛОТ  /  ОБЗОР", 9, FontStyle.Bold, Color.FromArgb(57, 98, 167));
            eyebrow.TextAlign = ContentAlignment.MiddleLeft;
            layout.Controls.Add(eyebrow, 0, 0);
            var title = Label("Всё важное — перед полётом", 21, FontStyle.Bold, Ink);
            title.TextAlign = ContentAlignment.MiddleLeft;
            layout.Controls.Add(title, 0, 1);

            // Блок состояния не имитирует связь и готовность к запуску.
            var hero = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 3, Padding = new Padding(20, 14, 20, 12), Margin = new Padding(0, 0, 0, 4), BackColor = Color.FromArgb(28, 54, 91) };
            hero.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));
            hero.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
            hero.RowStyles.Add(new RowStyle(SizeType.Percent, 34));
            hero.RowStyles.Add(new RowStyle(SizeType.Percent, 33));
            hero.RowStyles.Add(new RowStyle(SizeType.Percent, 33));
            var heroTitle = Label("СОСТОЯНИЕ АППАРАТА", 9, FontStyle.Bold, Color.FromArgb(177, 200, 228));
            heroTitle.TextAlign = ContentAlignment.MiddleLeft;
            hero.Controls.Add(heroTitle, 0, 0);
            var link = new Button { Name = "connectionStatus", Text = "●  СВЯЗЬ  ·  НЕТ ПОДКЛЮЧЕНИЯ", AccessibleName = "Связь: нет подключения", Dock = DockStyle.Fill, Margin = new Padding(12, 3, 0, 3), FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(111, 44, 58), ForeColor = Color.White, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            linkButton = link;
            link.FlatAppearance.BorderColor = Color.FromArgb(213, 92, 103);
            link.Click += ConnectionClicked;
            hero.Controls.Add(link, 1, 0);
            var arm = Label("●  ARM: НЕТ ДАННЫХ", 17, FontStyle.Bold, Color.FromArgb(255, 160, 170));
            arm.Name = "armUnknown";
            armValue = arm;
            arm.TextAlign = ContentAlignment.MiddleLeft;
            hero.Controls.Add(arm, 0, 1);
            var armHint = Label("Проверки не получены", 9, FontStyle.Regular, Color.FromArgb(207, 220, 237));
            armExplanation = armHint;
            armHint.TextAlign = ContentAlignment.MiddleRight;
            hero.Controls.Add(armHint, 1, 1);
            messageSummary = Label("Сообщений пока нет", 9, FontStyle.Regular, Color.FromArgb(207, 220, 237));
            messageSummary.Name = "messageSummary";
            messageSummary.TextAlign = ContentAlignment.MiddleLeft;
            hero.Controls.Add(messageSummary, 0, 2);
            var messagesButton = new Button { Name = "openMessages", Text = "История сообщений", Dock = DockStyle.Fill, Margin = new Padding(12, 3, 0, 3), FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(43, 76, 118), ForeColor = Color.White, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            messagesButton.Click += OpenMessages;
            hero.Controls.Add(messagesButton, 1, 2);
            layout.Controls.Add(hero, 0, 2);

            var section = Label("ОСНОВНЫЕ ПОКАЗАТЕЛИ", 9, FontStyle.Bold, Muted);
            section.TextAlign = ContentAlignment.MiddleLeft;
            layout.Controls.Add(section, 0, 3);
            var metrics = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1, Margin = Padding.Empty };
            for (int i = 0; i < 3; i++) metrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.333F));
            metrics.Controls.Add(Metric("ПИТАНИЕ", "—  В", "SYS_STATUS", out batteryValue), 0, 0);
            metrics.Controls.Add(Metric("ВЫСОТА MSL", "—  м", "Над уровнем моря", out altitudeValue), 1, 0);
            metrics.Controls.Add(Metric("СКОРОСТЬ", "—  м/с", "Относительно земли", out speedValue), 2, 0);
            layout.Controls.Add(metrics, 0, 4);

            // Цвет всегда сопровождается подписью, чтобы не зависеть только от цвета.
            var sensors = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 5, BackColor = Color.White, Padding = new Padding(18, 8, 18, 8), Margin = new Padding(0, 8, 0, 0) };
            sensors.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            sensors.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            sensors.RowStyles.Add(new RowStyle(SizeType.Absolute, 43));
            for (int i = 0; i < 3; i++) sensors.RowStyles.Add(new RowStyle(SizeType.Percent, 33.333F));
            sensors.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
            var sensorTitle = Label("Датчики и системы", 13, FontStyle.Bold, Ink);
            sensorTitle.TextAlign = ContentAlignment.MiddleLeft;
            sensors.Controls.Add(sensorTitle, 0, 0);
            var sensorHint = Label("●  нет данных", 9, FontStyle.Bold, Red);
            sensorSummary = sensorHint;
            sensorHint.TextAlign = ContentAlignment.MiddleRight;
            sensors.Controls.Add(sensorHint, 1, 0);
            string[] names = { "Гироскоп", "Акселерометр", "Компас", "Барометр", "GPS", "Радиоприёмник" };
            uint[] masks = { 1, 2, 4, 8, 32, 65536 };
            for (int i = 0; i < names.Length; i++) sensors.Controls.Add(Sensor(names[i], masks[i]), i % 2, 1 + i / 2);
            var note = Label("Метки не являются разрешением на запуск двигателей.", 8, FontStyle.Regular, Muted);
            sensors.Controls.Add(note, 0, 4);
            sensors.SetColumnSpan(note, 2);
            layout.Controls.Add(sensors, 0, 5);

            var footer = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight, WrapContents = false, Margin = new Padding(0, 8, 0, 0) };
            var button = new Button { Text = "Посмотреть файлы параметров", AutoSize = true, Height = 36, BackColor = Color.White, ForeColor = Ink, FlatStyle = FlatStyle.Flat };
            button.Click += ParametersClicked;
            footer.Controls.Add(button);
            var warning = new Label { Text = "Нет соединения", AutoSize = true, ForeColor = Muted, Padding = new Padding(10, 10, 0, 0) };
            footerState = warning;
            footer.Controls.Add(warning);
            layout.Controls.Add(footer, 0, 6);
            timer.Interval = 250;
            timer.Tick += RefreshTelemetry;
            timer.Start();
        }

        /// <summary>Создаёт текстовый элемент с единым стилем и обрезкой длинных строк.</summary>
        private static Label Label(string value, float size, FontStyle style, Color color)
        {
            return new Label { Text = value, Dock = DockStyle.Fill, AutoEllipsis = true, Font = new Font("Segoe UI", size, style), ForeColor = color, Margin = Padding.Empty };
        }

        /// <summary>Создаёт карточку измерения, если значение отсутствует.</summary>
        private static Control Metric(string title, string value, string state, out Label valueLabel)
        {
            var card = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, BackColor = Color.White, Padding = new Padding(14, 8, 14, 6), Margin = new Padding(0, 0, 8, 0) };
            card.RowStyles.Add(new RowStyle(SizeType.Absolute, 22));
            card.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
            card.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            card.Controls.Add(Label(title, 8, FontStyle.Bold, Muted), 0, 0);
            valueLabel = Label(value, 16, FontStyle.Bold, Ink);
            card.Controls.Add(valueLabel, 0, 1);
            card.Controls.Add(Label(state, 8, FontStyle.Regular, Muted), 0, 2);
            return card;
        }

        /// <summary>Создаёт красную метку отсутствующих данных датчика.</summary>
        private Control Sensor(string name, uint mask)
        {
            var row = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Margin = new Padding(0, 2, 12, 2), BackColor = Color.FromArgb(247, 249, 253), Padding = new Padding(10, 0, 8, 0) };
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55));
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45));
            var title = Label(name, 9, FontStyle.Regular, Ink);
            title.TextAlign = ContentAlignment.MiddleLeft;
            var state = Label("●  Нет данных", 8, FontStyle.Bold, Red);
            state.Tag = name;
            state.TextAlign = ContentAlignment.MiddleRight;
            state.AccessibleName = name + ": нет данных";
            sensorLabels.Add(mask, state);
            row.Controls.Add(title, 0, 0);
            row.Controls.Add(state, 1, 0);
            return row;
        }

        /// <summary>Передаёт запрос главному окну, если обработчик подключён.</summary>
        private void ParametersClicked(object sender, EventArgs e)
        {
            var handler = OpenParameters;
            if (handler != null) handler(this, EventArgs.Empty);
        }

        /// <summary>Открывает историю сообщений без команд на контроллер.</summary>
        private void OpenMessages(object sender, EventArgs e)
        {
            try
            {
                if (messageViewer == null || messageViewer.IsDisposed)
                {
                    messageViewer = new MessageViewerForm();
                    var snapshot = telemetry.Snapshot(Stopwatch.GetTimestamp());
                    messageViewer.UpdateMessages(snapshot.Messages, snapshot.MessageVersion);
                    messageViewer.Show(this);
                }
                else messageViewer.Activate();
            }
            catch (Exception ex)
            { MessageBox.Show(this, "Не удалось открыть историю: " + ex.Message, "Сообщения", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        /// <summary>Выбирает порт и запускает или останавливает приём.</summary>
        private void ConnectionClicked(object sender, EventArgs e)
        {
            var current = telemetry.Snapshot(Stopwatch.GetTimestamp());
            if (current.PortOpen) { receiver.Dispose(); RefreshTelemetry(null, EventArgs.Empty); return; }
            try
            {
                receiver.Dispose();
                using (var dialog = new ConnectionForm())
                {
                    if (dialog.ShowDialog(this) != DialogResult.OK) return;
                    receiver.Start(dialog.PortName, dialog.BaudRate);
                }
            }
            catch (Exception ex)
            { MessageBox.Show(this, "Не удалось открыть порт: " + ex.Message, "Связь", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            RefreshTelemetry(null, EventArgs.Empty);
        }

        /// <summary>Отображает свежие данные и сбрасывает просроченные значения.</summary>
        private void RefreshTelemetry(object sender, EventArgs e)
        {
            var s = telemetry.Snapshot(Stopwatch.GetTimestamp());
            linkButton.Text = s.LinkFresh ? "●  СВЯЗЬ  ·  ПОДКЛЮЧЕНО" : s.PortOpen ? "●  СВЯЗЬ  ·  ОЖИДАНИЕ" : "●  СВЯЗЬ  ·  НЕТ ПОДКЛЮЧЕНИЯ";
            linkButton.AccessibleName = linkButton.Text;
            linkButton.BackColor = s.LinkFresh ? Color.FromArgb(25, 115, 77) : Color.FromArgb(111, 44, 58);
            linkButton.FlatAppearance.BorderColor = s.LinkFresh ? Color.FromArgb(64, 183, 120) : Color.FromArgb(213, 92, 103);
            bool prearm = s.SystemFresh && (s.Present & s.Enabled & s.Healthy & 0x10000000U) != 0;
            bool prearmKnown = s.SystemFresh && (s.Present & s.Enabled & 0x10000000U) != 0;
            armValue.Text = !s.LinkFresh ? "●  ARM: НЕТ ДАННЫХ" : s.Armed ? "●  ARM: ВКЛЮЧЁН" : !prearmKnown ? "●  ARM: НЕТ ДАННЫХ" : prearm ? "●  ПРОВЕРКИ ПРОЙДЕНЫ" : "●  ARM: НЕ ГОТОВ";
            armValue.ForeColor = !s.Armed && prearm && s.LinkFresh ? Color.FromArgb(130, 235, 181) : Color.FromArgb(255, 160, 170);
            armExplanation.Text = !s.LinkFresh ? "Проверки не получены" : s.Armed ? "Аппарат армирован" : !prearmKnown ? "Нет данных проверок" : prearm ? "По данным автопилота" : "Проверьте pre-arm";
            batteryValue.Text = s.SystemFresh && s.Voltage != UInt16.MaxValue ? (s.Voltage / 1000.0).ToString("0.00", CultureInfo.CurrentCulture) + "  В" : "—  В";
            altitudeValue.Text = s.HudFresh && !Single.IsNaN(s.Altitude) && !Single.IsInfinity(s.Altitude) ? s.Altitude.ToString("0.0", CultureInfo.CurrentCulture) + "  м" : "—  м";
            speedValue.Text = s.HudFresh && !Single.IsNaN(s.GroundSpeed) && !Single.IsInfinity(s.GroundSpeed) ? s.GroundSpeed.ToString("0.0", CultureInfo.CurrentCulture) + "  м/с" : "—  м/с";
            foreach (var pair in sensorLabels)
            {
                bool ok = s.SystemFresh && (s.Present & s.Enabled & s.Healthy & pair.Key) != 0;
                string text = !s.SystemFresh ? "Нет данных" : (s.Present & pair.Key) == 0 ? "Не обнаружен" : (s.Enabled & pair.Key) == 0 ? "Не включён" : ok ? "Работает" : "Ошибка";
                pair.Value.Text = "●  " + text;
                pair.Value.ForeColor = ok ? Green : Red;
                pair.Value.AccessibleName = (string)pair.Value.Tag + ": " + text.ToLowerInvariant();
            }
            sensorSummary.Text = s.SystemFresh ? "По данным SYS_STATUS" : "●  нет данных";
            sensorSummary.ForeColor = s.SystemFresh ? Muted : Red;
            footerState.Text = !String.IsNullOrEmpty(s.Error) ? s.Error : s.SignedRejected > 0 && !s.LinkFresh ? "Подписанные пакеты не поддерживаются" : s.LinkFresh ? "Система " + s.SystemId + " · приём без команд" : s.PortOpen ? (s.HadHeartbeat ? "Связь потеряна" : "Ожидание HEARTBEAT") : "Нет соединения";
            if (s.Messages.Length == 0) messageSummary.Text = "Сообщений пока нет";
            else
            {
                var last = s.Messages[s.Messages.Length - 1];
                messageSummary.Text = "Получено " + last.ReceivedLocal.ToString("HH:mm:ss") + " · " + (last.ComponentId == 1 ? "" : "компонент " + last.ComponentId + " · ") + (last.Complete ? "" : "[неполное] ") + last.Text;
            }
            if (messageViewer != null && !messageViewer.IsDisposed) messageViewer.UpdateMessages(s.Messages, s.MessageVersion);
        }

        /// <summary>Останавливает таймер и закрывает последовательный порт при закрытии окна.</summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing) { timer.Stop(); timer.Dispose(); receiver.Dispose(); }
            base.Dispose(disposing);
        }
    }
}
