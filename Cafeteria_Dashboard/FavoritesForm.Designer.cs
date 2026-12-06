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
            flowFavorites = new FlowLayoutPanel();
            SuspendLayout();
            // 
            // flowFavorites
            // 
            flowFavorites.AutoSize = true;
            flowFavorites.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flowFavorites.Dock = DockStyle.Fill;
            flowFavorites.Location = new Point(0, 0);
            flowFavorites.Name = "flowFavorites";
            flowFavorites.Size = new Size(1583, 481);
            flowFavorites.TabIndex = 0;
            flowFavorites.Paint += flowFavorites_Paint;
            // 
            // FavoritesForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            ClientSize = new Size(1583, 481);
            Controls.Add(flowFavorites);
            Name = "FavoritesForm";
            Text = "FavoritesForm";
            Load += FavoritesForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private FlowLayoutPanel flowFavorites;
    }
}