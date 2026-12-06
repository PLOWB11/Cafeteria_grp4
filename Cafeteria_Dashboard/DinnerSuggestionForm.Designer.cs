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
            CloseBtn = new Label();
            Maximizedbtn = new Label();
            Minimizedlbl2 = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel1.Controls.Add(CloseBtn);
            panel1.Controls.Add(Maximizedbtn);
            panel1.Controls.Add(Minimizedlbl2);
            panel1.Location = new Point(3, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(889, 43);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            // 
            // CloseBtn
            // 
            CloseBtn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            CloseBtn.AutoSize = true;
            CloseBtn.Font = new Font("Segoe UI", 12F);
            CloseBtn.ForeColor = Color.White;
            CloseBtn.Location = new Point(859, 7);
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
            Maximizedbtn.Font = new Font("Segoe UI", 12F);
            Maximizedbtn.ForeColor = Color.White;
            Maximizedbtn.Location = new Point(835, 7);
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
            Minimizedlbl2.ForeColor = Color.White;
            Minimizedlbl2.Location = new Point(802, 7);
            Minimizedlbl2.Name = "Minimizedlbl2";
            Minimizedlbl2.Size = new Size(27, 20);
            Minimizedlbl2.TabIndex = 1;
            Minimizedlbl2.Text = "___";
            Minimizedlbl2.Click += Minimizedlbl2_Click;
            // 
            // DinnerSuggestionForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Goldenrod;
            ClientSize = new Size(904, 851);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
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
        private Label Minimizedlbl2;
        private Label Maximizedbtn;
        private Label CloseBtn;
    }
}