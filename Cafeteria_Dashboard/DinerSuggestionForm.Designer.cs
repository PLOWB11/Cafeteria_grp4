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
            label3 = new Label();
            backButton = new Button();
            CloseBtn = new Label();
            Maximizedbtn = new Label();
            Minimizedlbl2 = new Label();
            panel2 = new Panel();
            Dinnerfoodsbutton = new Button();
            lunchfoodsbutton = new Button();
            Breakfastbutton = new Button();
            Randombutton = new Button();
            label1 = new Label();
            label2 = new Label();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox3 = new PictureBox();
            pictureBox4 = new PictureBox();
            pictureBox5 = new PictureBox();
            pictureBox6 = new PictureBox();
            food1 = new Label();
            food2 = new Label();
            food3 = new Label();
            food4 = new Label();
            food5 = new Label();
            food6 = new Label();
            Description = new Label();
            Prev = new Button();
            Next = new Button();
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
            panel1.Controls.Add(label3);
            panel1.Controls.Add(backButton);
            panel1.Controls.Add(CloseBtn);
            panel1.Controls.Add(Maximizedbtn);
            panel1.Controls.Add(Minimizedlbl2);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(3, 2, 3, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(1620, 64);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            label3.ForeColor = Color.White;
            label3.Location = new Point(126, 16);
            label3.Name = "label3";
            label3.Size = new Size(191, 30);
            label3.TabIndex = 5;
            label3.Text = "Diner Suggestion";
            // 
            // backButton
            // 
            backButton.BackColor = Color.White;
            backButton.FlatStyle = FlatStyle.Flat;
            backButton.ForeColor = Color.Maroon;
            backButton.Location = new Point(20, 16);
            backButton.Name = "backButton";
            backButton.Size = new Size(86, 32);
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
            CloseBtn.Location = new Point(1581, 16);
            CloseBtn.Name = "CloseBtn";
            CloseBtn.Size = new Size(19, 21);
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
            Maximizedbtn.Location = new Point(1551, 16);
            Maximizedbtn.Name = "Maximizedbtn";
            Maximizedbtn.Size = new Size(20, 21);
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
            Minimizedlbl2.Location = new Point(1521, 22);
            Minimizedlbl2.Name = "Minimizedlbl2";
            Minimizedlbl2.Size = new Size(31, 21);
            Minimizedlbl2.TabIndex = 1;
            Minimizedlbl2.Text = "___";
            Minimizedlbl2.Click += Minimizedlbl2_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.Maroon;
            panel2.Controls.Add(Dinnerfoodsbutton);
            panel2.Controls.Add(lunchfoodsbutton);
            panel2.Controls.Add(Breakfastbutton);
            panel2.Controls.Add(Randombutton);
            panel2.Location = new Point(4, 74);
            panel2.Margin = new Padding(3, 2, 3, 2);
            panel2.Name = "panel2";
            panel2.Size = new Size(298, 754);
            panel2.TabIndex = 1;
            panel2.Paint += panel2_Paint;
            // 
            // Dinnerfoodsbutton
            // 
            Dinnerfoodsbutton.Font = new Font("Microsoft Sans Serif", 19.7999973F, FontStyle.Bold | FontStyle.Italic);
            Dinnerfoodsbutton.ForeColor = Color.Maroon;
            Dinnerfoodsbutton.Location = new Point(18, 370);
            Dinnerfoodsbutton.Margin = new Padding(3, 2, 3, 2);
            Dinnerfoodsbutton.Name = "Dinnerfoodsbutton";
            Dinnerfoodsbutton.Size = new Size(262, 57);
            Dinnerfoodsbutton.TabIndex = 4;
            Dinnerfoodsbutton.Text = "Dinner Foods";
            Dinnerfoodsbutton.UseVisualStyleBackColor = true;
            Dinnerfoodsbutton.Click += Dinnerfoodsbutton_Click;
            // 
            // lunchfoodsbutton
            // 
            lunchfoodsbutton.Font = new Font("Microsoft Sans Serif", 19.7999973F, FontStyle.Bold | FontStyle.Italic);
            lunchfoodsbutton.ForeColor = Color.Maroon;
            lunchfoodsbutton.Location = new Point(17, 258);
            lunchfoodsbutton.Margin = new Padding(3, 2, 3, 2);
            lunchfoodsbutton.Name = "lunchfoodsbutton";
            lunchfoodsbutton.Size = new Size(262, 57);
            lunchfoodsbutton.TabIndex = 3;
            lunchfoodsbutton.Text = "Lunch Foods";
            lunchfoodsbutton.UseVisualStyleBackColor = true;
            lunchfoodsbutton.Click += lunchfoodsbutton_Click;
            // 
            // Breakfastbutton
            // 
            Breakfastbutton.Font = new Font("Microsoft Sans Serif", 19.7999973F, FontStyle.Bold | FontStyle.Italic);
            Breakfastbutton.ForeColor = Color.Maroon;
            Breakfastbutton.Location = new Point(17, 147);
            Breakfastbutton.Margin = new Padding(3, 2, 3, 2);
            Breakfastbutton.Name = "Breakfastbutton";
            Breakfastbutton.Size = new Size(262, 57);
            Breakfastbutton.TabIndex = 2;
            Breakfastbutton.Text = "Breakfast";
            Breakfastbutton.UseVisualStyleBackColor = true;
            Breakfastbutton.Click += Breakfastbutton_Click;
            // 
            // Randombutton
            // 
            Randombutton.Font = new Font("Microsoft Sans Serif", 19.7999973F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            Randombutton.ForeColor = Color.Maroon;
            Randombutton.Location = new Point(15, 34);
            Randombutton.Margin = new Padding(3, 2, 3, 2);
            Randombutton.Name = "Randombutton";
            Randombutton.Size = new Size(262, 57);
            Randombutton.TabIndex = 1;
            Randombutton.Text = "All Foods";
            Randombutton.UseVisualStyleBackColor = true;
            Randombutton.Click += button2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 25.8000011F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Maroon;
            label1.Location = new Point(320, 74);
            label1.Name = "label1";
            label1.Size = new Size(340, 39);
            label1.TabIndex = 4;
            label1.Text = "Find your next meal";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 16.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Gray;
            label2.Location = new Point(320, 117);
            label2.Name = "label2";
            label2.Size = new Size(468, 26);
            label2.TabIndex = 5;
            label2.Text = "Choose a serving time to explore the menu";
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.LightGray;
            pictureBox1.Location = new Point(357, 172);
            pictureBox1.Margin = new Padding(3, 2, 3, 2);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(390, 158);
            pictureBox1.TabIndex = 6;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.LightGray;
            pictureBox2.Location = new Point(792, 172);
            pictureBox2.Margin = new Padding(3, 2, 3, 2);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(390, 158);
            pictureBox2.TabIndex = 7;
            pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.BackColor = Color.LightGray;
            pictureBox3.Location = new Point(1229, 172);
            pictureBox3.Margin = new Padding(3, 2, 3, 2);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(390, 158);
            pictureBox3.TabIndex = 8;
            pictureBox3.TabStop = false;
            // 
            // pictureBox4
            // 
            pictureBox4.BackColor = Color.LightGray;
            pictureBox4.Location = new Point(357, 416);
            pictureBox4.Margin = new Padding(3, 2, 3, 2);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(390, 158);
            pictureBox4.TabIndex = 11;
            pictureBox4.TabStop = false;
            // 
            // pictureBox5
            // 
            pictureBox5.BackColor = Color.LightGray;
            pictureBox5.Location = new Point(792, 416);
            pictureBox5.Margin = new Padding(3, 2, 3, 2);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(390, 158);
            pictureBox5.TabIndex = 10;
            pictureBox5.TabStop = false;
            // 
            // pictureBox6
            // 
            pictureBox6.BackColor = Color.LightGray;
            pictureBox6.Location = new Point(1229, 416);
            pictureBox6.Margin = new Padding(3, 2, 3, 2);
            pictureBox6.Name = "pictureBox6";
            pictureBox6.Size = new Size(390, 158);
            pictureBox6.TabIndex = 9;
            pictureBox6.TabStop = false;
            // 
            // food1
            // 
            food1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            food1.ForeColor = Color.Maroon;
            food1.Location = new Point(357, 337);
            food1.Name = "food1";
            food1.Size = new Size(390, 24);
            food1.TabIndex = 12;
            food1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // food2
            // 
            food2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            food2.ForeColor = Color.Maroon;
            food2.Location = new Point(792, 337);
            food2.Name = "food2";
            food2.Size = new Size(390, 24);
            food2.TabIndex = 13;
            food2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // food3
            // 
            food3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            food3.ForeColor = Color.Maroon;
            food3.Location = new Point(1229, 337);
            food3.Name = "food3";
            food3.Size = new Size(390, 24);
            food3.TabIndex = 14;
            food3.TextAlign = ContentAlignment.MiddleCenter;
            food3.Click += label6_Click;
            // 
            // food4
            // 
            food4.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            food4.ForeColor = Color.Maroon;
            food4.Location = new Point(357, 581);
            food4.Name = "food4";
            food4.Size = new Size(390, 24);
            food4.TabIndex = 15;
            food4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // food5
            // 
            food5.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            food5.ForeColor = Color.Maroon;
            food5.Location = new Point(792, 581);
            food5.Name = "food5";
            food5.Size = new Size(390, 24);
            food5.TabIndex = 16;
            food5.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // food6
            // 
            food6.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            food6.ForeColor = Color.Maroon;
            food6.Location = new Point(1229, 581);
            food6.Name = "food6";
            food6.Size = new Size(390, 24);
            food6.TabIndex = 17;
            food6.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Description
            // 
            Description.Font = new Font("Segoe UI", 10F);
            Description.ForeColor = Color.FromArgb(55, 35, 25);
            Description.Location = new Point(357, 650);
            Description.Name = "Description";
            Description.Size = new Size(1262, 165);
            Description.TabIndex = 18;
            Description.Text = "Choose a food category to view suggestions.";
            // 
            // Prev
            // 
            Prev.BackColor = Color.Maroon;
            Prev.Enabled = false;
            Prev.ForeColor = Color.White;
            Prev.Location = new Point(888, 615);
            Prev.Name = "Prev";
            Prev.Size = new Size(75, 25);
            Prev.TabIndex = 19;
            Prev.Text = "Prev";
            Prev.UseVisualStyleBackColor = false;
            Prev.Click += Prev_Click;
            // 
            // Next
            // 
            Next.BackColor = Color.Maroon;
            Next.Enabled = false;
            Next.ForeColor = Color.White;
            Next.Location = new Point(991, 615);
            Next.Name = "Next";
            Next.Size = new Size(75, 25);
            Next.TabIndex = 20;
            Next.Text = "Next";
            Next.UseVisualStyleBackColor = false;
            Next.Click += Next_Click;
            // 
            // DinnerSuggestionForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Snow;
            ClientSize = new Size(1620, 826);
            Controls.Add(Next);
            Controls.Add(Prev);
            Controls.Add(Description);
            Controls.Add(food6);
            Controls.Add(food5);
            Controls.Add(food4);
            Controls.Add(food3);
            Controls.Add(food2);
            Controls.Add(food1);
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
            Margin = new Padding(3, 2, 3, 2);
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
        private Button Randombutton;
        private Button Dinnerfoodsbutton;
        private Button lunchfoodsbutton;
        private Button Breakfastbutton;
        private Label label1;
        private Label label2;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private PictureBox pictureBox3;
        private PictureBox pictureBox4;
        private PictureBox pictureBox5;
        private PictureBox pictureBox6;
        private Label label3;
        private Label food1;
        private Label food2;
        private Label food3;
        private Label food4;
        private Label food5;
        private Label food6;
        private Label Description;
        private Button Prev;
        private Button Next;
    }
}