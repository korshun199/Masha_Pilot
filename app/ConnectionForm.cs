using System;
using System.Drawing;
using System.IO.Ports;
using System.Windows.Forms;

namespace MashaPilot
{
    /// <summary>Выбор последовательного порта без автоматического подключения.</summary>
    internal sealed class ConnectionForm : Form
    {
        private readonly ComboBox ports = new ComboBox();
        private readonly ComboBox baud = new ComboBox();
        private readonly Label note = new Label();
        internal string PortName { get { return ports.SelectedItem as string; } }
        internal int BaudRate { get { return Int32.Parse((string)baud.SelectedItem); } }

        /// <summary>Показывает список портов и стандартные скорости.</summary>
        internal ConnectionForm()
        {
            Text = "Связь с полётником";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(480, 290);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MinimizeBox = false; MaximizeBox = false;
            Font = new Font("Segoe UI", 10F);
            var grid = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(20), ColumnCount = 2, RowCount = 5 };
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 115));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            Controls.Add(grid);
            grid.Controls.Add(new Label { Text = "Порт", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, 0);
            ports.Dock = DockStyle.Fill; ports.DropDownStyle = ComboBoxStyle.DropDownList; grid.Controls.Add(ports, 1, 0);
            grid.Controls.Add(new Label { Text = "Скорость", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, 1);
            baud.Dock = DockStyle.Fill; baud.DropDownStyle = ComboBoxStyle.DropDownList;
            baud.Items.AddRange(new object[] { "115200", "57600", "230400", "460800", "921600", "38400", "19200", "9600" });
            baud.SelectedIndex = 0; grid.Controls.Add(baud, 1, 1);
            note.Text = "Только приём: программа не отправляет команды и не запрашивает частоту потока. Нужен уже передаваемый MAVLink. Подписанные сообщения пока не поддерживаются.";
            note.Dock = DockStyle.Fill; grid.Controls.Add(note, 0, 2); grid.SetColumnSpan(note, 2);
            var refresh = new Button { Text = "Обновить список портов", AutoSize = true, Dock = DockStyle.Left };
            refresh.Click += RefreshPorts; grid.Controls.Add(refresh, 0, 3); grid.SetColumnSpan(refresh, 2);
            var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft };
            var cancel = new Button { Text = "Отмена", DialogResult = DialogResult.Cancel, AutoSize = true };
            var connect = new Button { Text = "Подключиться", AutoSize = true }; connect.Click += ValidateAndClose;
            buttons.Controls.Add(cancel); buttons.Controls.Add(connect); grid.Controls.Add(buttons, 0, 4); grid.SetColumnSpan(buttons, 2);
            CancelButton = cancel; AcceptButton = connect;
            RefreshPorts(null, EventArgs.Empty);
        }
        /// <summary>Перечисляет порты и показывает ошибку вместо автоматического выбора устройства.</summary>
        private void RefreshPorts(object sender, EventArgs e)
        {
            ports.Items.Clear();
            try
            {
                var names = SerialPort.GetPortNames(); Array.Sort(names, StringComparer.OrdinalIgnoreCase);
                ports.Items.AddRange(names);
                if (ports.Items.Count == 0) note.Text = "COM-порты не найдены. Проверьте подключение и обновите список.";
                else note.Text = "Выберите порт и скорость. Только приём; подписанные сообщения не поддерживаются. Открытие USB-порта может перезапустить некоторые платы.";
            }
            catch (Exception ex) { note.Text = "Не удалось получить список портов: " + ex.Message; }
        }
        /// <summary>Не закрывает окно, пока пользователь не выбрал порт.</summary>
        private void ValidateAndClose(object sender, EventArgs e)
        {
            if (ports.SelectedItem == null || baud.SelectedItem == null) { MessageBox.Show(this, "Выберите порт и скорость.", "Связь", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            DialogResult = DialogResult.OK; Close();
        }
    }
}
