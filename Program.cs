using System;
using System.Windows.Forms;

namespace DareDeck
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm(Settings.Load()));
        }
    }
}
