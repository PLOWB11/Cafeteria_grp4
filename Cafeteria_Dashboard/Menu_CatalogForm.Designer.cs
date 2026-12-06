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
            Closelbl3 = new Label();
            Maximizedlbl3 = new Label();
            Minimizedlbl3 = new Label();
            panel1 = new Panel();
            Menu_logo = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // Closelbl3
            // 
            Closelbl3.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Closelbl3.AutoSize = true;
            Closelbl3.Font = new Font("Segoe UI", 12F);
            Closelbl3.ForeColor = Color.White;
            Closelbl3.Location = new Point(1568, 9);
            Closelbl3.Name = "Closelbl3";
            Closelbl3.Size = new Size(19, 21);
            Closelbl3.TabIndex = 6;
            Closelbl3.Text = "X";
            Closelbl3.Click += Closelbl3_Click;
            // 
            // Maximizedlbl3
            // 
            Maximizedlbl3.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Maximizedlbl3.AutoSize = true;
            Maximizedlbl3.Font = new Font("Segoe UI", 12F);
            Maximizedlbl3.ForeColor = Color.White;
            Maximizedlbl3.Location = new Point(1548, 9);
            Maximizedlbl3.Name = "Maximizedlbl3";
            Maximizedlbl3.Size = new Size(20, 21);
            Maximizedlbl3.TabIndex = 5;
            Maximizedlbl3.Text = "□";
            Maximizedlbl3.Click += Maximizedlbl3_Click;
            // 
            // Minimizedlbl3
            // 
            Minimizedlbl3.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Minimizedlbl3.AutoSize = true;
            Minimizedlbl3.ForeColor = Color.White;
            Minimizedlbl3.Location = new Point(1519, 9);
            Minimizedlbl3.Name = "Minimizedlbl3";
            Minimizedlbl3.Size = new Size(22, 15);
            Minimizedlbl3.TabIndex = 4;
            Minimizedlbl3.Text = "___";
            Minimizedlbl3.Click += Minimizedlbl3_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(Menu_logo);
            panel1.Location = new Point(6, 3);
            panel1.Margin = new Padding(3, 2, 3, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(1466, 28);
            panel1.TabIndex = 7;
            // 
            // Menu_logo
            // 
            Menu_logo.AutoSize = true;
            Menu_logo.Font = new Font("Segoe Print", 15F);
            Menu_logo.Location = new Point(0, 0);
            Menu_logo.Name = "Menu_logo";
            Menu_logo.Size = new Size(80, 35);
            Menu_logo.TabIndex = 8;
            Menu_logo.Text = "MENU";
            // 
            // Menu_CatalogForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Goldenrod;
            ClientSize = new Size(1599, 528);
            Controls.Add(panel1);
            Controls.Add(Maximizedlbl3);
            Controls.Add(Closelbl3);
            Controls.Add(Minimizedlbl3);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(3, 2, 3, 2);
            Name = "Menu_CatalogForm";
            Text = "Menu_CatalogForm";
            Load += Menu_CatalogForm_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Closelbl3;
        private Label Maximizedlbl3;
        private Label Minimizedlbl3;
        private Panel panel1;
        private Label Menu_logo;
    }
}