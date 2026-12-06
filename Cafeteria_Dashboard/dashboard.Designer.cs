namespace Cafeteria_Dashboard
{
    partial class dashboard
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(dashboard));
            label1 = new Label();
            Dashboardpanel_leftside = new Panel();
            ds_icon = new PictureBox();
            menu_icon = new PictureBox();
            favorites_icon = new PictureBox();
            DinnerSuggestionlbl = new Label();
            label2 = new Label();
            Favoritelbl = new Label();
            greet = new Label();
            label5 = new Label();
            panel2 = new Panel();
            Close_lbl = new Label();
            Maximized_lbl = new Label();
            Minimized_lbl = new Label();
            flowLayoutPanel1 = new FlowLayoutPanel();
            pictureBox1 = new PictureBox();
            SearchbarTxtbox = new TextBox();
            panel3 = new Panel();
            panel4 = new Panel();
            panel8 = new Panel();
            panel7 = new Panel();
            panel5 = new Panel();
            panel1 = new Panel();
            bestseller_lbl = new Label();
            Dashboardpanel_rightside = new Panel();
            panel6 = new Panel();
            panel12 = new Panel();
            panel11 = new Panel();
            panel10 = new Panel();
            panel9 = new Panel();
            Recentlyadded_lbl = new Label();
            Dashboardpanel_leftside.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)ds_icon).BeginInit();
            ((System.ComponentModel.ISupportInitialize)menu_icon).BeginInit();
            ((System.ComponentModel.ISupportInitialize)favorites_icon).BeginInit();
            panel2.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel3.SuspendLayout();
            panel4.SuspendLayout();
            panel6.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(8, 4);
            label1.Name = "label1";
            label1.Size = new Size(82, 20);
            label1.TabIndex = 0;
            label1.Text = "CAFETERIA";
            label1.Click += label1_Click;
            // 
            // Dashboardpanel_leftside
            // 
            Dashboardpanel_leftside.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            Dashboardpanel_leftside.BackColor = Color.Maroon;
            Dashboardpanel_leftside.Controls.Add(ds_icon);
            Dashboardpanel_leftside.Controls.Add(menu_icon);
            Dashboardpanel_leftside.Controls.Add(favorites_icon);
            Dashboardpanel_leftside.Controls.Add(DinnerSuggestionlbl);
            Dashboardpanel_leftside.Controls.Add(label2);
            Dashboardpanel_leftside.Controls.Add(Favoritelbl);
            Dashboardpanel_leftside.Controls.Add(greet);
            Dashboardpanel_leftside.Location = new Point(4, 57);
            Dashboardpanel_leftside.Name = "Dashboardpanel_leftside";
            Dashboardpanel_leftside.Size = new Size(341, 851);
            Dashboardpanel_leftside.TabIndex = 1;
            Dashboardpanel_leftside.Paint += panel1_Paint;
            // 
            // ds_icon
            // 
            ds_icon.Image = Properties.Resources.DS_icon;
            ds_icon.Location = new Point(35, 407);
            ds_icon.Name = "ds_icon";
            ds_icon.Size = new Size(40, 44);
            ds_icon.SizeMode = PictureBoxSizeMode.Zoom;
            ds_icon.TabIndex = 7;
            ds_icon.TabStop = false;
            // 
            // menu_icon
            // 
            menu_icon.Image = Properties.Resources.menu_icon;
            menu_icon.Location = new Point(35, 304);
            menu_icon.Name = "menu_icon";
            menu_icon.Size = new Size(40, 44);
            menu_icon.SizeMode = PictureBoxSizeMode.Zoom;
            menu_icon.TabIndex = 6;
            menu_icon.TabStop = false;
            // 
            // favorites_icon
            // 
            favorites_icon.Image = (Image)resources.GetObject("favorites_icon.Image");
            favorites_icon.Location = new Point(35, 204);
            favorites_icon.Name = "favorites_icon";
            favorites_icon.Size = new Size(40, 44);
            favorites_icon.SizeMode = PictureBoxSizeMode.Zoom;
            favorites_icon.TabIndex = 5;
            favorites_icon.TabStop = false;
            // 
            // DinnerSuggestionlbl
            // 
            DinnerSuggestionlbl.AutoSize = true;
            DinnerSuggestionlbl.Font = new Font("Segoe UI", 16F);
            DinnerSuggestionlbl.ForeColor = SystemColors.ButtonHighlight;
            DinnerSuggestionlbl.Location = new Point(73, 414);
            DinnerSuggestionlbl.Name = "DinnerSuggestionlbl";
            DinnerSuggestionlbl.Size = new Size(236, 37);
            DinnerSuggestionlbl.TabIndex = 4;
            DinnerSuggestionlbl.Text = "Dinner Suggestion";
            // 
            // label2
            // 
            label2.AccessibleDescription = "MenuCatalog_lbl";
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 16F);
            label2.ForeColor = SystemColors.ButtonHighlight;
            label2.Location = new Point(73, 311);
            label2.Name = "label2";
            label2.Size = new Size(185, 37);
            label2.TabIndex = 3;
            label2.Text = "Menu Catalog";
            // 
            // Favoritelbl
            // 
            Favoritelbl.AutoSize = true;
            Favoritelbl.Font = new Font("Segoe UI", 16F);
            Favoritelbl.ForeColor = SystemColors.ButtonHighlight;
            Favoritelbl.Location = new Point(73, 211);
            Favoritelbl.Name = "Favoritelbl";
            Favoritelbl.Size = new Size(122, 37);
            Favoritelbl.TabIndex = 2;
            Favoritelbl.Text = "Favorites";
            // 
            // greet
            // 
            greet.AutoSize = true;
            greet.Font = new Font("Segoe UI", 15F);
            greet.ForeColor = SystemColors.ButtonHighlight;
            greet.Location = new Point(9, 13);
            greet.Name = "greet";
            greet.Size = new Size(81, 35);
            greet.TabIndex = 1;
            greet.Text = "label2";
            greet.Click += greet_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 14F);
            label5.Location = new Point(316, 2);
            label5.Name = "label5";
            label5.Size = new Size(273, 32);
            label5.TabIndex = 0;
            label5.Text = "CAFETERIA DASHBOARD";
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel2.Controls.Add(label5);
            panel2.Controls.Add(Close_lbl);
            panel2.Controls.Add(Maximized_lbl);
            panel2.Controls.Add(Minimized_lbl);
            panel2.Controls.Add(label1);
            panel2.Location = new Point(4, 5);
            panel2.Name = "panel2";
            panel2.Size = new Size(1827, 38);
            panel2.TabIndex = 4;
            panel2.Paint += panel2_Paint;
            // 
            // Close_lbl
            // 
            Close_lbl.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Close_lbl.AutoSize = true;
            Close_lbl.Font = new Font("Segoe UI", 12F);
            Close_lbl.ForeColor = SystemColors.ActiveCaptionText;
            Close_lbl.Location = new Point(1799, 4);
            Close_lbl.Name = "Close_lbl";
            Close_lbl.Size = new Size(21, 28);
            Close_lbl.TabIndex = 6;
            Close_lbl.Text = "x";
            Close_lbl.Click += label4_Click;
            // 
            // Maximized_lbl
            // 
            Maximized_lbl.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Maximized_lbl.AutoSize = true;
            Maximized_lbl.Font = new Font("Segoe UI", 12F);
            Maximized_lbl.ForeColor = SystemColors.ActiveCaptionText;
            Maximized_lbl.Location = new Point(1769, 4);
            Maximized_lbl.Name = "Maximized_lbl";
            Maximized_lbl.Size = new Size(24, 28);
            Maximized_lbl.TabIndex = 5;
            Maximized_lbl.Text = "□";
            Maximized_lbl.Click += label3_Click;
            // 
            // Minimized_lbl
            // 
            Minimized_lbl.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Minimized_lbl.AutoSize = true;
            Minimized_lbl.Font = new Font("Segoe UI", 9F);
            Minimized_lbl.ForeColor = SystemColors.ActiveCaptionText;
            Minimized_lbl.Location = new Point(1736, 11);
            Minimized_lbl.Name = "Minimized_lbl";
            Minimized_lbl.Size = new Size(27, 20);
            Minimized_lbl.TabIndex = 1;
            Minimized_lbl.Text = "___";
            Minimized_lbl.Click += label2_Click;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            flowLayoutPanel1.BackColor = Color.White;
            flowLayoutPanel1.Controls.Add(pictureBox1);
            flowLayoutPanel1.Controls.Add(SearchbarTxtbox);
            flowLayoutPanel1.Location = new Point(3, 3);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(525, 48);
            flowLayoutPanel1.TabIndex = 5;
            flowLayoutPanel1.Paint += flowLayoutPanel1_Paint_1;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.searchicon;
            pictureBox1.Location = new Point(3, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(42, 35);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 6;
            pictureBox1.TabStop = false;
            // 
            // SearchbarTxtbox
            // 
            SearchbarTxtbox.Anchor = AnchorStyles.Top;
            SearchbarTxtbox.BorderStyle = BorderStyle.None;
            SearchbarTxtbox.Font = new Font("Segoe UI", 12F);
            SearchbarTxtbox.Location = new Point(51, 3);
            SearchbarTxtbox.Multiline = true;
            SearchbarTxtbox.Name = "SearchbarTxtbox";
            SearchbarTxtbox.PlaceholderText = "Search";
            SearchbarTxtbox.Size = new Size(460, 35);
            SearchbarTxtbox.TabIndex = 7;
            // 
            // panel3
            // 
            panel3.BackColor = Color.Maroon;
            panel3.Controls.Add(flowLayoutPanel1);
            panel3.Location = new Point(351, 51);
            panel3.Name = "panel3";
            panel3.Size = new Size(531, 54);
            panel3.TabIndex = 6;
            panel3.Paint += panel3_Paint;
            // 
            // panel4
            // 
            panel4.BackColor = Color.Silver;
            panel4.Controls.Add(panel8);
            panel4.Controls.Add(panel7);
            panel4.Controls.Add(panel5);
            panel4.Controls.Add(panel1);
            panel4.Controls.Add(bestseller_lbl);
            panel4.Location = new Point(357, 119);
            panel4.Name = "panel4";
            panel4.Size = new Size(1114, 272);
            panel4.TabIndex = 7;
            // 
            // panel8
            // 
            panel8.BackColor = Color.Gray;
            panel8.Location = new Point(801, 47);
            panel8.Name = "panel8";
            panel8.Size = new Size(247, 212);
            panel8.TabIndex = 2;
            // 
            // panel7
            // 
            panel7.BackColor = Color.Gray;
            panel7.Location = new Point(538, 47);
            panel7.Name = "panel7";
            panel7.Size = new Size(247, 212);
            panel7.TabIndex = 2;
            // 
            // panel5
            // 
            panel5.BackColor = Color.Gray;
            panel5.Location = new Point(278, 47);
            panel5.Name = "panel5";
            panel5.Size = new Size(247, 212);
            panel5.TabIndex = 2;
            // 
            // panel1
            // 
            panel1.BackColor = Color.DimGray;
            panel1.Location = new Point(17, 47);
            panel1.Name = "panel1";
            panel1.Size = new Size(247, 212);
            panel1.TabIndex = 1;
            // 
            // bestseller_lbl
            // 
            bestseller_lbl.AutoSize = true;
            bestseller_lbl.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            bestseller_lbl.Location = new Point(3, 11);
            bestseller_lbl.Name = "bestseller_lbl";
            bestseller_lbl.Size = new Size(112, 28);
            bestseller_lbl.TabIndex = 0;
            bestseller_lbl.Text = "Best Seller";
            // 
            // Dashboardpanel_rightside
            // 
            Dashboardpanel_rightside.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Dashboardpanel_rightside.BackColor = Color.Maroon;
            Dashboardpanel_rightside.Location = new Point(1477, 119);
            Dashboardpanel_rightside.Name = "Dashboardpanel_rightside";
            Dashboardpanel_rightside.Size = new Size(1827, 608);
            Dashboardpanel_rightside.TabIndex = 8;
            // 
            // panel6
            // 
            panel6.BackColor = Color.RosyBrown;
            panel6.Controls.Add(panel12);
            panel6.Controls.Add(panel11);
            panel6.Controls.Add(panel10);
            panel6.Controls.Add(panel9);
            panel6.Controls.Add(Recentlyadded_lbl);
            panel6.Location = new Point(357, 406);
            panel6.Name = "panel6";
            panel6.Size = new Size(1114, 281);
            panel6.TabIndex = 9;
            // 
            // panel12
            // 
            panel12.BackColor = Color.DimGray;
            panel12.Location = new Point(801, 46);
            panel12.Name = "panel12";
            panel12.Size = new Size(247, 212);
            panel12.TabIndex = 5;
            // 
            // panel11
            // 
            panel11.BackColor = Color.DimGray;
            panel11.Location = new Point(538, 46);
            panel11.Name = "panel11";
            panel11.Size = new Size(247, 212);
            panel11.TabIndex = 4;
            // 
            // panel10
            // 
            panel10.BackColor = Color.DimGray;
            panel10.Location = new Point(278, 46);
            panel10.Name = "panel10";
            panel10.Size = new Size(247, 212);
            panel10.TabIndex = 3;
            // 
            // panel9
            // 
            panel9.BackColor = Color.DimGray;
            panel9.Location = new Point(17, 46);
            panel9.Name = "panel9";
            panel9.Size = new Size(247, 212);
            panel9.TabIndex = 2;
            // 
            // Recentlyadded_lbl
            // 
            Recentlyadded_lbl.AutoSize = true;
            Recentlyadded_lbl.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            Recentlyadded_lbl.Location = new Point(3, 4);
            Recentlyadded_lbl.Name = "Recentlyadded_lbl";
            Recentlyadded_lbl.Size = new Size(161, 28);
            Recentlyadded_lbl.TabIndex = 0;
            Recentlyadded_lbl.Text = "Recently Added";
            // 
            // dashboard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Snow;
            ClientSize = new Size(1827, 851);
            Controls.Add(panel6);
            Controls.Add(Dashboardpanel_rightside);
            Controls.Add(panel4);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(Dashboardpanel_leftside);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "dashboard";
            Text = "Cafeteria";
            WindowState = FormWindowState.Maximized;
            Load += Form1_Load;
            Dashboardpanel_leftside.ResumeLayout(false);
            Dashboardpanel_leftside.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)ds_icon).EndInit();
            ((System.ComponentModel.ISupportInitialize)menu_icon).EndInit();
            ((System.ComponentModel.ISupportInitialize)favorites_icon).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            flowLayoutPanel1.ResumeLayout(false);
            flowLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel3.ResumeLayout(false);
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Panel Dashboardpanel_leftside;
        private Panel panel2;
        private Label Minimized_lbl;
        private Label Close_lbl;
        private Label Maximized_lbl;
        private Label label5;
        private Label label6;
        private Label greet;
        private FlowLayoutPanel flowLayoutPanel1;
        private PictureBox pictureBox1;
        private TextBox SearchbarTxtbox;
        private Panel panel3;
        private Panel panel4;
        private Label bestseller_lbl;
        private Panel Dashboardpanel_rightside;
        private Panel panel6;
        private Label Favoritelbl;
        private Label DinnerSuggestionlbl;
        private Label label2;
        private PictureBox favorites_icon;
        private PictureBox menu_icon;
        private PictureBox ds_icon;
        private Panel panel1;
        private Panel panel8;
        private Panel panel7;
        private Panel panel5;
        private Label Recentlyadded_lbl;
        private Panel panel12;
        private Panel panel11;
        private Panel panel10;
        private Panel panel9;
    }
}
