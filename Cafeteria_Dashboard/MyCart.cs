using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Cafeteria_Dashboard
{
    public partial class MyCart : Form
    {

        public MyCart()
        {
            InitializeComponent();
            
        }

        private void MyCart_Load(object sender, EventArgs e)
        {

        }

        private void minimized_lbl_cart_Click(object sender, EventArgs e)
        {
            WindowControlActions.Minimize(this);
        }

        private void close__lbl_cart_Click(object sender, EventArgs e)
        {
            WindowControlActions.ExitApplication();
        }

        private void maximized_lbl_cart_Click(object sender, EventArgs e)
        {
            WindowControlActions.ToggleMaximize(this);
        }

        private void BackBtn_Click(object sender, EventArgs e)
        {
          


        }

    }
}
