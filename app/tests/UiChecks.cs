using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows.Forms;

namespace MashaPilot
{
    /// <summary>Проверяет окно и поиск без запуска внешней программы.</summary>
    internal static class UiChecks
    {
        /// <summary>Открывает только тестовое окно и проверяет его состояние.</summary>
        [STAThread]
        private static int Main()
        {
            try
            {
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);

                // Тестовая граница исключает запуск Mission Planner.
                var fake = new FakeStarter();
                using (var form = new MainForm(new ClassicLauncher(fake)))
                {
                    form.Show();
                    Application.DoEvents();
                    var controls = Descendants(form).ToArray();
                    var navigation = controls.OfType<ListBox>().Single();
                    var search = controls.OfType<TextBox>().Single();
                    var open = controls.OfType<Button>().Single(button => button.Text == "Открыть Mission Planner");
                    Require(navigation.Items.Count == 9, "начальный список разделов");
                    Require(!open.Enabled, "запуск недоступен до выбора файла");
                    var dashboard = controls.OfType<DashboardView>().Single();
                    Require(dashboard.Visible, "главная страница показана при запуске");
                    Require(controls.OfType<Button>().Any(button => button.Name == "connectionStatus" && button.Text.Contains("НЕТ ПОДКЛЮЧЕНИЯ")), "кнопка связи явно показывает отсутствие подключения");
                    Require(controls.OfType<Label>().Any(label => label.Name == "armUnknown" && label.Text.Contains("НЕТ ДАННЫХ")), "готовность ARM не выдумывается");
                    Require(controls.OfType<Label>().Count(label => label.AccessibleName != null && label.AccessibleName.EndsWith(": нет данных")) == 6, "датчики без телеметрии не показаны готовыми");

                    search.Text = "АККУМУЛЯТОР";
                    Application.DoEvents();
                    Require(navigation.Items.Count == 1 && navigation.Items[0].ToString() == "Оборудование", "поиск по смысловому слову");
                    Require(!dashboard.Visible, "при выборе раздела главная скрыта");
                    search.Text = "несуществующийраздел";
                    Application.DoEvents();
                    Require(navigation.Items.Count == 0 && controls.OfType<Label>().Any(label => label.Text == "Ничего не найдено"), "отсутствие результата");
                    search.Text = "";
                    Application.DoEvents();
                    Require(navigation.Items.Count == 9, "очистка поиска");
                    navigation.SelectedIndex = 0;
                    Application.DoEvents();
                    Require(dashboard.Visible, "возврат на главную страницу");
                    var homeParameters = controls.OfType<Button>().Single(button => button.Text == "Посмотреть файлы параметров");
                    homeParameters.PerformClick();
                    Application.DoEvents();
                    var homeViewer = Application.OpenForms.OfType<ParameterViewerForm>().Single();
                    Require(homeViewer.Text.Contains("Файлы параметров"), "открытие параметров с главной страницы");
                    homeViewer.Close();
                    navigation.SelectedIndex = 1;
                    Application.DoEvents();
                    var parameters = controls.OfType<Button>().Single(button => button.Text == "Открыть параметры");
                    parameters.PerformClick();
                    Application.DoEvents();
                    var viewer = Application.OpenForms.OfType<ParameterViewerForm>().Single();
                    Require(viewer.Text.Contains("Файлы параметров"), "открытие встроенного просмотра");
                    viewer.Close();
                    Require(fake.Count == 0, "окно не запускает другую программу автоматически");

                    form.Close();
                }
                Console.WriteLine("Проверки окна: пройдены.");
                return 0;
            }
            catch (Exception exception)
            {
                Console.Error.WriteLine("Ошибка проверки окна: " + exception.Message);
                return 1;
            }
        }

        /// <summary>Последовательно перечисляет дочерние элементы интерфейса.</summary>
        private static IEnumerable<Control> Descendants(Control parent)
        {
            foreach (Control child in parent.Controls)
            {
                yield return child;
                foreach (Control descendant in Descendants(child))
                    yield return descendant;
            }
        }

        /// <summary>Сообщает об ошибке, если условие проверки не выполнено.</summary>
        private static void Require(bool condition, string description)
        {
            if (!condition)
                throw new InvalidOperationException(description);
        }

        /// <summary>Фиктивная граница, которая не запускает процесс.</summary>
        private sealed class FakeStarter : IProcessStarter
        {
            // Счётчик попыток запуска.
            internal int Count;

            /// <summary>Запоминает попытку без создания процесса.</summary>
            public bool Start(ProcessStartInfo information)
            {
                Count++;
                return false;
            }
        }
    }
}
