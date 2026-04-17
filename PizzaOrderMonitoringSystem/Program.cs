using System;
using System.Windows.Forms;

namespace PizzaOrderMonitoringSystem
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            SQLitePCL.Batteries.Init();
            Database.Initialize();
            Application.Run(new LoginForm());
        }
    }
}
