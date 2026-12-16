using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace MashaPilot
{
    /// <summary>Проверяет окно параметров на синтетических локальных файлах.</summary>
    internal static class ParameterUiChecks
    {
        /// <summary>Создаёт тестовые файлы и проверяет просмотр без устройства.</summary>
        [STAThread]
        private static int Main(string[] arguments)
        {
            try
            {
                if ((arguments.Length != 1 && arguments.Length != 2) || !Directory.Exists(arguments[0]))
                    throw new ArgumentException("Укажите новый каталог проверки.");
                string first = Path.Combine(arguments[0], "first.param");
                string second = Path.Combine(arguments[0], "second.param");
                string broken = Path.Combine(arguments[0], "broken.param");
                string firstText = "ANGLE_MAX,4500\nMOT_X,0.125\nSYSID_SW_MREV,120\n";
                WriteNew(first, firstText);
                WriteNew(second, "ANGLE_MAX,4501\nMOT_X,0.125\nADDED,7\n");
                WriteNew(broken, "ANGLE_MAX,not-a-number\n");

                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                using (var form = new ParameterViewerForm())
                {
                    form.Show();
                    Application.DoEvents();
                    var controls = Descendants(form).ToArray();
                    var table = controls.OfType<DataGridView>().Single();
                    var filter = controls.OfType<TextBox>().Single();
                    var changed = controls.OfType<CheckBox>().Single();
                    Require(table.ReadOnly, "таблица только для чтения");
                    form.LoadSnapshot(first, false);
                    Require(table.Rows.Count == 3, "просмотр первого файла");
                    form.LoadSnapshot(second, true);
                    Require(table.Rows.Count == 4, "сравнение двух файлов");
                    changed.Checked = true;
                    Require(table.Rows.Count == 3, "только изменённые или отсутствующие");
                    filter.Text = "angle";
                    Require(table.Rows.Count == 1 && table.Rows[0].Cells["result"].Value.ToString() == "Изменено", "поиск и статус сравнения");
                    try
                    {
                        form.LoadSnapshot(broken, false);
                        throw new InvalidOperationException("ошибочный файл принят");
                    }
                    catch (FormatException)
                    {
                        Require(table.Rows.Count == 1, "старые данные сохранены после ошибки");
                    }
                    if (arguments.Length == 2 && arguments[1] == "--preview")
                    {
                        // По запросу оставляем тестовое окно открытым для визуального просмотра.
                        filter.Text = "";
                        changed.Checked = false;
                        Application.Run(form);
                    }
                    form.Close();
                }
                Require(File.ReadAllText(first) == firstText, "исходный файл не изменён");
                Console.WriteLine("Проверки окна параметров: пройдены.");
                return 0;
            }
            catch (Exception exception)
            {
                Console.Error.WriteLine("Ошибка проверки окна параметров: " + exception.Message);
                return 1;
            }
        }

        /// <summary>Создаёт новый тестовый файл, не перезаписывая существующий.</summary>
        private static void WriteNew(string path, string content)
        {
            using (var stream = new FileStream(path, FileMode.CreateNew, FileAccess.Write))
            using (var writer = new StreamWriter(stream, Encoding.UTF8))
                writer.Write(content);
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
    }
}
