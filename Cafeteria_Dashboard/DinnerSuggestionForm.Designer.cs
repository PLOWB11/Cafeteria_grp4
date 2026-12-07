namespace Cafeteria_Dashboard
{
    partial class DinnerSuggestionForm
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
            panel1 = new Panel();
            backButton = new Button();
            CloseBtn = new Label();
            Maximizedbtn = new Label();
            Minimizedlbl2 = new Label();
            panel2 = new Panel();
            button3 = new Button();
            button4 = new Button();
            button1 = new Button();
            button2 = new Button();
            label1 = new Label();
            label2 = new Label();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox3 = new PictureBox();
            pictureBox4 = new PictureBox();
            pictureBox5 = new PictureBox();
            pictureBox6 = new PictureBox();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Maroon;
            panel1.Controls.Add(backButton);
            panel1.Controls.Add(CloseBtn);
            panel1.Controls.Add(Maximizedbtn);
            panel1.Controls.Add(Minimizedlbl2);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1907, 85);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            // 
            // backButton
            // 
            backButton.BackColor = Color.White;
            backButton.FlatStyle = FlatStyle.Flat;
            backButton.ForeColor = Color.Maroon;
            backButton.Location = new Point(23, 21);
            backButton.Margin = new Padding(3, 4, 3, 4);
            backButton.Name = "backButton";
            backButton.Size = new Size(98, 43);
            backButton.TabIndex = 4;
            backButton.Text = "Back";
            backButton.UseVisualStyleBackColor = false;
            backButton.Click += backButton_Click;
            // 
            // CloseBtn
            // 
            CloseBtn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            CloseBtn.AutoSize = true;
            CloseBtn.Cursor = Cursors.Hand;
            CloseBtn.Font = new Font("Segoe UI", 12F);
            CloseBtn.ForeColor = Color.White;
            CloseBtn.Location = new Point(1863, 21);
            CloseBtn.Name = "CloseBtn";
            CloseBtn.Size = new Size(24, 28);
            CloseBtn.TabIndex = 3;
            CloseBtn.Text = "X";
            CloseBtn.Click += label2_Click;
            // 
            // Maximizedbtn
            // 
            Maximizedbtn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Maximizedbtn.AutoSize = true;
            Maximizedbtn.Cursor = Cursors.Hand;
            Maximizedbtn.Font = new Font("Segoe UI", 12F);
            Maximizedbtn.ForeColor = Color.White;
            Maximizedbtn.Location = new Point(1829, 21);
            Maximizedbtn.Name = "Maximizedbtn";
            Maximizedbtn.Size = new Size(24, 28);
            Maximizedbtn.TabIndex = 2;
            Maximizedbtn.Text = "□";
            Maximizedbtn.Click += label1_Click;
            // 
            // Minimizedlbl2
            // 
            Minimizedlbl2.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Minimizedlbl2.AutoSize = true;
            Minimizedlbl2.Cursor = Cursors.Hand;
            Minimizedlbl2.Font = new Font("Segoe UI", 12F);
            Minimizedlbl2.ForeColor = Color.White;
            Minimizedlbl2.Location = new Point(1794, 29);
            Minimizedlbl2.Name = "Minimizedlbl2";
            Minimizedlbl2.Size = new Size(36, 28);
            Minimizedlbl2.TabIndex = 1;
            Minimizedlbl2.Text = "___";
            Minimizedlbl2.Click += Minimizedlbl2_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.Maroon;
            panel2.Controls.Add(button3);
            panel2.Controls.Add(button4);
            panel2.Controls.Add(button1);
            panel2.Controls.Add(button2);
            panel2.Location = new Point(4, 98);
            panel2.Name = "panel2";
            panel2.Size = new Size(341, 1006);
            panel2.TabIndex = 1;
            panel2.Paint += panel2_Paint;
            // 
            // button3
            // 
            button3.Font = new Font("Modern No. 20", 19.7999973F, FontStyle.Bold | FontStyle.Italic);
            button3.ForeColor = Color.Maroon;
            button3.Location = new Point(21, 494);
            button3.Name = "button3";
            button3.Size = new Size(299, 76);
            button3.TabIndex = 4;
            button3.Text = "Dinner Foods";
            button3.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            button4.Font = new Font("Modern No. 20", 19.7999973F, FontStyle.Bold | FontStyle.Italic);
            button4.ForeColor = Color.Maroon;
            button4.Location = new Point(19, 344);
            button4.Name = "button4";
            button4.Size = new Size(299, 76);
            button4.TabIndex = 3;
            button4.Text = "Lunch Foods";
            button4.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.Font = new Font("Modern No. 20", 19.7999973F, FontStyle.Bold | FontStyle.Italic);
            button1.ForeColor = Color.Maroon;
            button1.Location = new Point(19, 196);
            button1.Name = "button1";
            button1.Size = new Size(299, 76);
            button1.TabIndex = 2;
            button1.Text = "Breakfast";
            button1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Font = new Font("Modern No. 20", 19.7999973F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            button2.ForeColor = Color.Maroon;
            button2.Location = new Point(17, 46);
            button2.Name = "button2";
            button2.Size = new Size(299, 76);
            button2.TabIndex = 1;
            button2.Text = "Random";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Modern No. 20", 25.8000011F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Maroon;
            label1.Location = new Point(366, 98);
            label1.Name = "label1";
            label1.Size = new Size(401, 45);
            label1.TabIndex = 4;
            label1.Text = "Find your next meal";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Modern No. 20", 16.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Gray;
            label2.Location = new Point(366, 156);
            label2.Name = "label2";
            label2.Size = new Size(526, 30);
            label2.TabIndex = 5;
            label2.Text = "Choose a serving time to explore the menu";
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.LightGray;
            pictureBox1.Location = new Point(408, 229);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(446, 211);
            pictureBox1.TabIndex = 6;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.LightGray;
            pictureBox2.Location = new Point(905, 229);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(446, 211);
            pictureBox2.TabIndex = 7;
            pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.BackColor = Color.LightGray;
            pictureBox3.Location = new Point(1405, 229);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(446, 211);
            pictureBox3.TabIndex = 8;
            pictureBox3.TabStop = false;
            // 
            // pictureBox4
            // 
            pictureBox4.BackColor = Color.LightGray;
            pictureBox4.Location = new Point(1405, 555);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(446, 211);
            pictureBox4.TabIndex = 11;
            pictureBox4.TabStop = false;
            // 
            // pictureBox5
            // 
            pictureBox5.BackColor = Color.LightGray;
            pictureBox5.Location = new Point(905, 555);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(446, 211);
            pictureBox5.TabIndex = 10;
            pictureBox5.TabStop = false;
            // 
            // pictureBox6
            // 
            pictureBox6.BackColor = Color.LightGray;
            pictureBox6.Location = new Point(408, 555);
            pictureBox6.Name = "pictureBox6";
            pictureBox6.Size = new Size(446, 211);
            pictureBox6.TabIndex = 9;
            pictureBox6.TabStop = false;
            // 
            // DinnerSuggestionForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.Snow;
            ClientSize = new Size(1928, 1102);
            Controls.Add(pictureBox4);
            Controls.Add(pictureBox5);
            Controls.Add(pictureBox6);
            Controls.Add(pictureBox3);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(panel2);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "DinnerSuggestionForm";
            Text = "DinnerSuggestionForm";
            WindowState = FormWindowState.Maximized;
            Load += DinnerSuggestionForm_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Button backButton;
        private Label Minimizedlbl2;
        private Label Maximizedbtn;
        private Label CloseBtn;
        private Panel panel2;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button1;
        private Label label1;
        private Label label2;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private PictureBox pictureBox3;
        private PictureBox pictureBox4;
        private PictureBox pictureBox5;
        private PictureBox pictureBox6;
    }
}