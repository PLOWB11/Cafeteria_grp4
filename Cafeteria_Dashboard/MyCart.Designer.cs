namespace Cafeteria_Dashboard
{
    partial class MyCart
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            label4 = new Label();
            close__lbl_cart = new Label();
            maximized_lbl_cart = new Label();
            minimized_lbl_cart = new Label();
            Checkoutbtn = new Button();
            addedtocartfoodspanel_fl = new FlowLayoutPanel();
            BackBtn = new Button();
            CancelBtn = new Button();
            Receipt_panel = new FlowLayoutPanel();
            Add_moreBTN = new Button();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel1.BackColor = Color.Maroon;
            panel1.Controls.Add(label4);
            panel1.Controls.Add(close__lbl_cart);
            panel1.Controls.Add(maximized_lbl_cart);
            panel1.Controls.Add(minimized_lbl_cart);
            panel1.Location = new Point(2, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(1435, 45);
            panel1.TabIndex = 0;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 14F);
            label4.ForeColor = Color.White;
            label4.Location = new Point(5, 4);
            label4.Name = "label4";
            label4.Size = new Size(78, 25);
            label4.TabIndex = 4;
            label4.Text = "My Cart";
            // 
            // close__lbl_cart
            // 
            close__lbl_cart.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            close__lbl_cart.AutoSize = true;
            close__lbl_cart.ForeColor = Color.White;
            close__lbl_cart.Location = new Point(1400, 16);
            close__lbl_cart.Name = "close__lbl_cart";
            close__lbl_cart.Size = new Size(15, 15);
            close__lbl_cart.TabIndex = 3;
            close__lbl_cart.Text = "X";
            close__lbl_cart.Click += close__lbl_cart_Click;
            // 
            // maximized_lbl_cart
            // 
            maximized_lbl_cart.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            maximized_lbl_cart.AutoSize = true;
            maximized_lbl_cart.Font = new Font("Segoe UI", 12F);
            maximized_lbl_cart.ForeColor = Color.White;
            maximized_lbl_cart.Location = new Point(1364, 10);
            maximized_lbl_cart.Name = "maximized_lbl_cart";
            maximized_lbl_cart.Size = new Size(20, 21);
            maximized_lbl_cart.TabIndex = 2;
            maximized_lbl_cart.Text = "□";
            maximized_lbl_cart.Click += maximized_lbl_cart_Click;
            // 
            // minimized_lbl_cart
            // 
            minimized_lbl_cart.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            minimized_lbl_cart.AutoSize = true;
            minimized_lbl_cart.ForeColor = Color.White;
            minimized_lbl_cart.Location = new Point(1325, 15);
            minimized_lbl_cart.Name = "minimized_lbl_cart";
            minimized_lbl_cart.Size = new Size(22, 15);
            minimized_lbl_cart.TabIndex = 1;
            minimized_lbl_cart.Text = "___";
            minimized_lbl_cart.Click += minimized_lbl_cart_Click;
            // 
            // Checkoutbtn
            // 
            Checkoutbtn.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            Checkoutbtn.BackColor = Color.Maroon;
            Checkoutbtn.FlatStyle = FlatStyle.Flat;
            Checkoutbtn.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            Checkoutbtn.ForeColor = SystemColors.ButtonHighlight;
            Checkoutbtn.Location = new Point(1287, 730);
            Checkoutbtn.Name = "Checkoutbtn";
            Checkoutbtn.Size = new Size(139, 45);
            Checkoutbtn.TabIndex = 1;
            Checkoutbtn.Text = "Checkout";
            Checkoutbtn.UseVisualStyleBackColor = false;
            // 
            // addedtocartfoodspanel_fl
            // 
            addedtocartfoodspanel_fl.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            addedtocartfoodspanel_fl.AutoScroll = true;
            addedtocartfoodspanel_fl.BackColor = Color.Maroon;
            addedtocartfoodspanel_fl.Location = new Point(12, 66);
            addedtocartfoodspanel_fl.Name = "addedtocartfoodspanel_fl";
            addedtocartfoodspanel_fl.Size = new Size(697, 643);
            addedtocartfoodspanel_fl.TabIndex = 2;
            // 
            // BackBtn
            // 
            BackBtn.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            BackBtn.BackColor = Color.White;
            BackBtn.FlatStyle = FlatStyle.Flat;
            BackBtn.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            BackBtn.ForeColor = Color.Black;
            BackBtn.Location = new Point(12, 730);
            BackBtn.Name = "BackBtn";
            BackBtn.Size = new Size(115, 45);
            BackBtn.TabIndex = 3;
            BackBtn.Text = "Back";
            BackBtn.UseVisualStyleBackColor = false;
            BackBtn.Click += BackBtn_Click;
            // 
            // CancelBtn
            // 
            CancelBtn.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            CancelBtn.BackColor = Color.Maroon;
            CancelBtn.FlatStyle = FlatStyle.Flat;
            CancelBtn.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            CancelBtn.ForeColor = SystemColors.ButtonHighlight;
            CancelBtn.Location = new Point(1166, 730);
            CancelBtn.Name = "CancelBtn";
            CancelBtn.Size = new Size(115, 45);
            CancelBtn.TabIndex = 4;
            CancelBtn.Text = "Cancel";
            CancelBtn.UseVisualStyleBackColor = false;
            // 
            // Receipt_panel
            // 
            Receipt_panel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            Receipt_panel.BackColor = Color.Maroon;
            Receipt_panel.Location = new Point(755, 66);
            Receipt_panel.Name = "Receipt_panel";
            Receipt_panel.Size = new Size(671, 643);
            Receipt_panel.TabIndex = 5;
            // 
            // Add_moreBTN
            // 
            Add_moreBTN.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            Add_moreBTN.BackColor = Color.Maroon;
            Add_moreBTN.FlatStyle = FlatStyle.Flat;
            Add_moreBTN.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            Add_moreBTN.ForeColor = SystemColors.ButtonHighlight;
            Add_moreBTN.Location = new Point(153, 730);
            Add_moreBTN.Name = "Add_moreBTN";
            Add_moreBTN.Size = new Size(127, 45);
            Add_moreBTN.TabIndex = 6;
            Add_moreBTN.Text = "Add More";
            Add_moreBTN.UseVisualStyleBackColor = false;
            // 
            // MyCart
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.AntiqueWhite;
            ClientSize = new Size(1438, 787);
            Controls.Add(Add_moreBTN);
            Controls.Add(Receipt_panel);
            Controls.Add(CancelBtn);
            Controls.Add(BackBtn);
            Controls.Add(addedtocartfoodspanel_fl);
            Controls.Add(Checkoutbtn);
            Controls.Add(panel1);
            Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            FormBorderStyle = FormBorderStyle.None;
            MinimizeBox = false;
            Name = "MyCart";
            Text = "MyCart";
            WindowState = FormWindowState.Maximized;
            Load += MyCart_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label minimized_lbl_cart;
        private Label maximized_lbl_cart;
        private Label label4;
        private Label close__lbl_cart;
        private Button Checkoutbtn;
        private FlowLayoutPanel addedtocartfoodspanel_fl;
        private Button BackBtn;
        private Button CancelBtn;
        private FlowLayoutPanel Receipt_panel;
        private Button Add_moreBTN;
    }
}