using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Cafeteria_Dashboard
{
    public partial class Menu_CatalogForm : Form
    {
        public Menu_CatalogForm()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
        }

        private void Menu_CatalogForm_Load(object sender, EventArgs e)
        {

        }

        private void Minimizedlbl3_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void Maximizedlbl3_Click(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Maximized)
            {
                this.WindowState = FormWindowState.Normal;

            }
            else
            {
                this.WindowState = FormWindowState.Maximized;

            }
        }

        private void Closelbl3_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
