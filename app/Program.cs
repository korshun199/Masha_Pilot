using System;
using System.Windows.Forms;

namespace MashaPilot
{
    /// <summary>Точка входа новой оболочки.</summary>
    internal static class Program
    {
        /// <summary>Запускает интерфейс и показывает необработанную ошибку.</summary>
        [STAThread]
        private static void Main()
        {
            try
            {
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new MainForm(new ClassicLauncher(new SystemProcessStarter())));
            }
            catch (Exception error)
            {
                MessageBox.Show("Не удалось запустить окно: " + error.Message,
                    "Маша Пилот", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
