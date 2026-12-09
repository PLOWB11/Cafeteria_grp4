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
            panel2 = new Panel();
            Backbtn = new Button();
            closelbl_mcatalog = new Label();
            maximizedlbl_mcatalog = new Label();
            minimizedlbl_mcatalog = new Label();
            label5 = new Label();
            Dashboardpanel_leftside = new Panel();
            addtocart = new Button();
            Nutritional_Information = new Label();
            Ingredients = new Label();
            Fooddescription = new Label();
            label1 = new Label();
            picturebox_pic = new PictureBox();
            Price = new Label();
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
            Go_to_Cart = new Button();
            panel2.SuspendLayout();
            Dashboardpanel_leftside.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picturebox_pic).BeginInit();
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
            panel2.Location = new Point(9, 4);
            panel2.Margin = new Padding(3, 2, 3, 2);
            panel2.Name = "panel2";
            panel2.Size = new Size(1453, 45);
            panel2.TabIndex = 5;
            // 
            // Backbtn
            // 
            Backbtn.BackColor = Color.White;
            Backbtn.FlatAppearance.BorderSize = 0;
            Backbtn.FlatStyle = FlatStyle.Flat;
            Backbtn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            Backbtn.ForeColor = Color.Maroon;
            Backbtn.Location = new Point(12, 2);
            Backbtn.Margin = new Padding(3, 2, 3, 2);
            Backbtn.Name = "Backbtn";
            Backbtn.Size = new Size(82, 40);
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
            closelbl_mcatalog.Location = new Point(1427, 4);
            closelbl_mcatalog.Name = "closelbl_mcatalog";
            closelbl_mcatalog.Size = new Size(19, 21);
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
            maximizedlbl_mcatalog.Location = new Point(1402, 4);
            maximizedlbl_mcatalog.Name = "maximizedlbl_mcatalog";
            maximizedlbl_mcatalog.Size = new Size(20, 21);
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
            minimizedlbl_mcatalog.Location = new Point(1362, 5);
            minimizedlbl_mcatalog.Name = "minimizedlbl_mcatalog";
            minimizedlbl_mcatalog.Size = new Size(31, 21);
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
            label5.Location = new Point(581, 8);
            label5.Name = "label5";
            label5.Size = new Size(176, 25);
            label5.TabIndex = 0;
            label5.Text = "CAFETERIA MENU'S";
            // 
            // Dashboardpanel_leftside
            // 
            Dashboardpanel_leftside.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            Dashboardpanel_leftside.BackColor = Color.Maroon;
            Dashboardpanel_leftside.Controls.Add(Go_to_Cart);
            Dashboardpanel_leftside.Controls.Add(addtocart);
            Dashboardpanel_leftside.Controls.Add(Nutritional_Information);
            Dashboardpanel_leftside.Controls.Add(Ingredients);
            Dashboardpanel_leftside.Controls.Add(Fooddescription);
            Dashboardpanel_leftside.Controls.Add(label1);
            Dashboardpanel_leftside.Controls.Add(picturebox_pic);
            Dashboardpanel_leftside.Controls.Add(Price);
            Dashboardpanel_leftside.Location = new Point(1, 82);
            Dashboardpanel_leftside.Margin = new Padding(3, 2, 3, 2);
            Dashboardpanel_leftside.Name = "Dashboardpanel_leftside";
            Dashboardpanel_leftside.Size = new Size(298, 777);
            Dashboardpanel_leftside.TabIndex = 6;
            // 
            // addtocart
            // 
            addtocart.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            addtocart.Location = new Point(27, 600);
            addtocart.Name = "addtocart";
            addtocart.Size = new Size(197, 51);
            addtocart.TabIndex = 6;
            addtocart.Text = "Add to cart";
            addtocart.UseVisualStyleBackColor = true;
            // 
            // Nutritional_Information
            // 
            Nutritional_Information.Font = new Font("Segoe UI Light", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Nutritional_Information.ForeColor = Color.White;
            Nutritional_Information.Location = new Point(8, 496);
            Nutritional_Information.Name = "Nutritional_Information";
            Nutritional_Information.Size = new Size(269, 72);
            Nutritional_Information.TabIndex = 5;
            Nutritional_Information.Text = "Nutritional Information:";
            // 
            // Ingredients
            // 
            Ingredients.Font = new Font("Segoe UI Light", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Ingredients.ForeColor = Color.White;
            Ingredients.Location = new Point(8, 420);
            Ingredients.Name = "Ingredients";
            Ingredients.Size = new Size(269, 72);
            Ingredients.TabIndex = 4;
            Ingredients.Text = "Ingredients:";
            // 
            // Fooddescription
            // 
            Fooddescription.Font = new Font("Segoe UI Light", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Fooddescription.ForeColor = Color.White;
            Fooddescription.Location = new Point(8, 344);
            Fooddescription.Name = "Fooddescription";
            Fooddescription.Size = new Size(269, 72);
            Fooddescription.TabIndex = 2;
            Fooddescription.Text = "Food Description:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(30, 75);
            label1.Name = "label1";
            label1.Size = new Size(38, 15);
            label1.TabIndex = 1;
            label1.Text = "label1";
            // 
            // picturebox_pic
            // 
            picturebox_pic.Location = new Point(30, 93);
            picturebox_pic.Margin = new Padding(3, 2, 3, 2);
            picturebox_pic.Name = "picturebox_pic";
            picturebox_pic.Size = new Size(237, 219);
            picturebox_pic.TabIndex = 0;
            picturebox_pic.TabStop = false;
            // 
            // Price
            // 
            Price.AutoSize = true;
            Price.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Price.ForeColor = Color.White;
            Price.Location = new Point(30, 319);
            Price.Name = "Price";
            Price.Size = new Size(61, 25);
            Price.TabIndex = 3;
            Price.Text = "Price:";
            Price.Click += label2_Click;
            // 
            // panel3
            // 
            panel3.BackColor = Color.Maroon;
            panel3.Location = new Point(3, 32);
            panel3.Margin = new Padding(3, 2, 3, 2);
            panel3.Name = "panel3";
            panel3.Size = new Size(739, 40);
            panel3.TabIndex = 7;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            flowLayoutPanel1.BackColor = Color.White;
            flowLayoutPanel1.Controls.Add(pictureBox1);
            flowLayoutPanel1.Controls.Add(SearchbarTxtbox);
            flowLayoutPanel1.Controls.Add(panel3);
            flowLayoutPanel1.Location = new Point(352, 53);
            flowLayoutPanel1.Margin = new Padding(3, 2, 3, 2);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(494, 36);
            flowLayoutPanel1.TabIndex = 5;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.searchicon;
            pictureBox1.Location = new Point(3, 2);
            pictureBox1.Margin = new Padding(3, 2, 3, 2);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(37, 26);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 6;
            pictureBox1.TabStop = false;
            // 
            // SearchbarTxtbox
            // 
            SearchbarTxtbox.Anchor = AnchorStyles.Top;
            SearchbarTxtbox.BorderStyle = BorderStyle.None;
            SearchbarTxtbox.Font = new Font("Segoe UI", 12F);
            SearchbarTxtbox.Location = new Point(46, 2);
            SearchbarTxtbox.Margin = new Padding(3, 2, 3, 2);
            SearchbarTxtbox.Multiline = true;
            SearchbarTxtbox.Name = "SearchbarTxtbox";
            SearchbarTxtbox.PlaceholderText = "Search";
            SearchbarTxtbox.Size = new Size(402, 26);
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
            pnlCategories.Location = new Point(330, 110);
            pnlCategories.Name = "pnlCategories";
            pnlCategories.Size = new Size(735, 55);
            pnlCategories.TabIndex = 7;
            // 
            // btnBeverages
            // 
            btnBeverages.Location = new Point(548, 7);
            btnBeverages.Name = "btnBeverages";
            btnBeverages.Size = new Size(90, 40);
            btnBeverages.TabIndex = 6;
            btnBeverages.Text = "BEVERAGES";
            btnBeverages.UseVisualStyleBackColor = true;
            // 
            // btnDesserts
            // 
            btnDesserts.Location = new Point(463, 7);
            btnDesserts.Name = "btnDesserts";
            btnDesserts.Size = new Size(80, 40);
            btnDesserts.TabIndex = 5;
            btnDesserts.Text = "DESSERTS";
            btnDesserts.UseVisualStyleBackColor = true;
            // 
            // btnSnacksAppetizers
            // 
            btnSnacksAppetizers.Location = new Point(313, 7);
            btnSnacksAppetizers.Name = "btnSnacksAppetizers";
            btnSnacksAppetizers.Size = new Size(145, 40);
            btnSnacksAppetizers.TabIndex = 4;
            btnSnacksAppetizers.Text = "SNACKS & APPETIZERS";
            btnSnacksAppetizers.UseVisualStyleBackColor = true;
            // 
            // btnDinner
            // 
            btnDinner.Location = new Point(238, 7);
            btnDinner.Name = "btnDinner";
            btnDinner.Size = new Size(70, 40);
            btnDinner.TabIndex = 3;
            btnDinner.Text = "DINNER";
            btnDinner.UseVisualStyleBackColor = true;
            // 
            // btnLunch
            // 
            btnLunch.Location = new Point(163, 7);
            btnLunch.Name = "btnLunch";
            btnLunch.Size = new Size(70, 40);
            btnLunch.TabIndex = 2;
            btnLunch.Text = "LUNCH";
            btnLunch.UseVisualStyleBackColor = true;
            // 
            // btnBreakfast
            // 
            btnBreakfast.Location = new Point(68, 7);
            btnBreakfast.Name = "btnBreakfast";
            btnBreakfast.Size = new Size(90, 40);
            btnBreakfast.TabIndex = 1;
            btnBreakfast.Text = "BREAKFAST";
            btnBreakfast.UseVisualStyleBackColor = true;
            // 
            // btnAll
            // 
            btnAll.Location = new Point(3, 7);
            btnAll.Name = "btnAll";
            btnAll.Size = new Size(60, 40);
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
            flowMenuCatalog.Location = new Point(330, 175);
            flowMenuCatalog.Name = "flowMenuCatalog";
            flowMenuCatalog.Padding = new Padding(10);
            flowMenuCatalog.Size = new Size(1120, 664);
            flowMenuCatalog.TabIndex = 8;
            // 
            // Go_to_Cart
            // 
            Go_to_Cart.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Go_to_Cart.Location = new Point(27, 686);
            Go_to_Cart.Name = "Go_to_Cart";
            Go_to_Cart.Size = new Size(110, 45);
            Go_to_Cart.TabIndex = 7;
            Go_to_Cart.Text = "Go to cart";
            Go_to_Cart.UseVisualStyleBackColor = true;
            // 
            // Menu_CatalogForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.AntiqueWhite;
            ClientSize = new Size(1473, 856);
            Controls.Add(flowMenuCatalog);
            Controls.Add(pnlCategories);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(Dashboardpanel_leftside);
            Controls.Add(panel2);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Menu_CatalogForm";
            Text = "Menu Catalog";
            Load += Menu_CatalogForm_Load;
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            Dashboardpanel_leftside.ResumeLayout(false);
            Dashboardpanel_leftside.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picturebox_pic).EndInit();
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
        private Label Fooddescription;
        private Label label1;
        private PictureBox picturebox_pic;
        private Label Price;
        private Label Ingredients;
        private Label Nutritional_Information;
        private Button addtocart;
        private Button Go_to_Cart;
    }
}
