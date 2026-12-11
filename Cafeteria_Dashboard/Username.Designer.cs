namespace Cafeteria_Dashboard
{
    partial class CustomerNameForm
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
            Namelbl = new Label();
            Name_txtbox = new TextBox();
            EnterBTN = new Button();
            Close_lbl1 = new Label();
            Minimized_lbl1 = new Label();
            SuspendLayout();
            // 
            // Namelbl
            // 
            Namelbl.AutoSize = true;
            Namelbl.Location = new Point(40, 80);
            Namelbl.Name = "Namelbl";
            Namelbl.Size = new Size(54, 20);
            Namelbl.TabIndex = 0;
            Namelbl.Text = "NAME:";
            // 
            // Name_txtbox
            // 
            Name_txtbox.Location = new Point(112, 77);
            Name_txtbox.Multiline = true;
            Name_txtbox.Name = "Name_txtbox";
            Name_txtbox.Size = new Size(240, 27);
            Name_txtbox.TabIndex = 1;
            // 
            // EnterBTN
            // 
            EnterBTN.Location = new Point(151, 141);
            EnterBTN.Name = "EnterBTN";
            EnterBTN.Size = new Size(149, 62);
            EnterBTN.TabIndex = 2;
            EnterBTN.Text = "Enter";
            EnterBTN.UseVisualStyleBackColor = true;
            EnterBTN.Click += EnterBTN_Click;
            // 
            // Close_lbl1
            // 
            Close_lbl1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Close_lbl1.AutoSize = true;
            Close_lbl1.Font = new Font("Segoe UI", 12F);
            Close_lbl1.ForeColor = Color.Cornsilk;
            Close_lbl1.Location = new Point(422, 9);
            Close_lbl1.Name = "Close_lbl1";
            Close_lbl1.Size = new Size(21, 28);
            Close_lbl1.TabIndex = 9;
            Close_lbl1.Text = "x";
            Close_lbl1.Click += Close_lbl1_Click;
            // 
            // Minimized_lbl1
            // 
            Minimized_lbl1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Minimized_lbl1.AutoSize = true;
            Minimized_lbl1.Font = new Font("Segoe UI", 9F);
            Minimized_lbl1.ForeColor = Color.Cornsilk;
            Minimized_lbl1.Location = new Point(389, 16);
            Minimized_lbl1.Name = "Minimized_lbl1";
            Minimized_lbl1.Size = new Size(27, 20);
            Minimized_lbl1.TabIndex = 7;
            Minimized_lbl1.Text = "___";
            Minimized_lbl1.Click += Minimized_lbl1_Click;
            // 
            // Customer name
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Goldenrod;
            ClientSize = new Size(451, 257);
            Controls.Add(Close_lbl1);
            Controls.Add(Minimized_lbl1);
            Controls.Add(EnterBTN);
            Controls.Add(Name_txtbox);
            Controls.Add(Namelbl);
            FormBorderStyle = FormBorderStyle.None;
            Name = "CustomerNameForm";
            Text = "Customer Name";
            Load += CustomerNameForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Namelbl;
        private TextBox Name_txtbox;
        private Button EnterBTN;
        private Label Close_lbl1;
        private Label Minimized_lbl1;
    }
}