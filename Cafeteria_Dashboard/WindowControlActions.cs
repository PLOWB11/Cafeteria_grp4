using System.Windows.Forms;

namespace Cafeteria_Dashboard
{
    internal static class WindowControlActions
    {
        public static void ExitApplication()
        {
            Application.Exit();
        }

        public static void Minimize(Form form)
        {
            GetWindow(form).WindowState = FormWindowState.Minimized;
        }

        public static void ToggleMaximize(Form form)
        {
            var window = GetWindow(form);
            window.WindowState = window.WindowState == FormWindowState.Maximized
                ? FormWindowState.Normal
                : FormWindowState.Maximized;
        }

        private static Form GetWindow(Form form)
        {
            return form.TopLevel ? form : form.ParentForm ?? form;
        }
    }
}
