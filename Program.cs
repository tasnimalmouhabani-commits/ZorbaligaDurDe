using System;
using System.Windows.Forms;
using ZorbaligaDurDe.Data;
using ZorbaligaDurDe.Forms;

namespace ZorbaligaDurDe
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            DatabaseHelper.InitializeDatabase();

            Application.Run(new LoginForm());
        }
    }
}