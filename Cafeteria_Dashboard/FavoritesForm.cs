using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Cafeteria_Dashboard.Database;

namespace Cafeteria_Dashboard
{
    public partial class FavoritesForm : Form
    {
        private readonly dashboard? dashboardForm;
        private readonly int currentUserId;

        public FavoritesForm() : this(null)
        {
        }

        public FavoritesForm(dashboard? dashboardForm, string? selectedMenuItem = null)
        {
            InitializeComponent();
            this.dashboardForm = dashboardForm;
            currentUserId = dashboardForm?.CurrentUserId ?? 0;
            WindowState = FormWindowState.Maximized;

            FormDragHelper.EnableDrag(this, navigationPanel);
        }

        private void closeButton_Click(object sender, EventArgs e)
        {
            WindowControlActions.ExitApplication();
        }

        private void maximizeButton_Click(object sender, EventArgs e)
        {
            WindowControlActions.ToggleMaximize(this);
        }

        private void minimizeButton_Click(object sender, EventArgs e)
        {
            WindowControlActions.Minimize(this);
        }

        private void backButton_Click(object sender, EventArgs e)
        {
            if (dashboardForm != null)
            {
                dashboardForm.Show();
                dashboardForm.Activate();
            }

            Close();
        }

        private void flowFavorites_Paint(object sender, PaintEventArgs e)
        {

        }

        private void FavoritesForm_Load(object sender, EventArgs e)
        {
            List<FavoriteRecord> favoriteItems = currentUserId == 0
                ? new List<FavoriteRecord>()
                : CafeteriaDatabase.GetFavorites(currentUserId);

            if (favoriteItems.Count == 0)
            {
                favoriteCardPanel.Visible = false;
                favoriteDescriptionLabel.Text = "Choose a menu item from the catalog to add it here.";
                favoriteDescriptionLabel.Visible = true;
                flowFavorites.Controls.Add(favoriteDescriptionLabel);
                return;
            }

            favoriteNameLabel.Text = favoriteItems[0].Name;
            favoriteDescriptionLabel.Text = $"{favoriteItems[0].Category} • ₱{favoriteItems[0].Price:0.00}";

            for (int i = 1; i < favoriteItems.Count; i++)
            {
                flowFavorites.Controls.Add(CreateFavoriteCard(favoriteItems[i]));
            }
        }

        private Panel CreateFavoriteCard(FavoriteRecord favorite)
        {
            var card = new Panel
            {
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(12),
                Size = new Size(320, 150)
            };

            card.Controls.Add(new Label
            {
                Text = favorite.Name,
                Location = new Point(20, 32),
                Size = new Size(245, 40),
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(55, 35, 25)
            });
            card.Controls.Add(new Label
            {
                Text = "♥",
                Location = new Point(270, 18),
                AutoSize = true,
                ForeColor = Color.Maroon,
                Font = new Font("Segoe UI", 18, FontStyle.Bold)
            });
            card.Controls.Add(new Label
            {
                Text = $"{favorite.Category} • ₱{favorite.Price:0.00}",
                Location = new Point(20, 82),
                AutoSize = true,
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.DimGray
            });

            return card;
        }

        private void navigationPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void flowFavorites_Paint_1(object sender, PaintEventArgs e)
        {

        }
    }
}
