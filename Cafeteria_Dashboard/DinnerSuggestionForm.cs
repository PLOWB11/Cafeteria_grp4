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
        public DinnerSuggestionForm()
        {
            InitializeComponent();
        }

        private void DinnerSuggestionForm_Load(object sender, EventArgs e)
        {

        }

        private void Minimizedlbl2_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {
            this.Close();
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
            this.WindowState = FormWindowState.Minimized;
        }
    }
}
