using Microsoft.VisualBasic.ApplicationServices;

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
            using (Username usernameForm = new Username())
            {
                if (usernameForm.ShowDialog() == DialogResult.OK)
                {
                   // Application.Run(new Menu_CatalogForm());
                   //Application.Run(new dashboard(usernameForm.EnteredUsername));
                    //Application.Run(new FavoritesForm());
                    Application.Run(new DinnerSuggestionForm());
                }
            }
            //Application.Run(new Form1());
         //   Menu_CatalogForm menuForm = new Menu_CatalogForm();
        }
    }
}