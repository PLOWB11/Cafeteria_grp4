using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Cafeteria_Dashboard
{
    public partial class CustomerNameForm : Form
    {
        public string EnteredCustomerName { get; private set; }
        public CustomerNameForm()
        {
            InitializeComponent();
            ApplyCafeteriaTheme();
        }

        private void ApplyCafeteriaTheme()
        {
            BackColor = Color.Maroon;
            ClientSize = new Size(520, 320);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Cafeteria";
            AcceptButton = EnterBTN;

            Namelbl.Text = "Enter your name";
            Namelbl.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            Namelbl.ForeColor = Color.White;
            Namelbl.Location = new Point(80, 68);
            Namelbl.AutoSize = true;

            Name_txtbox.Font = new Font("Segoe UI", 13F);
            Name_txtbox.Multiline = false;
            Name_txtbox.BorderStyle = BorderStyle.FixedSingle;
            Name_txtbox.Location = new Point(80, 125);
            Name_txtbox.Size = new Size(360, 36);

            EnterBTN.Text = "Continue";
            EnterBTN.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            EnterBTN.BackColor = Color.White;
            EnterBTN.ForeColor = Color.Maroon;
            EnterBTN.FlatStyle = FlatStyle.Flat;
            EnterBTN.FlatAppearance.BorderSize = 0;
            EnterBTN.Location = new Point(170, 205);
            EnterBTN.Size = new Size(180, 44);
            EnterBTN.Cursor = Cursors.Hand;

            Close_lbl1.ForeColor = Color.White;
            Close_lbl1.Cursor = Cursors.Hand;
            Close_lbl1.Location = new Point(482, 8);

            Minimized_lbl1.ForeColor = Color.White;
            Minimized_lbl1.Cursor = Cursors.Hand;
            Minimized_lbl1.Location = new Point(448, 14);
        }

        private void CustomerNameForm_Load(object sender, EventArgs e)
        {

        }

        private void EnterBTN_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Name_txtbox.Text))
            {
                MessageBox.Show("Please enter a customer name.");
                return;

            }
            EnteredCustomerName = Name_txtbox.Text.Trim();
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
