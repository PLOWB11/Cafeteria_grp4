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
            Go_to_Cart = new Button();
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
            Backbtn.Size = new Size(94, 53);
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
            minimizedlbl_mcatalog.Location = new Point(1557, 7);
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
            Dashboardpanel_leftside.Location = new Point(1, 109);
            Dashboardpanel_leftside.Name = "Dashboardpanel_leftside";
            Dashboardpanel_leftside.Size = new Size(341, 1036);
            Dashboardpanel_leftside.TabIndex = 6;
            Dashboardpanel_leftside.Paint += Dashboardpanel_leftside_Paint;
            // 
            // Go_to_Cart
            // 
            Go_to_Cart.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Go_to_Cart.Location = new Point(31, 915);
            Go_to_Cart.Margin = new Padding(3, 4, 3, 4);
            Go_to_Cart.Name = "Go_to_Cart";
            Go_to_Cart.Size = new Size(126, 60);
            Go_to_Cart.TabIndex = 7;
            Go_to_Cart.Text = "Go to cart";
            Go_to_Cart.UseVisualStyleBackColor = true;
            // 
            // addtocart
            // 
            addtocart.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            addtocart.Location = new Point(31, 800);
            addtocart.Margin = new Padding(3, 4, 3, 4);
            addtocart.Name = "addtocart";
            addtocart.Size = new Size(225, 68);
            addtocart.TabIndex = 6;
            addtocart.Text = "Add to cart";
            addtocart.UseVisualStyleBackColor = true;
            // 
            // Nutritional_Information
            // 
            Nutritional_Information.Font = new Font("Segoe UI Light", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Nutritional_Information.ForeColor = Color.White;
            Nutritional_Information.Location = new Point(9, 661);
            Nutritional_Information.Name = "Nutritional_Information";
            Nutritional_Information.Size = new Size(307, 96);
            Nutritional_Information.TabIndex = 5;
            Nutritional_Information.Text = "Nutritional Information:";
            // 
            // Ingredients
            // 
            Ingredients.Font = new Font("Segoe UI Light", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Ingredients.ForeColor = Color.White;
            Ingredients.Location = new Point(9, 560);
            Ingredients.Name = "Ingredients";
            Ingredients.Size = new Size(307, 96);
            Ingredients.TabIndex = 4;
            Ingredients.Text = "Ingredients:";
            // 
            // Fooddescription
            // 
            Fooddescription.Font = new Font("Segoe UI Light", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Fooddescription.ForeColor = Color.White;
            Fooddescription.Location = new Point(9, 459);
            Fooddescription.Name = "Fooddescription";
            Fooddescription.Size = new Size(307, 96);
            Fooddescription.TabIndex = 2;
            Fooddescription.Text = "Food Description:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(34, 100);
            label1.Name = "label1";
            label1.Size = new Size(50, 20);
            label1.TabIndex = 1;
            label1.Text = "label1";
            // 
            // picturebox_pic
            // 
            picturebox_pic.Location = new Point(34, 124);
            picturebox_pic.Name = "picturebox_pic";
            picturebox_pic.Size = new Size(271, 292);
            picturebox_pic.TabIndex = 0;
            picturebox_pic.TabStop = false;
            // 
            // Price
            // 
            Price.AutoSize = true;
            Price.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Price.ForeColor = Color.White;
            Price.Location = new Point(34, 425);
            Price.Name = "Price";
            Price.Size = new Size(73, 31);
            Price.TabIndex = 3;
            Price.Text = "Price:";
            Price.Click += label2_Click;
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
            flowLayoutPanel1.Location = new Point(402, 71);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(565, 48);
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
            flowMenuCatalog.Size = new Size(1280, 846);
            flowMenuCatalog.TabIndex = 8;
            // 
            // Menu_CatalogForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.AntiqueWhite;
            ClientSize = new Size(1683, 1102);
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
