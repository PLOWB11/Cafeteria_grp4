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
            textBox1 = new TextBox();
            panel3 = new Panel();
            panel2.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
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
            panel1.BackColor = Color.Maroon;
            panel1.Location = new Point(4, 107);
            panel1.Name = "panel1";
            panel1.Size = new Size(188, 629);
            panel1.TabIndex = 1;
            // 
            // greet
            // 
            greet.AutoSize = true;
            greet.Location = new Point(12, 62);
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
            panel2.Size = new Size(961, 38);
            panel2.TabIndex = 4;
            panel2.Paint += panel2_Paint;
            // 
            // Close_lbl
            // 
            Close_lbl.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Close_lbl.AutoSize = true;
            Close_lbl.Font = new Font("Segoe UI", 12F);
            Close_lbl.ForeColor = Color.Cornsilk;
            Close_lbl.Location = new Point(933, 4);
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
            Maximized_lbl.Location = new Point(903, 4);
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
            Minimized_lbl.Location = new Point(870, 11);
            Minimized_lbl.Name = "Minimized_lbl";
            Minimized_lbl.Size = new Size(27, 20);
            Minimized_lbl.TabIndex = 1;
            Minimized_lbl.Text = "___";
            Minimized_lbl.Click += label2_Click;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.BackColor = Color.White;
            flowLayoutPanel1.Controls.Add(pictureBox1);
            flowLayoutPanel1.Controls.Add(textBox1);
            flowLayoutPanel1.Location = new Point(3, 3);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(425, 48);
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
            // textBox1
            // 
            textBox1.BorderStyle = BorderStyle.FixedSingle;
            textBox1.Font = new Font("Segoe UI", 12F);
            textBox1.Location = new Point(51, 3);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "Search";
            textBox1.Size = new Size(365, 35);
            textBox1.TabIndex = 7;
            // 
            // panel3
            // 
            panel3.BackColor = Color.Maroon;
            panel3.Controls.Add(flowLayoutPanel1);
            panel3.Location = new Point(527, 78);
            panel3.Name = "panel3";
            panel3.Size = new Size(431, 54);
            panel3.TabIndex = 6;
            panel3.Paint += panel3_Paint;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Snow;
            ClientSize = new Size(970, 764);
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
        private TextBox textBox1;
        private Panel panel3;
    }
}
