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
            panel1.SuspendLayout();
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
            panel1.Margin = new Padding(3, 2, 3, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(1599, 64);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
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
            CloseBtn.Location = new Point(1560, 16);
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
            Maximizedbtn.Location = new Point(1530, 16);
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
            Minimizedlbl2.Location = new Point(1500, 22);
            Minimizedlbl2.Name = "Minimizedlbl2";
            Minimizedlbl2.Size = new Size(22, 15);
            Minimizedlbl2.TabIndex = 1;
            Minimizedlbl2.Text = "___";
            Minimizedlbl2.Click += Minimizedlbl2_Click;
            // 
            // DinnerSuggestionForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Snow;
            ClientSize = new Size(1599, 663);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(3, 2, 3, 2);
            Name = "DinnerSuggestionForm";
            Text = "DinnerSuggestionForm";
            WindowState = FormWindowState.Maximized;
            Load += DinnerSuggestionForm_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button backButton;
        private Label Minimizedlbl2;
        private Label Maximizedbtn;
        private Label CloseBtn;
    }
}