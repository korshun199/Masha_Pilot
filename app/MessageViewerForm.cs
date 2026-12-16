using System;
using System.Drawing;
using System.Windows.Forms;

namespace MashaPilot
{
    /// <summary>Показывает ограниченную историю сообщений текущего сеанса.</summary>
    internal sealed class MessageViewerForm : Form
    {
        private readonly DataGridView grid = new DataGridView();
        private readonly CheckBox prearmOnly = new CheckBox();
        private readonly TextBox details = new TextBox();
        private StatusMessage[] messages = new StatusMessage[0];
        private long version = Int64.MinValue;

        /// <summary>Создаёт доступный только для чтения список сообщений.</summary>
        internal MessageViewerForm()
        {
            Text = "Сообщения автопилота";
            StartPosition = FormStartPosition.CenterParent;
            MinimumSize = new Size(620, 420); Size = new Size(850, 570);
            Font = new Font("Segoe UI", 10F); BackColor = Color.FromArgb(245, 248, 252);
            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(18), ColumnCount = 1, RowCount = 4 };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 70));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 30));
            Controls.Add(layout);
            var heading = new Label { Text = "История этого подключения · время получения на компьютере\nСообщения не подтверждают текущее состояние проверки.", Dock = DockStyle.Fill, ForeColor = Color.FromArgb(69, 84, 105), AutoEllipsis = true };
            layout.Controls.Add(heading, 0, 0);
            prearmOnly.Text = "Только сообщения PreArm"; prearmOnly.AutoSize = true; prearmOnly.CheckedChanged += FilterChanged;
            layout.Controls.Add(prearmOnly, 0, 1);
            grid.Dock = DockStyle.Fill; grid.ReadOnly = true; grid.AllowUserToAddRows = false; grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false; grid.RowHeadersVisible = false; grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false; grid.AutoGenerateColumns = false; grid.BackgroundColor = Color.White;
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "received", HeaderText = "Получено", Width = 145, SortMode = DataGridViewColumnSortMode.NotSortable });
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "severity", HeaderText = "Уровень", Width = 130, SortMode = DataGridViewColumnSortMode.NotSortable });
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "component", HeaderText = "Компонент", Width = 105, SortMode = DataGridViewColumnSortMode.NotSortable });
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "text", HeaderText = "Сообщение", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, SortMode = DataGridViewColumnSortMode.NotSortable });
            grid.SelectionChanged += SelectionChanged; layout.Controls.Add(grid, 0, 2);
            details.Dock = DockStyle.Fill; details.Multiline = true; details.ReadOnly = true; details.ScrollBars = ScrollBars.Vertical;
            details.AccessibleName = "Полный текст выбранного сообщения"; layout.Controls.Add(details, 0, 3);
        }

        /// <summary>Обновляет список только при изменении истории.</summary>
        internal void UpdateMessages(StatusMessage[] incoming, long currentVersion)
        {
            if (incoming == null) throw new ArgumentNullException("incoming");
            if (currentVersion == version) return;
            messages = incoming; version = currentVersion; Rebuild();
        }

        /// <summary>Показывает выбранный вид истории, сохраняя исходный текст.</summary>
        private void Rebuild()
        {
            var selected = grid.SelectedRows.Count > 0 ? grid.SelectedRows[0].Tag as StatusMessage : null;
            grid.Rows.Clear(); details.Text = String.Empty;
            for (int i = messages.Length - 1; i >= 0; i--)
            {
                var message = messages[i];
                if (prearmOnly.Checked && !message.Text.StartsWith("PreArm:", StringComparison.OrdinalIgnoreCase)) continue;
                string text = (message.Complete ? "" : "[неполное] ") + message.Text;
                int row = grid.Rows.Add(message.ReceivedLocal.ToString("dd.MM HH:mm:ss"), Severity(message.Severity), message.ComponentId.ToString(), text);
                grid.Rows[row].Tag = message;
                if (message.Severity <= 3) grid.Rows[row].DefaultCellStyle.ForeColor = Color.FromArgb(165, 39, 51);
                if (ReferenceEquals(message, selected)) grid.Rows[row].Selected = true;
            }
            SelectionChanged(null, EventArgs.Empty);
        }

        /// <summary>Преобразует уровень MAVLink в краткую подпись.</summary>
        private static string Severity(byte value)
        {
            switch (value)
            {
                case 0: return "Авария";
                case 1: return "Тревога";
                case 2: return "Критично";
                case 3: return "Ошибка";
                case 4: return "Предупреждение";
                case 5: return "Уведомление";
                case 6: return "Сведения";
                case 7: return "Отладка";
                default: return "Уровень " + value;
            }
        }
        /// <summary>Применяет фильтр без изменения истории.</summary>
        private void FilterChanged(object sender, EventArgs e) { Rebuild(); }
        /// <summary>Показывает полный текст выбранной строки.</summary>
        private void SelectionChanged(object sender, EventArgs e)
        {
            var message = grid.SelectedRows.Count > 0 ? grid.SelectedRows[0].Tag as StatusMessage : null;
            details.Text = message == null ? String.Empty : (message.Complete ? "" : "[неполное сообщение] ") + message.Text;
        }
    }
}
