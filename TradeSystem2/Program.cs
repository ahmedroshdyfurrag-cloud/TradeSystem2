using System;
using System.Windows.Forms;

namespace TradeSystem2
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // مهم جداً لتقليل رعشة الـ Layout في WinForms
            Application.Run(new frmLogin());
        }
    }
}