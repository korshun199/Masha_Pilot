using System;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace MashaPilot
{
    /// <summary>Показывает и сравнивает локальные файлы параметров только для чтения.</summary>
    internal sealed class ParameterViewerForm : Form
    {
        // Первый и второй прочитанные снимки.
        private ParameterSnapshot first;
        private ParameterSnapshot second;
        // Подписи выбранных файлов и состояния.
        private readonly Label firstLabel = new Label();
        private readonly Label secondLabel = new Label();
        private readonly Label status = new Label();
        // Фильтр имени и режим показа различий.
        private readonly TextBox filter = new TextBox();
        private readonly CheckBox differencesOnly = new CheckBox();
        // Кнопки сравнения и просмотра замечаний.
        private readonly Button compareButton = new Button();
        private readonly Button warningsButton = new Button();
        // Таблица значений, не допускающая редактирования.
        private readonly DataGridView table = new DataGridView();

        /// <summary>Создаёт окно локального просмотра без подключения к устройству.</summary>
        internal ParameterViewerForm()
        {
            Text = "Файлы параметров — Маша Пилот";
            StartPosition = FormStartPosition.CenterParent;
            MinimumSize = new Size(780, 520);
            Size = new Size(1020, 700);
            Font = new Font("Segoe UI", 10F);
            BackColor = Color.FromArgb(245, 248, 252);
            BuildLayout();
        }

        /// <summary>Создаёт элементы выбора файлов и таблицу.</summary>
        private void BuildLayout()
        {
            var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 6, Padding = new Padding(18) };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            Controls.Add(root);

            var title = new Label { Text = "Просмотр файлов параметров", Dock = DockStyle.Fill, Font = new Font(Font, FontStyle.Bold) };
            root.Controls.Add(title, 0, 0);
            var files = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2 };
            files.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 165));
            files.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            files.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            files.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            root.Controls.Add(files, 0, 1);
            var firstButton = new Button { Text = "Открыть файл…", Dock = DockStyle.Fill };
            firstButton.Click += OpenFirst;
            files.Controls.Add(firstButton, 0, 0);
            firstLabel.Text = "Первый файл не выбран";
            firstLabel.Dock = DockStyle.Fill;
            firstLabel.AutoEllipsis = true;
            firstLabel.TextAlign = ContentAlignment.MiddleLeft;
            files.Controls.Add(firstLabel, 1, 0);
            compareButton.Text = "Сравнить с…";
            compareButton.Dock = DockStyle.Fill;
            compareButton.Enabled = false;
            compareButton.Click += OpenSecond;
            files.Controls.Add(compareButton, 0, 1);
            secondLabel.Text = "Второй файл не выбран";
            secondLabel.Dock = DockStyle.Fill;
            secondLabel.AutoEllipsis = true;
            secondLabel.TextAlign = ContentAlignment.MiddleLeft;
            files.Controls.Add(secondLabel, 1, 1);

            var filters = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
            var filterLabel = new Label { Text = "Имя:", AutoSize = true, Padding = new Padding(0, 6, 0, 0) };
            filters.Controls.Add(filterLabel);
            filter.Width = 210;
            filter.AccessibleName = "Поиск параметра по имени";
            filter.TextChanged += FilterChanged;
            filters.Controls.Add(filter);
            differencesOnly.Text = "Только различия";
            differencesOnly.AutoSize = true;
            differencesOnly.Enabled = false;
            differencesOnly.CheckedChanged += FilterChanged;
            filters.Controls.Add(differencesOnly);
            warningsButton.Text = "Замечания";
            warningsButton.AutoSize = true;
            warningsButton.Enabled = false;
            warningsButton.Click += ShowWarnings;
            filters.Controls.Add(warningsButton);
            root.Controls.Add(filters, 0, 2);

            table.Dock = DockStyle.Fill;
            table.ReadOnly = true;
            table.BackgroundColor = Color.White;
            table.BorderStyle = BorderStyle.None;
            table.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            table.EnableHeadersVisualStyles = false;
            table.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(238, 243, 250);
            table.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(29, 43, 60);
            table.DefaultCellStyle.SelectionBackColor = Color.FromArgb(55, 102, 188);
            table.AllowUserToAddRows = false;
            table.AllowUserToDeleteRows = false;
            table.AllowUserToResizeRows = false;
            table.RowHeadersVisible = false;
            table.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            table.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            table.Columns.Add("name", "Параметр");
            table.Columns.Add("first", "Первый файл");
            table.Columns.Add("second", "Второй файл");
            table.Columns.Add("result", "Сравнение");
            table.Columns.Add("service", "Служебный");
            root.Controls.Add(table, 0, 3);

            status.Text = "Выберите файл .param или .parm.";
            status.Dock = DockStyle.Fill;
            status.AutoEllipsis = true;
            root.Controls.Add(status, 0, 4);
            var notice = new Label { Text = "Только локальные файлы: данные контроллера не запрашиваются и не изменяются.", Dock = DockStyle.Fill, ForeColor = Color.FromArgb(92, 106, 125), AutoEllipsis = true };
            root.Controls.Add(notice, 0, 5);
        }

        /// <summary>Предлагает выбрать первый файл и сохраняет старый снимок при ошибке.</summary>
        private void OpenFirst(object sender, EventArgs e)
        {
            OpenFile(false);
        }

        /// <summary>Предлагает выбрать второй файл для сравнения.</summary>
        private void OpenSecond(object sender, EventArgs e)
        {
            OpenFile(true);
        }

        /// <summary>Читает выбранный файл; при отмене или ошибке прежние данные сохраняются.</summary>
        private void OpenFile(bool isSecond)
        {
            try
            {
                using (var dialog = new OpenFileDialog())
                {
                    dialog.Title = isSecond ? "Выберите второй файл параметров" : "Выберите файл параметров";
                    dialog.Filter = "Файлы параметров|*.param;*.parm|Все файлы|*.*";
                    dialog.CheckFileExists = true;
                    dialog.Multiselect = false;
                    if (dialog.ShowDialog(this) != DialogResult.OK)
                        return;
                    LoadSnapshot(dialog.FileName, isSecond);
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(this, "Не удалось прочитать файл: " + exception.Message,
                    "Файлы параметров", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>Читает файл и обновляет окно только после успешного разбора.</summary>
        internal void LoadSnapshot(string path, bool isSecond)
        {
            if (isSecond && first == null)
                throw new InvalidOperationException("Сначала выберите первый файл.");
            var snapshot = ParameterSnapshot.ReadFile(path);
            if (isSecond)
            {
                second = snapshot;
                secondLabel.Text = "Второй файл: " + Path.GetFileName(path);
                differencesOnly.Enabled = true;
            }
            else
            {
                first = snapshot;
                second = null;
                firstLabel.Text = "Первый файл: " + Path.GetFileName(path);
                secondLabel.Text = "Второй файл не выбран";
                differencesOnly.Checked = false;
                differencesOnly.Enabled = false;
                compareButton.Enabled = true;
            }
            warningsButton.Enabled = first.Warnings.Count > 0 || (second != null && second.Warnings.Count > 0);
            RefreshRows();
        }

        /// <summary>Обновляет отображение при изменении фильтра.</summary>
        private void FilterChanged(object sender, EventArgs e)
        {
            RefreshRows();
        }

        /// <summary>Отображает значения и точное сравнение с учётом фильтров.</summary>
        private void RefreshRows()
        {
            table.Rows.Clear();
            if (first == null)
                return;
            string query = filter.Text.Trim();
            if (second == null)
            {
                foreach (var item in first.Values.OrderBy(entry => entry.Key, StringComparer.Ordinal))
                {
                    if (item.Key.IndexOf(query, StringComparison.OrdinalIgnoreCase) < 0)
                        continue;
                    table.Rows.Add(item.Key, Format(item.Value), "—", "Не сравнивался", item.Value.IgnoredByMissionPlanner ? "Да" : "");
                }
            }
            else
            {
                foreach (var item in ParameterComparison.Compare(first, second))
                {
                    if (item.Name.IndexOf(query, StringComparison.OrdinalIgnoreCase) < 0 ||
                        (differencesOnly.Checked && item.State == ComparisonState.Equal))
                        continue;
                    bool service = (item.First != null && item.First.IgnoredByMissionPlanner) ||
                        (item.Second != null && item.Second.IgnoredByMissionPlanner);
                    table.Rows.Add(item.Name, Format(item.First), Format(item.Second), Describe(item.State), service ? "Да" : "");
                }
            }
            int warningCount = first.Warnings.Count + (second == null ? 0 : second.Warnings.Count);
            status.Text = "Показано: " + table.Rows.Count + " · замечаний: " + warningCount +
                " · служебные имена Mission Planner не импортирует";
        }

        /// <summary>Представляет значение с точкой или отмечает отсутствие записи.</summary>
        private static string Format(ParameterValue value)
        {
            return value == null ? "—" : value.Value.ToString("R", CultureInfo.InvariantCulture);
        }

        /// <summary>Возвращает понятное название результата сравнения.</summary>
        private static string Describe(ComparisonState state)
        {
            switch (state)
            {
                case ComparisonState.Equal: return "Совпадает";
                case ComparisonState.Changed: return "Изменено";
                case ComparisonState.OnlyFirst: return "Только в первом";
                case ComparisonState.OnlySecond: return "Только во втором";
                default: return "Неизвестно";
            }
        }

        /// <summary>Показывает первые замечания, не записывая содержимое файла в журнал.</summary>
        private void ShowWarnings(object sender, EventArgs e)
        {
            if (first == null)
                return;
            var messages = first.Warnings.Select(message => "Первый файл: " + message);
            if (second != null)
                messages = messages.Concat(second.Warnings.Select(message => "Второй файл: " + message));
            var list = messages.ToList();
            string text = String.Join(Environment.NewLine, list.Take(30).ToArray());
            if (list.Count > 30)
                text += Environment.NewLine + "Показаны первые 30 из " + list.Count + ".";
            MessageBox.Show(this, text, "Замечания при чтении", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
