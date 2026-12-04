    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Data;
    using System.Drawing;
    using System.Text;
    using System.Windows.Forms;

    namespace Cafeteria_Dashboard
    {
        public partial class Username : Form
        {
        public string EnteredUsername { get; private set; }
        public Username()
            {
                InitializeComponent();
            }

            private void Username_Load(object sender, EventArgs e)
            {

            }

            private void EnterBTN_Click(object sender, EventArgs e)
            {
                if (string.IsNullOrWhiteSpace(Name_txtbox.Text))
                {
                    MessageBox.Show("Please enter a username.");
                    return;
                    
                }
            EnteredUsername = Name_txtbox.Text.Trim();
            this.DialogResult = DialogResult.OK;

        }

            private void Close_lbl1_Click(object sender, EventArgs e)
            {
                this.Close();
        }

            private void Minimized_lbl1_Click(object sender, EventArgs e)
            {
                this.WindowState = FormWindowState.Minimized;
            }
        }
    }
