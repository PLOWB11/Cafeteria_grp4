using Microsoft.VisualBasic.ApplicationServices;
using Cafeteria_Dashboard.Database;

namespace Cafeteria_Dashboard
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            try
            {
                CafeteriaDatabase.Initialize();
            }
            catch (Exception exception)
            {
                MessageBox.Show(
                    $"The cafeteria database could not be initialized. Make sure SQL Server Express or LocalDB is installed, running, and available through Windows authentication. You can set the CAFETERIA_SQL_SERVER environment variable for a custom SQL Server instance.\n\n{exception.Message}",
                    "Database connection error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            using (CustomerNameForm customerNameForm = new CustomerNameForm())
            {
                if (customerNameForm.ShowDialog() == DialogResult.OK)
                {
                   // Application.Run(new Menu_CatalogForm());
                   Application.Run(new dashboard(customerNameForm.EnteredCustomerName));
                    //Application.Run(new FavoritesForm());
                   // Application.Run(new DinnerSuggestionForm());
                }
            }
            //Application.Run(new Form1());
         //   Menu_CatalogForm menuForm = new Menu_CatalogForm();
        }
    }
}