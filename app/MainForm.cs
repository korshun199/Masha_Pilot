using System;
using System.Drawing;
using System.Windows.Forms;

namespace MashaPilot
{
    /// <summary>Первое окно новой оболочки с навигацией и доступом к Mission Planner.</summary>
    internal sealed class MainForm : Form
    {
        // Средство запуска выбранной пользователем программы.
        private readonly ClassicLauncher launcher;
        // Поле поиска по названиям и описаниям разделов.
        private readonly TextBox search = new TextBox();
        // Список разделов интерфейса.
        private readonly ListBox navigation = new ListBox();
        // Заголовок выбранного раздела.
        private readonly Label sectionTitle = new Label();
        // Описание выбранной задачи.
        private readonly Label sectionDescription = new Label();
        // Подсказка о расположении функций в исходной программе.
        private readonly Label sectionHint = new Label();
        // Путь к выбранному файлу на время работы окна.
        private readonly Label selectedFile = new Label();
        // Кнопка осознанного запуска выбранного файла.
        private readonly Button openButton = new Button();
        // Выбранный путь; на диск и в настройки он не записывается.
        private string selectedPath;
        // Открытое окно локальных файлов параметров.
        private ParameterViewerForm parameterViewer;
        // Представление главной страницы и остальных разделов.
        private readonly DashboardView dashboard = new DashboardView();
        private TableLayoutPanel content;

        /// <summary>Создаёт окно и подключает обработчики только к локальным действиям.</summary>
        internal MainForm(ClassicLauncher selectedLauncher)
        {
            if (selectedLauncher == null)
                throw new ArgumentNullException("selectedLauncher");
            launcher = selectedLauncher;
            Text = "Маша Пилот";
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(850, 600);
            Size = new Size(1180, 760);
            Font = new Font("Segoe UI", 10F);
            BackColor = Color.FromArgb(245, 248, 252);

            BuildLayout();
            PopulateNavigation();
        }

        /// <summary>Создаёт основную разметку и элементы управления.</summary>
        private void BuildLayout()
        {
            // Корневая таблица сохраняет боковую навигацию при изменении размера окна.
            var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 220));
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            Controls.Add(root);

            // Боковая панель содержит название и фильтруемый список задач.
            var side = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, BackColor = Color.White, Padding = new Padding(18) };
            side.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            side.RowStyles.Add(new RowStyle(SizeType.Absolute, 70));
            side.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
            side.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            side.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            root.Controls.Add(side, 0, 0);
            var brand = new Label { Text = "✦  Маша Пилот", Dock = DockStyle.Fill, Font = new Font(Font, FontStyle.Bold), ForeColor = Color.FromArgb(35, 83, 171), TextAlign = ContentAlignment.MiddleLeft };
            side.Controls.Add(brand, 0, 0);
            var searchLabel = new Label { Text = "Поиск по разделам", Dock = DockStyle.Fill, ForeColor = Color.FromArgb(92, 106, 125) };
            side.Controls.Add(searchLabel, 0, 1);
            search.Dock = DockStyle.Top;
            search.AccessibleName = "Поиск по разделам";
            search.TextChanged += SearchChanged;
            side.Controls.Add(search, 0, 2);
            navigation.Dock = DockStyle.Fill;
            navigation.BorderStyle = BorderStyle.None;
            navigation.IntegralHeight = false;
            navigation.AccessibleName = "Разделы";
            navigation.SelectedIndexChanged += NavigationChanged;
            side.Controls.Add(navigation, 0, 3);

            // Правая часть показывает выбранную задачу и честное состояние оболочки.
            content = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 6, Padding = new Padding(36, 24, 36, 20) };
            content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 65));
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 70));
            content.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
            var pageHost = new Panel { Dock = DockStyle.Fill };
            root.Controls.Add(pageHost, 1, 0);
            pageHost.Controls.Add(content);
            dashboard.Dock = DockStyle.Fill;
            dashboard.OpenParameters += OpenParameters;
            pageHost.Controls.Add(dashboard);

            var banner = new Label { Text = "Ранняя версия  ·  управление доступно в Mission Planner", Dock = DockStyle.Fill, ForeColor = Color.FromArgb(92, 106, 125), AutoEllipsis = true };
            content.Controls.Add(banner, 0, 0);
            sectionTitle.Dock = DockStyle.Fill;
            sectionTitle.Font = new Font(Font.FontFamily, 21F, FontStyle.Bold);
            sectionTitle.ForeColor = Color.FromArgb(29, 43, 60);
            content.Controls.Add(sectionTitle, 0, 1);
            sectionDescription.Dock = DockStyle.Fill;
            sectionDescription.Font = new Font(Font.FontFamily, 12F);
            sectionDescription.ForeColor = Color.FromArgb(69, 84, 105);
            content.Controls.Add(sectionDescription, 0, 2);
            sectionHint.Dock = DockStyle.Fill;
            sectionHint.ForeColor = Color.FromArgb(69, 84, 105);
            content.Controls.Add(sectionHint, 0, 3);

            // Локальный просмотр и доступ в исходную программу разделены.
            var actions = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
            actions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            actions.RowStyles.Add(new RowStyle(SizeType.Absolute, 84));
            actions.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            content.Controls.Add(actions, 0, 4);
            var parameterCard = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Padding = new Padding(14), BackColor = Color.White };
            parameterCard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            parameterCard.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            actions.Controls.Add(parameterCard, 0, 0);
            var parameterLabel = new Label { Text = "Локальные файлы параметров", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, AutoEllipsis = true };
            parameterCard.Controls.Add(parameterLabel, 0, 0);
            var parameterButton = new Button { Text = "Открыть параметры", AutoSize = true, Height = 34, Anchor = AnchorStyles.Right };
            parameterButton.Click += OpenParameters;
            parameterCard.Controls.Add(parameterButton, 1, 0);

            var card = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, Padding = new Padding(20), BackColor = Color.White };
            card.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            card.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            card.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            card.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            card.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            actions.Controls.Add(card, 0, 1);
            var cardTitle = new Label { Text = "Открыть инструменты Mission Planner", Dock = DockStyle.Fill, Font = new Font(Font, FontStyle.Bold), AutoEllipsis = true };
            card.Controls.Add(cardTitle, 0, 0);
            selectedFile.Text = "Файл программы пока не выбран";
            selectedFile.Dock = DockStyle.Fill;
            selectedFile.AutoEllipsis = true;
            selectedFile.ForeColor = Color.FromArgb(92, 106, 125);
            card.Controls.Add(selectedFile, 0, 1);
            var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
            var chooseButton = new Button { Text = "Выбрать файл…", AutoSize = true, Height = 34, FlatStyle = FlatStyle.System };
            chooseButton.Click += ChooseProgram;
            buttons.Controls.Add(chooseButton);
            openButton.Text = "Открыть Mission Planner";
            openButton.AutoSize = true;
            openButton.Height = 34;
            openButton.Enabled = false;
            openButton.Click += OpenProgram;
            buttons.Controls.Add(openButton);
            card.Controls.Add(buttons, 0, 2);
            var note = new Label { Text = "Mission Planner откроется в отдельном окне со своими настройками и плагинами.", Dock = DockStyle.Fill, ForeColor = Color.FromArgb(92, 106, 125), AutoEllipsis = true };
            card.Controls.Add(note, 0, 3);

            var footer = new Label { Text = "Новая оболочка пока не подключается к контроллеру", Dock = DockStyle.Fill, ForeColor = Color.FromArgb(92, 106, 125), AutoEllipsis = true };
            content.Controls.Add(footer, 0, 5);
        }

        /// <summary>Обновляет список разделов по поисковому запросу.</summary>
        private void PopulateNavigation()
        {
            // Сохраняем выбранный раздел при изменении фильтра, если он ещё подходит.
            var previous = navigation.SelectedItem as Section;
            string query = search.Text.Trim();
            navigation.BeginUpdate();
            try
            {
                navigation.Items.Clear();
                foreach (var section in NavigationCatalog.Find(query))
                    navigation.Items.Add(section);
                if (previous != null && navigation.Items.Contains(previous))
                    navigation.SelectedItem = previous;
                else if (navigation.Items.Count > 0)
                    navigation.SelectedIndex = 0;
                else
                {
                    dashboard.Visible = false;
                    content.Visible = true;
                    sectionTitle.Text = "Ничего не найдено";
                    sectionDescription.Text = "Попробуйте другое слово или очистите поиск.";
                    sectionHint.Text = "";
                }
            }
            finally
            {
                navigation.EndUpdate();
            }
        }

        /// <summary>Обрабатывает изменение поискового запроса.</summary>
        private void SearchChanged(object sender, EventArgs e)
        {
            PopulateNavigation();
        }

        /// <summary>Показывает описание выбранного раздела.</summary>
        private void NavigationChanged(object sender, EventArgs e)
        {
            var section = navigation.SelectedItem as Section;
            if (section == null)
                return;
            bool isHome = section.Name == "Главная";
            dashboard.Visible = isHome;
            content.Visible = !isHome;
            sectionTitle.Text = section.Name;
            sectionDescription.Text = section.Description;
            sectionHint.Text = section.Hint;
        }

        /// <summary>Позволяет выбрать существующий EXE без его запуска.</summary>
        private void ChooseProgram(object sender, EventArgs e)
        {
            try
            {
                using (var dialog = new OpenFileDialog())
                {
                    dialog.Title = "Выберите MissionPlanner.exe";
                    dialog.Filter = "Mission Planner|MissionPlanner.exe|Приложения Windows|*.exe";
                    dialog.CheckFileExists = true;
                    dialog.Multiselect = false;
                    if (dialog.ShowDialog(this) != DialogResult.OK)
                        return;

                    string path;
                    string error;
                    if (!ClassicLauncher.TryValidate(dialog.FileName, out path, out error))
                    {
                        MessageBox.Show(this, error, "Маша Пилот", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    selectedPath = path;
                    selectedFile.Text = path;
                    openButton.Enabled = true;
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(this, "Не удалось выбрать файл: " + exception.Message,
                    "Маша Пилот", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>Открывает выбранную программу и показывает ошибки запуска.</summary>
        private void OpenProgram(object sender, EventArgs e)
        {
            string error;
            if (!launcher.TryStart(selectedPath, out error))
                MessageBox.Show(this, error, "Маша Пилот", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        /// <summary>Открывает самостоятельный просмотр локальных файлов параметров.</summary>
        private void OpenParameters(object sender, EventArgs e)
        {
            try
            {
                if (parameterViewer == null || parameterViewer.IsDisposed)
                {
                    parameterViewer = new ParameterViewerForm();
                    parameterViewer.Show(this);
                }
                else
                {
                    parameterViewer.Activate();
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(this, "Не удалось открыть просмотр параметров: " + exception.Message,
                    "Маша Пилот", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}
