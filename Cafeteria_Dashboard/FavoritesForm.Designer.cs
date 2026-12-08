namespace Cafeteria_Dashboard
{
    partial class FavoritesForm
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
            navigationPanel = new Panel();
            backButton = new Button();
            titleLabel = new Label();
            minimizeWindowLabel = new Label();
            maximizeWindowLabel = new Label();
            closeWindowLabel = new Label();
            flowFavorites = new FlowLayoutPanel();
            favoriteCardPanel = new Panel();
            favoriteDescriptionLabel = new Label();
            favoriteHeartLabel = new Label();
            favoriteNameLabel = new Label();
            navigationPanel.SuspendLayout();
            flowFavorites.SuspendLayout();
            favoriteCardPanel.SuspendLayout();
            SuspendLayout();
            // 
            // navigationPanel
            // 
            navigationPanel.BackColor = Color.Maroon;
            navigationPanel.Controls.Add(backButton);
            navigationPanel.Controls.Add(titleLabel);
            navigationPanel.Controls.Add(minimizeWindowLabel);
            navigationPanel.Controls.Add(maximizeWindowLabel);
            navigationPanel.Controls.Add(closeWindowLabel);
            navigationPanel.Dock = DockStyle.Top;
            navigationPanel.Location = new Point(0, 0);
            navigationPanel.Name = "navigationPanel";
            navigationPanel.Size = new Size(1200, 64);
            navigationPanel.TabIndex = 0;
            navigationPanel.Paint += navigationPanel_Paint;
            // 
            // backButton
            // 
            backButton.BackColor = Color.White;
            backButton.FlatStyle = FlatStyle.Flat;
            backButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            backButton.ForeColor = Color.Maroon;
            backButton.Location = new Point(20, 16);
            backButton.Name = "backButton";
            backButton.Size = new Size(86, 32);
            backButton.TabIndex = 0;
            backButton.Text = "Back";
            backButton.UseVisualStyleBackColor = false;
            backButton.Click += backButton_Click;
            // 
            // titleLabel
            // 
            titleLabel.AutoSize = true;
            titleLabel.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            titleLabel.ForeColor = Color.White;
            titleLabel.Location = new Point(126, 16);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(192, 30);
            titleLabel.TabIndex = 1;
            titleLabel.Text = "YOUR FAVORITES";
            // 
            // minimizeWindowLabel
            // 
            minimizeWindowLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            minimizeWindowLabel.AutoSize = true;
            minimizeWindowLabel.Cursor = Cursors.Hand;
            minimizeWindowLabel.Font = new Font("Segoe UI", 12F);
            minimizeWindowLabel.ForeColor = Color.White;
            minimizeWindowLabel.Location = new Point(1110, 22);
            minimizeWindowLabel.Name = "minimizeWindowLabel";
            minimizeWindowLabel.Size = new Size(31, 21);
            minimizeWindowLabel.TabIndex = 2;
            minimizeWindowLabel.Text = "___";
            minimizeWindowLabel.Click += minimizeButton_Click;
            // 
            // maximizeWindowLabel
            // 
            maximizeWindowLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            maximizeWindowLabel.AutoSize = true;
            maximizeWindowLabel.Cursor = Cursors.Hand;
            maximizeWindowLabel.Font = new Font("Segoe UI", 12F);
            maximizeWindowLabel.ForeColor = Color.White;
            maximizeWindowLabel.Location = new Point(1140, 16);
            maximizeWindowLabel.Name = "maximizeWindowLabel";
            maximizeWindowLabel.Size = new Size(20, 21);
            maximizeWindowLabel.TabIndex = 3;
            maximizeWindowLabel.Text = "□";
            maximizeWindowLabel.Click += maximizeButton_Click;
            // 
            // closeWindowLabel
            // 
            closeWindowLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            closeWindowLabel.AutoSize = true;
            closeWindowLabel.Cursor = Cursors.Hand;
            closeWindowLabel.Font = new Font("Segoe UI", 12F);
            closeWindowLabel.ForeColor = Color.White;
            closeWindowLabel.Location = new Point(1170, 16);
            closeWindowLabel.Name = "closeWindowLabel";
            closeWindowLabel.Size = new Size(19, 21);
            closeWindowLabel.TabIndex = 4;
            closeWindowLabel.Text = "X";
            closeWindowLabel.Click += closeButton_Click;
            // 
            // flowFavorites
            // 
            flowFavorites.AutoScroll = true;
            flowFavorites.BackColor = Color.FromArgb(248, 246, 240);
            flowFavorites.Controls.Add(favoriteCardPanel);
            flowFavorites.Dock = DockStyle.Fill;
            flowFavorites.Location = new Point(0, 64);
            flowFavorites.Name = "flowFavorites";
            flowFavorites.Padding = new Padding(24);
            flowFavorites.Size = new Size(1200, 636);
            flowFavorites.TabIndex = 1;
            flowFavorites.Paint += flowFavorites_Paint_1;
            // 
            // favoriteCardPanel
            // 
            favoriteCardPanel.BackColor = Color.White;
            favoriteCardPanel.BorderStyle = BorderStyle.FixedSingle;
            favoriteCardPanel.Controls.Add(favoriteDescriptionLabel);
            favoriteCardPanel.Controls.Add(favoriteHeartLabel);
            favoriteCardPanel.Controls.Add(favoriteNameLabel);
            favoriteCardPanel.Location = new Point(36, 36);
            favoriteCardPanel.Margin = new Padding(12);
            favoriteCardPanel.Name = "favoriteCardPanel";
            favoriteCardPanel.Size = new Size(320, 150);
            favoriteCardPanel.TabIndex = 0;
            // 
            // favoriteDescriptionLabel
            // 
            favoriteDescriptionLabel.AutoSize = true;
            favoriteDescriptionLabel.Font = new Font("Segoe UI", 10F);
            favoriteDescriptionLabel.ForeColor = Color.DimGray;
            favoriteDescriptionLabel.Location = new Point(20, 82);
            favoriteDescriptionLabel.Name = "favoriteDescriptionLabel";
            favoriteDescriptionLabel.Size = new Size(193, 19);
            favoriteDescriptionLabel.TabIndex = 2;
            favoriteDescriptionLabel.Text = "Added from the menu catalog";
            // 
            // favoriteHeartLabel
            // 
            favoriteHeartLabel.AutoSize = true;
            favoriteHeartLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            favoriteHeartLabel.ForeColor = Color.Maroon;
            favoriteHeartLabel.Location = new Point(270, 18);
            favoriteHeartLabel.Name = "favoriteHeartLabel";
            favoriteHeartLabel.Size = new Size(30, 32);
            favoriteHeartLabel.TabIndex = 1;
            favoriteHeartLabel.Text = "♥";
            // 
            // favoriteNameLabel
            // 
            favoriteNameLabel.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            favoriteNameLabel.ForeColor = Color.FromArgb(55, 35, 25);
            favoriteNameLabel.Location = new Point(20, 32);
            favoriteNameLabel.Name = "favoriteNameLabel";
            favoriteNameLabel.Size = new Size(245, 40);
            favoriteNameLabel.TabIndex = 0;
            favoriteNameLabel.Text = "Chicken Adobo";
            // 
            // FavoritesForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 246, 240);
            ClientSize = new Size(1200, 700);
            Controls.Add(flowFavorites);
            Controls.Add(navigationPanel);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FavoritesForm";
            Text = "Favorites";
            Load += FavoritesForm_Load;
            navigationPanel.ResumeLayout(false);
            navigationPanel.PerformLayout();
            flowFavorites.ResumeLayout(false);
            favoriteCardPanel.ResumeLayout(false);
            favoriteCardPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private FlowLayoutPanel flowFavorites;
        private Panel navigationPanel;
        private Button backButton;
        private Label titleLabel;
        private Panel favoriteCardPanel;
        private Label favoriteNameLabel;
        private Label favoriteHeartLabel;
        private Label favoriteDescriptionLabel;
        private Label closeWindowLabel;
        private Label maximizeWindowLabel;
        private Label minimizeWindowLabel;
    }
}
