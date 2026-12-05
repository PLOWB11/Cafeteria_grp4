namespace Cafeteria_Dashboard
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            label1 = new Label();
            panel1 = new Panel();
            greet = new Label();
            label5 = new Label();
            panel2 = new Panel();
            Close_lbl = new Label();
            Maximized_lbl = new Label();
            Minimized_lbl = new Label();
            panel3 = new Panel();
            FavoriteDB_lbl = new Label();
            panel4 = new Panel();
            panel5 = new Panel();
            panel6 = new Panel();
            flowLayoutPanel1 = new FlowLayoutPanel();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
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
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel1.BackColor = Color.PapayaWhip;
            panel1.Controls.Add(greet);
            panel1.Location = new Point(4, 49);
            panel1.Name = "panel1";
            panel1.Size = new Size(1838, 44);
            panel1.TabIndex = 1;
            // 
            // greet
            // 
            greet.AutoSize = true;
            greet.Location = new Point(20, 11);
            greet.Name = "greet";
            greet.Size = new Size(50, 20);
            greet.TabIndex = 1;
            greet.Text = "label2";
            greet.Click += greet_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 14F);
            label5.Location = new Point(255, 6);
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
            panel2.Size = new Size(1838, 38);
            panel2.TabIndex = 4;
            panel2.Paint += panel2_Paint;
            // 
            // Close_lbl
            // 
            Close_lbl.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Close_lbl.AutoSize = true;
            Close_lbl.Font = new Font("Segoe UI", 12F);
            Close_lbl.ForeColor = Color.Cornsilk;
            Close_lbl.Location = new Point(1810, 4);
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
            Maximized_lbl.ForeColor = Color.Cornsilk;
            Maximized_lbl.Location = new Point(1780, 4);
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
            Minimized_lbl.ForeColor = Color.Cornsilk;
            Minimized_lbl.Location = new Point(1747, 11);
            Minimized_lbl.Name = "Minimized_lbl";
            Minimized_lbl.Size = new Size(27, 20);
            Minimized_lbl.TabIndex = 1;
            Minimized_lbl.Text = "___";
            Minimized_lbl.Click += label2_Click;
            // 
            // panel3
            // 
            panel3.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            panel3.BackColor = Color.PapayaWhip;
            panel3.Controls.Add(FavoriteDB_lbl);
            panel3.Location = new Point(4, 99);
            panel3.Name = "panel3";
            panel3.Size = new Size(154, 718);
            panel3.TabIndex = 5;
            // 
            // FavoriteDB_lbl
            // 
            FavoriteDB_lbl.AutoSize = true;
            FavoriteDB_lbl.Image = Properties.Resources.chord;
            FavoriteDB_lbl.Location = new Point(34, 11);
            FavoriteDB_lbl.Name = "FavoriteDB_lbl";
            FavoriteDB_lbl.Size = new Size(67, 20);
            FavoriteDB_lbl.TabIndex = 0;
            FavoriteDB_lbl.Text = "Favorites";
            // 
            // panel4
            // 
            panel4.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            panel4.BackColor = Color.PapayaWhip;
            panel4.Location = new Point(1692, 99);
            panel4.Name = "panel4";
            panel4.Size = new Size(150, 718);
            panel4.TabIndex = 6;
            // 
            // panel5
            // 
            panel5.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel5.BackColor = Color.PapayaWhip;
            panel5.Location = new Point(171, 374);
            panel5.Name = "panel5";
            panel5.Size = new Size(1510, 245);
            panel5.TabIndex = 7;
            panel5.Paint += panel5_Paint_1;
            // 
            // panel6
            // 
            panel6.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel6.BackColor = Color.PapayaWhip;
            panel6.Location = new Point(171, 99);
            panel6.Name = "panel6";
            panel6.Size = new Size(1510, 255);
            panel6.TabIndex = 8;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            flowLayoutPanel1.BackColor = Color.PapayaWhip;
            flowLayoutPanel1.Location = new Point(171, 636);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(1510, 192);
            flowLayoutPanel1.TabIndex = 9;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkGoldenrod;
            ClientSize = new Size(1847, 856);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(panel6);
            Controls.Add(panel5);
            Controls.Add(panel4);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            Text = "Cafeteria";
            WindowState = FormWindowState.Maximized;
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Panel panel1;
        private Panel panel2;
        private Label Minimized_lbl;
        private Label Close_lbl;
        private Label Maximized_lbl;
        private Panel panel3;
        private Label label5;
        private Panel panel4;
        private Label label6;
        private Label FavoriteDB_lbl;
        private Panel panel5;
        private Panel panel6;
        private Label greet;
        private FlowLayoutPanel flowLayoutPanel1;
    }
}
