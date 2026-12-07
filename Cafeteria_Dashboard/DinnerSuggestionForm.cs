using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Cafeteria_Dashboard
{
    public partial class DinnerSuggestionForm : Form
    {
        private readonly dashboard? dashboardForm;

        public DinnerSuggestionForm() : this(null)
        {
        }

        public DinnerSuggestionForm(dashboard? dashboardForm)
        {
            InitializeComponent();
            this.dashboardForm = dashboardForm;
        }

        private void DinnerSuggestionForm_Load(object sender, EventArgs e)
        {

        }

        private void Minimizedlbl2_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void label2_Click(object sender, EventArgs e)
        {
            ReturnToDashboard();
        }

        private void backButton_Click(object sender, EventArgs e)
        {
            ReturnToDashboard();
        }

        private void ReturnToDashboard()
        {
            if (dashboardForm != null)
            {
                dashboardForm.Show();
                dashboardForm.Activate();
            }

            Close();
        }

        private void label1_Click(object sender, EventArgs e)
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

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            
        }
    }
}
