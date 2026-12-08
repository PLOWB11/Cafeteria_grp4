namespace Cafeteria_Dashboard
{
    partial class Menu_CatalogForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Menu_CatalogForm));
            panel2 = new Panel();
            Backbtn = new Button();
            closelbl_mcatalog = new Label();
            maximizedlbl_mcatalog = new Label();
            minimizedlbl_mcatalog = new Label();
            label5 = new Label();
          //  Close_lbl = new Label();
          //  Maximized_lbl = new Label();
            //Minimized_lbl = new Label();
            Dashboardpanel_leftside = new Panel();
            ds_icon = new PictureBox();
            menu_icon = new PictureBox();
            favorites_icon = new PictureBox();
            DinnerSuggestionlbl = new Label();
            label2 = new Label();
            Favoritelbl = new Label();
            greet = new Label();
            panel3 = new Panel();
            flowLayoutPanel1 = new FlowLayoutPanel();
            pictureBox1 = new PictureBox();
            SearchbarTxtbox = new TextBox();
            pnlCategories = new Panel();
            btnBeverages = new Button();
            btnDesserts = new Button();
            btnSnacksAppetizers = new Button();
            btnDinner = new Button();
            btnLunch = new Button();
            btnBreakfast = new Button();
            btnAll = new Button();
            flowMenuCatalog = new FlowLayoutPanel();
            panel2.SuspendLayout();
            Dashboardpanel_leftside.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)ds_icon).BeginInit();
            ((System.ComponentModel.ISupportInitialize)menu_icon).BeginInit();
            ((System.ComponentModel.ISupportInitialize)favorites_icon).BeginInit();
            flowLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            pnlCategories.SuspendLayout();
            SuspendLayout();
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel2.BackColor = Color.Maroon;
            panel2.Controls.Add(Backbtn);
            panel2.Controls.Add(closelbl_mcatalog);
            panel2.Controls.Add(maximizedlbl_mcatalog);
            panel2.Controls.Add(minimizedlbl_mcatalog);
            panel2.Controls.Add(label5);
           // panel2.Controls.Add(Close_lbl);
          //  panel2.Controls.Add(Maximized_lbl);
          //  panel2.Controls.Add(Minimized_lbl);
            panel2.Location = new Point(10, 5);
            panel2.Name = "panel2";
            panel2.Size = new Size(1661, 60);
            panel2.TabIndex = 5;
            // 
            // Backbtn
            // 
            Backbtn.BackColor = Color.White;
            Backbtn.FlatAppearance.BorderSize = 0;
            Backbtn.FlatStyle = FlatStyle.Flat;
            Backbtn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            Backbtn.ForeColor = Color.Maroon;
            Backbtn.Location = new Point(14, 3);
            Backbtn.Name = "Backbtn";
            Backbtn.Size = new Size(94, 54);
            Backbtn.TabIndex = 10;
            Backbtn.Text = "BACK";
            Backbtn.UseVisualStyleBackColor = false;
            Backbtn.Click += Backbtn_Click;
            // 
            // closelbl_mcatalog
            // 
            closelbl_mcatalog.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            closelbl_mcatalog.AutoSize = true;
            closelbl_mcatalog.Cursor = Cursors.Hand;
            closelbl_mcatalog.Font = new Font("Segoe UI", 12F);
            closelbl_mcatalog.ForeColor = Color.White;
            closelbl_mcatalog.Location = new Point(1631, 5);
            closelbl_mcatalog.Name = "closelbl_mcatalog";
            closelbl_mcatalog.Size = new Size(24, 28);
            closelbl_mcatalog.TabIndex = 9;
            closelbl_mcatalog.Text = "X";
            closelbl_mcatalog.Click += closelbl_mcatalog_Click;
            // 
            // maximizedlbl_mcatalog
            // 
            maximizedlbl_mcatalog.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            maximizedlbl_mcatalog.AutoSize = true;
            maximizedlbl_mcatalog.Cursor = Cursors.Hand;
            maximizedlbl_mcatalog.Font = new Font("Segoe UI", 12F);
            maximizedlbl_mcatalog.ForeColor = Color.White;
            maximizedlbl_mcatalog.Location = new Point(1602, 5);
            maximizedlbl_mcatalog.Name = "maximizedlbl_mcatalog";
            maximizedlbl_mcatalog.Size = new Size(24, 28);
            maximizedlbl_mcatalog.TabIndex = 8;
            maximizedlbl_mcatalog.Text = "□";
            maximizedlbl_mcatalog.Click += maximizedlbl_mcatalog_Click;
            // 
            // minimizedlbl_mcatalog
            // 
            minimizedlbl_mcatalog.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            minimizedlbl_mcatalog.AutoSize = true;
            minimizedlbl_mcatalog.Cursor = Cursors.Hand;
            minimizedlbl_mcatalog.Font = new Font("Segoe UI", 12F);
            minimizedlbl_mcatalog.ForeColor = Color.White;
            minimizedlbl_mcatalog.Location = new Point(1556, 7);
            minimizedlbl_mcatalog.Name = "minimizedlbl_mcatalog";
            minimizedlbl_mcatalog.Size = new Size(36, 28);
            minimizedlbl_mcatalog.TabIndex = 7;
            minimizedlbl_mcatalog.Text = "___";
            minimizedlbl_mcatalog.Click += minimizedlbl_mcatalog_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Segoe UI", 14F);
            label5.ForeColor = Color.White;
            label5.Location = new Point(664, 11);
            label5.Name = "label5";
            label5.Size = new Size(222, 32);
            label5.TabIndex = 0;
            label5.Text = "CAFETERIA MENU'S";
            // 
            // Close_lbl
            // 
           /* Close_lbl.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Close_lbl.AutoSize = true;
            Close_lbl.Font = new Font("Segoe UI", 12F);
            Close_lbl.ForeColor = SystemColors.ActiveCaptionText;
            Close_lbl.Location = new Point(3332, 4);
            Close_lbl.Name = "Close_lbl";
            Close_lbl.Size = new Size(21, 28);
            Close_lbl.TabIndex = 6;
            Close_lbl.Text = "x";*/
            // 
            // Maximized_lbl
            // 
        /*    Maximized_lbl.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Maximized_lbl.AutoSize = true;
            Maximized_lbl.Font = new Font("Segoe UI", 12F);
            Maximized_lbl.ForeColor = SystemColors.ActiveCaptionText;
            Maximized_lbl.Location = new Point(3302, 4);
            Maximized_lbl.Name = "Maximized_lbl";
            Maximized_lbl.Size = new Size(24, 28);
            Maximized_lbl.TabIndex = 5;
            Maximized_lbl.Text = "□";*/
            // 
            // Minimized_lbl
            // 
           /* Minimized_lbl.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Minimized_lbl.AutoSize = true;
            Minimized_lbl.Font = new Font("Segoe UI", 9F);
            Minimized_lbl.ForeColor = SystemColors.ActiveCaptionText;
            Minimized_lbl.Location = new Point(3269, 11);
            Minimized_lbl.Name = "Minimized_lbl";
            Minimized_lbl.Size = new Size(27, 20);
            Minimized_lbl.TabIndex = 1;
            Minimized_lbl.Text = "___";*/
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
            Dashboardpanel_leftside.Location = new Point(1, 109);
            Dashboardpanel_leftside.Name = "Dashboardpanel_leftside";
            Dashboardpanel_leftside.Size = new Size(341, 804);
            Dashboardpanel_leftside.TabIndex = 6;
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
            DinnerSuggestionlbl.Location = new Point(73, 413);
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
            // 
            // panel3
            // 
            panel3.BackColor = Color.Maroon;
            panel3.Location = new Point(3, 44);
            panel3.Name = "panel3";
            panel3.Size = new Size(845, 53);
            panel3.TabIndex = 7;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            flowLayoutPanel1.BackColor = Color.White;
            flowLayoutPanel1.Controls.Add(pictureBox1);
            flowLayoutPanel1.Controls.Add(SearchbarTxtbox);
            flowLayoutPanel1.Controls.Add(panel3);
            flowLayoutPanel1.Location = new Point(390, 71);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(827, 48);
            flowLayoutPanel1.TabIndex = 5;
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
            // pnlCategories
            // 
            pnlCategories.Controls.Add(btnBeverages);
            pnlCategories.Controls.Add(btnDesserts);
            pnlCategories.Controls.Add(btnSnacksAppetizers);
            pnlCategories.Controls.Add(btnDinner);
            pnlCategories.Controls.Add(btnLunch);
            pnlCategories.Controls.Add(btnBreakfast);
            pnlCategories.Controls.Add(btnAll);
            pnlCategories.Location = new Point(377, 147);
            pnlCategories.Margin = new Padding(3, 4, 3, 4);
            pnlCategories.Name = "pnlCategories";
            pnlCategories.Size = new Size(840, 73);
            pnlCategories.TabIndex = 7;
            // 
            // btnBeverages
            // 
            btnBeverages.Location = new Point(626, 9);
            btnBeverages.Margin = new Padding(3, 4, 3, 4);
            btnBeverages.Name = "btnBeverages";
            btnBeverages.Size = new Size(103, 53);
            btnBeverages.TabIndex = 6;
            btnBeverages.Text = "BEVERAGES";
            btnBeverages.UseVisualStyleBackColor = true;
            // 
            // btnDesserts
            // 
            btnDesserts.Location = new Point(529, 9);
            btnDesserts.Margin = new Padding(3, 4, 3, 4);
            btnDesserts.Name = "btnDesserts";
            btnDesserts.Size = new Size(91, 53);
            btnDesserts.TabIndex = 5;
            btnDesserts.Text = "DESSERTS";
            btnDesserts.UseVisualStyleBackColor = true;
            // 
            // btnSnacksAppetizers
            // 
            btnSnacksAppetizers.Location = new Point(358, 9);
            btnSnacksAppetizers.Margin = new Padding(3, 4, 3, 4);
            btnSnacksAppetizers.Name = "btnSnacksAppetizers";
            btnSnacksAppetizers.Size = new Size(166, 53);
            btnSnacksAppetizers.TabIndex = 4;
            btnSnacksAppetizers.Text = "SNACKS & APPETIZERS";
            btnSnacksAppetizers.UseVisualStyleBackColor = true;
            // 
            // btnDinner
            // 
            btnDinner.Location = new Point(272, 9);
            btnDinner.Margin = new Padding(3, 4, 3, 4);
            btnDinner.Name = "btnDinner";
            btnDinner.Size = new Size(80, 53);
            btnDinner.TabIndex = 3;
            btnDinner.Text = "DINNER";
            btnDinner.UseVisualStyleBackColor = true;
            // 
            // btnLunch
            // 
            btnLunch.Location = new Point(186, 9);
            btnLunch.Margin = new Padding(3, 4, 3, 4);
            btnLunch.Name = "btnLunch";
            btnLunch.Size = new Size(80, 53);
            btnLunch.TabIndex = 2;
            btnLunch.Text = "LUNCH";
            btnLunch.UseVisualStyleBackColor = true;
            // 
            // btnBreakfast
            // 
            btnBreakfast.Location = new Point(78, 9);
            btnBreakfast.Margin = new Padding(3, 4, 3, 4);
            btnBreakfast.Name = "btnBreakfast";
            btnBreakfast.Size = new Size(103, 53);
            btnBreakfast.TabIndex = 1;
            btnBreakfast.Text = "BREAKFAST";
            btnBreakfast.UseVisualStyleBackColor = true;
            // 
            // btnAll
            // 
            btnAll.Location = new Point(3, 9);
            btnAll.Margin = new Padding(3, 4, 3, 4);
            btnAll.Name = "btnAll";
            btnAll.Size = new Size(69, 53);
            btnAll.TabIndex = 0;
            btnAll.Text = "ALL";
            btnAll.UseVisualStyleBackColor = true;
            // 
            // flowMenuCatalog
            // 
            flowMenuCatalog.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            flowMenuCatalog.AutoScroll = true;
            flowMenuCatalog.BackColor = Color.AntiqueWhite;
            flowMenuCatalog.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            flowMenuCatalog.Location = new Point(377, 233);
            flowMenuCatalog.Margin = new Padding(3, 4, 3, 4);
            flowMenuCatalog.Name = "flowMenuCatalog";
            flowMenuCatalog.Padding = new Padding(11, 13, 11, 13);
            flowMenuCatalog.Size = new Size(1280, 653);
            flowMenuCatalog.TabIndex = 8;
            // 
            // Menu_CatalogForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.AntiqueWhite;
            ClientSize = new Size(1683, 909);
            Controls.Add(flowMenuCatalog);
            Controls.Add(pnlCategories);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(Dashboardpanel_leftside);
            Controls.Add(panel2);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(3, 4, 3, 4);
            Name = "Menu_CatalogForm";
            Text = "Menu Catalog";
            Load += Menu_CatalogForm_Load;
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            Dashboardpanel_leftside.ResumeLayout(false);
            Dashboardpanel_leftside.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)ds_icon).EndInit();
            ((System.ComponentModel.ISupportInitialize)menu_icon).EndInit();
            ((System.ComponentModel.ISupportInitialize)favorites_icon).EndInit();
            flowLayoutPanel1.ResumeLayout(false);
            flowLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            pnlCategories.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel2;
        private Label label5;
       // private Label Close_lbl;
        private Label Maximized_lbl;
       // private Label Minimized_lbl;
        private Panel Dashboardpanel_leftside;
        private PictureBox ds_icon;
        private PictureBox menu_icon;
        private PictureBox favorites_icon;
        private Label DinnerSuggestionlbl;
        private Label label2;
        private Label Favoritelbl;
        private Label greet;
        private Panel panel3;
        private FlowLayoutPanel flowLayoutPanel1;
        private PictureBox pictureBox1;
        private TextBox SearchbarTxtbox;
        private Panel pnlCategories;
        private Button btnBeverages;
        private Button btnDesserts;
        private Button btnSnacksAppetizers;
        private Button btnDinner;
        private Button btnLunch;
        private Button btnBreakfast;
        private Button btnAll;
        private FlowLayoutPanel flowMenuCatalog;
        private Label closelbl_mcatalog;
        private Label maximizedlbl_mcatalog;
        private Label minimizedlbl_mcatalog;
        private Button Backbtn;
    }
}
