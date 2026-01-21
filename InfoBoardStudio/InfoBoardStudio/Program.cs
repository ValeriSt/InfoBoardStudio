using System;
using System.Windows.Forms;
using InfoBoardStudio.UI;

namespace InfoBoardStudio
{
    // Валери Стоянов F116382
    // Application entry point.
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Application.Run(new MainForm());
        }
    }
}
