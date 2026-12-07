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
            headerPanel = new Panel();
            backButton = new Button();
            Menu_logo = new Label();
            Closelbl3 = new Label();
            Maximizedlbl3 = new Label();
            Minimizedlbl3 = new Label();
            menuItemsPanel = new FlowLayoutPanel();
            chickenAdoboButton = new Button();
            beefTapaButton = new Button();
            pancitCantonButton = new Button();
            chickenSandwichButton = new Button();
            gardenSaladButton = new Button();
            icedCoffeeButton = new Button();
            headerPanel.SuspendLayout();
            menuItemsPanel.SuspendLayout();
            SuspendLayout();
            // 
            // headerPanel
            // 
            headerPanel.BackColor = Color.Maroon;
            headerPanel.Controls.Add(backButton);
            headerPanel.Controls.Add(Menu_logo);
            headerPanel.Controls.Add(Minimizedlbl3);
            headerPanel.Controls.Add(Maximizedlbl3);
            headerPanel.Controls.Add(Closelbl3);
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Location = new Point(0, 0);
            headerPanel.Name = "headerPanel";
            headerPanel.Size = new Size(1200, 64);
            headerPanel.TabIndex = 0;
            // 
            // backButton
            // 
            backButton.BackColor = Color.White;
            backButton.FlatStyle = FlatStyle.Flat;
            backButton.ForeColor = Color.Maroon;
            backButton.Location = new Point(20, 16);
            backButton.Name = "backButton";
            backButton.Size = new Size(86, 32);
            backButton.TabIndex = 0;
            backButton.Text = "Back";
            backButton.UseVisualStyleBackColor = false;
            backButton.Click += backButton_Click;
            // 
            // Menu_logo
            // 
            Menu_logo.AutoSize = true;
            Menu_logo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            Menu_logo.ForeColor = Color.White;
            Menu_logo.Location = new Point(126, 16);
            Menu_logo.Name = "Menu_logo";
            Menu_logo.Size = new Size(165, 30);
            Menu_logo.TabIndex = 1;
            Menu_logo.Text = "MENU CATALOG";
            // 
            // Minimizedlbl3
            // 
            Minimizedlbl3.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Minimizedlbl3.AutoSize = true;
            Minimizedlbl3.Cursor = Cursors.Hand;
            Minimizedlbl3.Font = new Font("Segoe UI", 12F);
            Minimizedlbl3.ForeColor = Color.White;
            Minimizedlbl3.Location = new Point(1110, 22);
            Minimizedlbl3.Name = "Minimizedlbl3";
            Minimizedlbl3.Size = new Size(22, 15);
            Minimizedlbl3.TabIndex = 2;
            Minimizedlbl3.Text = "___";
            Minimizedlbl3.Click += Minimizedlbl3_Click;
            // 
            // Maximizedlbl3
            // 
            Maximizedlbl3.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Maximizedlbl3.AutoSize = true;
            Maximizedlbl3.Cursor = Cursors.Hand;
            Maximizedlbl3.Font = new Font("Segoe UI", 12F);
            Maximizedlbl3.ForeColor = Color.White;
            Maximizedlbl3.Location = new Point(1140, 16);
            Maximizedlbl3.Name = "Maximizedlbl3";
            Maximizedlbl3.Size = new Size(20, 28);
            Maximizedlbl3.TabIndex = 3;
            Maximizedlbl3.Text = "□";
            Maximizedlbl3.Click += Maximizedlbl3_Click;
            // 
            // Closelbl3
            // 
            Closelbl3.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Closelbl3.AutoSize = true;
            Closelbl3.Cursor = Cursors.Hand;
            Closelbl3.Font = new Font("Segoe UI", 12F);
            Closelbl3.ForeColor = Color.White;
            Closelbl3.Location = new Point(1170, 16);
            Closelbl3.Name = "Closelbl3";
            Closelbl3.Size = new Size(21, 28);
            Closelbl3.TabIndex = 4;
            Closelbl3.Text = "X";
            Closelbl3.Click += Closelbl3_Click;
            // 
            // menuItemsPanel
            // 
            menuItemsPanel.AutoScroll = true;
            menuItemsPanel.BackColor = Color.FromArgb(248, 246, 240);
            menuItemsPanel.Controls.Add(chickenAdoboButton);
            menuItemsPanel.Controls.Add(beefTapaButton);
            menuItemsPanel.Controls.Add(pancitCantonButton);
            menuItemsPanel.Controls.Add(chickenSandwichButton);
            menuItemsPanel.Controls.Add(gardenSaladButton);
            menuItemsPanel.Controls.Add(icedCoffeeButton);
            menuItemsPanel.Dock = DockStyle.Fill;
            menuItemsPanel.Location = new Point(0, 64);
            menuItemsPanel.Name = "menuItemsPanel";
            menuItemsPanel.Padding = new Padding(24);
            menuItemsPanel.Size = new Size(1200, 636);
            menuItemsPanel.TabIndex = 1;
            menuItemsPanel.WrapContents = true;
            // 
            // menu item buttons
            // 
            chickenAdoboButton.BackColor = Color.White;
            chickenAdoboButton.FlatStyle = FlatStyle.Flat;
            chickenAdoboButton.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            chickenAdoboButton.ForeColor = Color.Maroon;
            chickenAdoboButton.Margin = new Padding(12);
            chickenAdoboButton.Name = "chickenAdoboButton";
            chickenAdoboButton.Size = new Size(260, 170);
            chickenAdoboButton.TabIndex = 0;
            chickenAdoboButton.Tag = "Bacon and Eggs";
            chickenAdoboButton.Text = "Bacon and Eggs\r\nAdd to Favorites  ♥";
            chickenAdoboButton.TextAlign = ContentAlignment.MiddleLeft;
            chickenAdoboButton.UseVisualStyleBackColor = false;
            chickenAdoboButton.Click += menuItemButton_Click;
            beefTapaButton.BackColor = Color.White;
            beefTapaButton.FlatStyle = FlatStyle.Flat;
            beefTapaButton.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            beefTapaButton.ForeColor = Color.Maroon;
            beefTapaButton.Margin = new Padding(12);
            beefTapaButton.Name = "beefTapaButton";
            beefTapaButton.Size = new Size(260, 170);
            beefTapaButton.TabIndex = 1;
            beefTapaButton.Tag = "Bagels";
            beefTapaButton.Text = "Bagels\r\nAdd to Favorites  ♥";
            beefTapaButton.TextAlign = ContentAlignment.MiddleLeft;
            beefTapaButton.UseVisualStyleBackColor = false;
            beefTapaButton.Click += menuItemButton_Click;
            pancitCantonButton.BackColor = Color.White;
            pancitCantonButton.FlatStyle = FlatStyle.Flat;
            pancitCantonButton.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            pancitCantonButton.ForeColor = Color.Maroon;
            pancitCantonButton.Margin = new Padding(12);
            pancitCantonButton.Name = "pancitCantonButton";
            pancitCantonButton.Size = new Size(260, 170);
            pancitCantonButton.TabIndex = 2;
            pancitCantonButton.Tag = "Chicken Sandwich";
            pancitCantonButton.Text = "Chicken Sandwich\r\nAdd to Favorites  ♥";
            pancitCantonButton.TextAlign = ContentAlignment.MiddleLeft;
            pancitCantonButton.UseVisualStyleBackColor = false;
            pancitCantonButton.Click += menuItemButton_Click;
            chickenSandwichButton.BackColor = Color.White;
            chickenSandwichButton.FlatStyle = FlatStyle.Flat;
            chickenSandwichButton.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            chickenSandwichButton.ForeColor = Color.Maroon;
            chickenSandwichButton.Margin = new Padding(12);
            chickenSandwichButton.Name = "chickenSandwichButton";
            chickenSandwichButton.Size = new Size(260, 170);
            chickenSandwichButton.TabIndex = 3;
            chickenSandwichButton.Tag = "Roasted Chicken";
            chickenSandwichButton.Text = "Roasted Chicken\r\nAdd to Favorites  ♥";
            chickenSandwichButton.TextAlign = ContentAlignment.MiddleLeft;
            chickenSandwichButton.UseVisualStyleBackColor = false;
            chickenSandwichButton.Click += menuItemButton_Click;
            gardenSaladButton.BackColor = Color.White;
            gardenSaladButton.FlatStyle = FlatStyle.Flat;
            gardenSaladButton.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            gardenSaladButton.ForeColor = Color.Maroon;
            gardenSaladButton.Margin = new Padding(12);
            gardenSaladButton.Name = "gardenSaladButton";
            gardenSaladButton.Size = new Size(260, 170);
            gardenSaladButton.TabIndex = 4;
            gardenSaladButton.Tag = "Chicken Wings";
            gardenSaladButton.Text = "Chicken Wings\r\nAdd to Favorites  ♥";
            gardenSaladButton.TextAlign = ContentAlignment.MiddleLeft;
            gardenSaladButton.UseVisualStyleBackColor = false;
            gardenSaladButton.Click += menuItemButton_Click;
            icedCoffeeButton.BackColor = Color.White;
            icedCoffeeButton.FlatStyle = FlatStyle.Flat;
            icedCoffeeButton.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            icedCoffeeButton.ForeColor = Color.Maroon;
            icedCoffeeButton.Margin = new Padding(12);
            icedCoffeeButton.Name = "icedCoffeeButton";
            icedCoffeeButton.Size = new Size(260, 170);
            icedCoffeeButton.TabIndex = 5;
            icedCoffeeButton.Tag = "Brownies";
            icedCoffeeButton.Text = "Brownies\r\nAdd to Favorites  ♥";
            icedCoffeeButton.TextAlign = ContentAlignment.MiddleLeft;
            icedCoffeeButton.UseVisualStyleBackColor = false;
            icedCoffeeButton.Click += menuItemButton_Click;
            // 
            // Menu_CatalogForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 246, 240);
            ClientSize = new Size(1200, 700);
            Controls.Add(menuItemsPanel);
            Controls.Add(headerPanel);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Menu_CatalogForm";
            Text = "Menu Catalog";
            Load += Menu_CatalogForm_Load;
            headerPanel.ResumeLayout(false);
            headerPanel.PerformLayout();
            menuItemsPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label Closelbl3;
        private Label Maximizedlbl3;
        private Label Minimizedlbl3;
        private Panel headerPanel;
        private Button backButton;
        private Label Menu_logo;
        private FlowLayoutPanel menuItemsPanel;
        private Button chickenAdoboButton;
        private Button beefTapaButton;
        private Button pancitCantonButton;
        private Button chickenSandwichButton;
        private Button gardenSaladButton;
        private Button icedCoffeeButton;
    }
}