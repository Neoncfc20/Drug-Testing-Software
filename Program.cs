using Microsoft.Win32;
using System.Configuration;

namespace Testing
{
    internal static class Program
    {
        internal static bool approved = false;
        internal static bool admin = false;

        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            ConnectionStringManager(); 
            if (!DatabaseConnection.InitializeTables())
            {
                MessageBox.Show("Database tables could not be found or created. Exiting...");
                return;
            }

            while (!approved)
            {
                Application.Run(new Login());
            }

            Application.Run(new BaseWindow());
        }

        private static void ConnectionStringManager()
        {
            RegistryKey key = Registry.ClassesRoot.CreateSubKey("SOFTWARE\\DrugTester");
            if (key.GetValue("ConnectionString") == null)
            {
                ConnectionString form = new ConnectionString(key);
                form.ShowDialog();
            }
            else
            {
                DatabaseConstants.connectionString = key.GetValue("ConnectionString").ToString();
            }
        }
    }
}