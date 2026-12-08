using System.Runtime.InteropServices;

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
        //panel
        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        public static extern IntPtr SendMessage(
            IntPtr hWnd,
            int Msg,
            int wParam,
            int lParam
        );
        //panel
        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int HT_CAPTION = 0x2;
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
            DinerSuggestionlbl = new Label();
            MenuCatalog_lbl = new Label();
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
            Dashboardpanel_rightside = new Panel();
            Featured_Menu_Fpanel = new FlowLayoutPanel();
            BestSellerlbl = new Label();
            Recently_added_lbl = new Label();
            Recently_Added_fpanel = new FlowLayoutPanel();
            Dashboardpanel_leftside.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)ds_icon).BeginInit();
            ((System.ComponentModel.ISupportInitialize)menu_icon).BeginInit();
            ((System.ComponentModel.ISupportInitialize)favorites_icon).BeginInit();
            panel2.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.White;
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
            Dashboardpanel_leftside.Controls.Add(DinerSuggestionlbl);
            Dashboardpanel_leftside.Controls.Add(MenuCatalog_lbl);
            Dashboardpanel_leftside.Controls.Add(Favoritelbl);
            Dashboardpanel_leftside.Controls.Add(greet);
            Dashboardpanel_leftside.Location = new Point(7, 51);
            Dashboardpanel_leftside.Name = "Dashboardpanel_leftside";
            Dashboardpanel_leftside.Size = new Size(298, 784);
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
            ds_icon.Click += ds_icon_Click;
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
            menu_icon.Click += menu_icon_Click;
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
            favorites_icon.Click += favorites_icon_Click;
            // 
            // DinerSuggestionlbl
            // 
            DinerSuggestionlbl.AutoSize = true;
            DinerSuggestionlbl.Font = new Font("Segoe UI", 16F);
            DinerSuggestionlbl.ForeColor = SystemColors.ButtonHighlight;
            DinerSuggestionlbl.Location = new Point(73, 413);
            DinerSuggestionlbl.Name = "DinerSuggestionlbl";
            DinerSuggestionlbl.Size = new Size(221, 37);
            DinerSuggestionlbl.TabIndex = 4;
            DinerSuggestionlbl.Text = "Diner Suggestion";
            DinerSuggestionlbl.Click += DinnerSuggestionlbl_Click;
            // 
            // MenuCatalog_lbl
            // 
            MenuCatalog_lbl.AccessibleDescription = "";
            MenuCatalog_lbl.AutoSize = true;
            MenuCatalog_lbl.Font = new Font("Segoe UI", 16F);
            MenuCatalog_lbl.ForeColor = SystemColors.ButtonHighlight;
            MenuCatalog_lbl.Location = new Point(73, 311);
            MenuCatalog_lbl.Name = "MenuCatalog_lbl";
            MenuCatalog_lbl.Size = new Size(185, 37);
            MenuCatalog_lbl.TabIndex = 3;
            MenuCatalog_lbl.Text = "Menu Catalog";
            MenuCatalog_lbl.Click += label2_Click_1;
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
            Favoritelbl.Click += Favoritelbl_Click;
            // 
            // greet
            // 
            greet.AutoSize = true;
            greet.Font = new Font("Segoe UI", 15F);
            greet.ForeColor = SystemColors.ButtonHighlight;
            greet.Location = new Point(9, 13);
            greet.Name = "greet";
            greet.Size = new Size(68, 35);
            greet.TabIndex = 1;
            greet.Text = "label";
            greet.Click += greet_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 14F);
            label5.ForeColor = Color.White;
            label5.Location = new Point(315, 3);
            label5.Name = "label5";
            label5.Size = new Size(273, 32);
            label5.TabIndex = 0;
            label5.Text = "CAFETERIA DASHBOARD";
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel2.BackColor = Color.Maroon;
            panel2.Controls.Add(label5);
            panel2.Controls.Add(Close_lbl);
            panel2.Controls.Add(Maximized_lbl);
            panel2.Controls.Add(Minimized_lbl);
            panel2.Controls.Add(label1);
            panel2.Location = new Point(5, 5);
            panel2.Name = "panel2";
            panel2.Size = new Size(1499, 37);
            panel2.TabIndex = 4;
            panel2.Paint += panel2_Paint;
            panel2.MouseDown += panel2_MouseDown;
            // 
            // Close_lbl
            // 
            Close_lbl.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Close_lbl.AutoSize = true;
            Close_lbl.Cursor = Cursors.Hand;
            Close_lbl.Font = new Font("Segoe UI", 12F);
            Close_lbl.ForeColor = Color.White;
            Close_lbl.Location = new Point(1470, 4);
            Close_lbl.Name = "Close_lbl";
            Close_lbl.Size = new Size(24, 28);
            Close_lbl.TabIndex = 6;
            Close_lbl.Text = "X";
            Close_lbl.Click += label4_Click;
            // 
            // Maximized_lbl
            // 
            Maximized_lbl.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Maximized_lbl.AutoSize = true;
            Maximized_lbl.Cursor = Cursors.Hand;
            Maximized_lbl.Font = new Font("Segoe UI", 12F);
            Maximized_lbl.ForeColor = Color.White;
            Maximized_lbl.Location = new Point(1441, 4);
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
            Minimized_lbl.Cursor = Cursors.Hand;
            Minimized_lbl.Font = new Font("Segoe UI", 12F);
            Minimized_lbl.ForeColor = Color.White;
            Minimized_lbl.Location = new Point(1408, 11);
            Minimized_lbl.Name = "Minimized_lbl";
            Minimized_lbl.Size = new Size(36, 28);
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
            SearchbarTxtbox.Size = new Size(459, 35);
            SearchbarTxtbox.TabIndex = 7;
            // 
            // panel3
            // 
            panel3.BackColor = Color.Maroon;
            panel3.Controls.Add(flowLayoutPanel1);
            panel3.Location = new Point(351, 51);
            panel3.Name = "panel3";
            panel3.Size = new Size(531, 53);
            panel3.TabIndex = 6;
            panel3.Paint += panel3_Paint;
            // 
            // Dashboardpanel_rightside
            // 
            Dashboardpanel_rightside.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Dashboardpanel_rightside.BackColor = Color.Maroon;
            Dashboardpanel_rightside.Location = new Point(1204, 51);
            Dashboardpanel_rightside.Name = "Dashboardpanel_rightside";
            Dashboardpanel_rightside.Size = new Size(290, 753);
            Dashboardpanel_rightside.TabIndex = 8;
            // 
            // Featured_Menu_Fpanel
            // 
            Featured_Menu_Fpanel.BackColor = Color.Maroon;
            Featured_Menu_Fpanel.Location = new Point(320, 158);
            Featured_Menu_Fpanel.Name = "Featured_Menu_Fpanel";
            Featured_Menu_Fpanel.Size = new Size(795, 301);
            Featured_Menu_Fpanel.TabIndex = 9;
            Featured_Menu_Fpanel.Paint += Featured_Menu_Fpanel_Paint;
            Featured_Menu_Fpanel.MouseHover += Featured_Menu_Fpanel_MouseHover;
            // 
            // BestSellerlbl
            // 
            BestSellerlbl.AutoSize = true;
            BestSellerlbl.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            BestSellerlbl.Location = new Point(320, 127);
            BestSellerlbl.Name = "BestSellerlbl";
            BestSellerlbl.Size = new Size(112, 28);
            BestSellerlbl.TabIndex = 10;
            BestSellerlbl.Text = "Best Seller";
            BestSellerlbl.Click += BestSellerlbl_Click;
            // 
            // Recently_added_lbl
            // 
            Recently_added_lbl.AutoSize = true;
            Recently_added_lbl.BackColor = Color.Transparent;
            Recently_added_lbl.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            Recently_added_lbl.Location = new Point(320, 489);
            Recently_added_lbl.Name = "Recently_added_lbl";
            Recently_added_lbl.Size = new Size(161, 28);
            Recently_added_lbl.TabIndex = 11;
            Recently_added_lbl.Text = "Recently Added";
            // 
            // Recently_Added_fpanel
            // 
            Recently_Added_fpanel.BackColor = Color.Maroon;
            Recently_Added_fpanel.Location = new Point(320, 519);
            Recently_Added_fpanel.Margin = new Padding(3, 2, 3, 2);
            Recently_Added_fpanel.Name = "Recently_Added_fpanel";
            Recently_Added_fpanel.Size = new Size(795, 271);
            Recently_Added_fpanel.TabIndex = 12;
            Recently_Added_fpanel.Paint += Recently_Added_fpanel_Paint;
            // 
            // dashboard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Snow;
            ClientSize = new Size(1506, 848);
            Controls.Add(Recently_Added_fpanel);
            Controls.Add(Recently_added_lbl);
            Controls.Add(BestSellerlbl);
            Controls.Add(Featured_Menu_Fpanel);
            Controls.Add(Dashboardpanel_rightside);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(Dashboardpanel_leftside);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "dashboard";
            Text = "Cafeteria";
            WindowState = FormWindowState.Maximized;
            Load += dashboard_Load;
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
            ResumeLayout(false);
            PerformLayout();

            //createcard

        }
        private void CreateFoodCard(string foodName, string priceText,
    string foodDescription, Image foodImage)
        {
            // Main Card
            Panel card = new Panel();

            card.Size = new Size(220, 250);
            card.Margin = new Padding(10);
            card.BackColor = Color.White;
            card.BorderStyle = BorderStyle.FixedSingle;

            // Food Image
            PictureBox picture = new PictureBox();

            picture.Size = new Size(200, 150);
            picture.Location = new Point(10, 10);
            picture.SizeMode = PictureBoxSizeMode.Zoom;
            picture.Image = foodImage;

            // Food Name
            Label name = new Label();

            name.Text = foodName;
            name.Location = new Point(10, 165);
            name.Size = new Size(190, 25);
            name.Font = new Font("Arial", 11, FontStyle.Bold);

            // Food Price
            Label price = new Label();

            price.Text = priceText;
            price.Location = new Point(10, 195);
            price.AutoSize = true;
            price.ForeColor = Color.FromArgb(0, 98, 65);
            price.Font = new Font("Arial", 11, FontStyle.Bold);

            // Favorite Button
            Button heart = new Button();

            heart.Text = "♥";
            heart.Location = new Point(175, 195);
            heart.Size = new Size(30, 30);
            heart.FlatStyle = FlatStyle.Flat;
            heart.FlatAppearance.BorderSize = 0;
            heart.ForeColor = Color.Red;
            heart.BackColor = Color.White;

            // Description Tooltip
            ToolTip foodTip = new ToolTip();
            foodTip.SetToolTip(picture, foodDescription);

            // Add controls to card
            card.Controls.Add(picture);
            card.Controls.Add(name);
            card.Controls.Add(price);
            card.Controls.Add(heart);

            // Add card to Featured Menu
            Featured_Menu_Fpanel.Controls.Add(card);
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
        private Panel Dashboardpanel_rightside;
        private Label Favoritelbl;
        private Label DinerSuggestionlbl;
        private Label MenuCatalog_lbl;
        private PictureBox favorites_icon;
        private PictureBox menu_icon;
        private PictureBox ds_icon;
        private FlowLayoutPanel Featured_Menu_Fpanel;
        private Label BestSellerlbl;
        private Label Recently_added_lbl;
        private FlowLayoutPanel Recently_Added_fpanel;
    }
}
