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
            flowLayoutPanel1 = new FlowLayoutPanel();
            pictureBox1 = new PictureBox();
            SearchbarTxtbox = new TextBox();
            panel3 = new Panel();
            panel4 = new Panel();
            bestseller_lbl = new Label();
            panel5 = new Panel();
            panel6 = new Panel();
            panel2.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel3.SuspendLayout();
            panel4.SuspendLayout();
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
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            panel1.BackColor = Color.Maroon;
            panel1.Location = new Point(4, 115);
            panel1.Name = "panel1";
            panel1.Size = new Size(188, 621);
            panel1.TabIndex = 1;
            panel1.Paint += panel1_Paint;
            // 
            // greet
            // 
            greet.AutoSize = true;
            greet.Font = new Font("Segoe UI", 15F);
            greet.Location = new Point(12, 62);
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
            panel2.Size = new Size(1192, 38);
            panel2.TabIndex = 4;
            panel2.Paint += panel2_Paint;
            // 
            // Close_lbl
            // 
            Close_lbl.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Close_lbl.AutoSize = true;
            Close_lbl.Font = new Font("Segoe UI", 12F);
            Close_lbl.ForeColor = SystemColors.ActiveCaptionText;
            Close_lbl.Location = new Point(1164, 4);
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
            Maximized_lbl.Location = new Point(1134, 4);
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
            Minimized_lbl.Location = new Point(1101, 11);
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
            flowLayoutPanel1.Size = new Size(656, 48);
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
            SearchbarTxtbox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            SearchbarTxtbox.BorderStyle = BorderStyle.FixedSingle;
            SearchbarTxtbox.Font = new Font("Segoe UI", 12F);
            SearchbarTxtbox.Location = new Point(51, 3);
            SearchbarTxtbox.Multiline = true;
            SearchbarTxtbox.Name = "SearchbarTxtbox";
            SearchbarTxtbox.PlaceholderText = "Search";
            SearchbarTxtbox.Size = new Size(365, 35);
            SearchbarTxtbox.TabIndex = 7;
            // 
            // panel3
            // 
            panel3.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel3.BackColor = Color.Maroon;
            panel3.Controls.Add(flowLayoutPanel1);
            panel3.Location = new Point(531, 54);
            panel3.Name = "panel3";
            panel3.Size = new Size(662, 54);
            panel3.TabIndex = 6;
            panel3.Paint += panel3_Paint;
            // 
            // panel4
            // 
            panel4.Controls.Add(bestseller_lbl);
            panel4.Location = new Point(198, 115);
            panel4.Name = "panel4";
            panel4.Size = new Size(643, 272);
            panel4.TabIndex = 7;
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
            // panel5
            // 
            panel5.BackColor = Color.Maroon;
            panel5.Location = new Point(870, 119);
            panel5.Name = "panel5";
            panel5.Size = new Size(314, 572);
            panel5.TabIndex = 8;
            // 
            // panel6
            // 
            panel6.Location = new Point(203, 406);
            panel6.Name = "panel6";
            panel6.Size = new Size(644, 275);
            panel6.TabIndex = 9;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Snow;
            ClientSize = new Size(1201, 764);
            Controls.Add(panel6);
            Controls.Add(panel5);
            Controls.Add(panel4);
            Controls.Add(panel3);
            Controls.Add(greet);
            Controls.Add(panel2);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            Text = "Cafeteria";
            WindowState = FormWindowState.Maximized;
            Load += Form1_Load;
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            flowLayoutPanel1.ResumeLayout(false);
            flowLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel3.ResumeLayout(false);
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Panel panel1;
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
        private Panel panel5;
        private Panel panel6;
    }
}
