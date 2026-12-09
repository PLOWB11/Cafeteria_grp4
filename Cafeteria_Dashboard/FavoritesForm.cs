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
            LoadFavorites();
        }

        private void LoadFavorites()
        {
            flowFavorites.Controls.Clear();

            List<FavoriteRecord> favoriteItems = currentUserId == 0
                ? new List<FavoriteRecord>()
                : CafeteriaDatabase.GetFavorites(currentUserId);

            if (favoriteItems.Count == 0)
            {
                flowFavorites.Controls.Add(new Label
                {
                    AutoSize = true,
                    Font = new Font("Segoe UI", 12F),
                    ForeColor = Color.DimGray,
                    Margin = new Padding(12),
                    Text = "Choose a menu item from the catalog to add it here."
                });
                return;
            }

            foreach (FavoriteRecord favorite in favoriteItems)
            {
                flowFavorites.Controls.Add(CreateFavoriteCard(favorite));
            }
        }

        private Panel CreateFavoriteCard(FavoriteRecord favorite)
        {
            var card = new Panel
            {
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(12),
                Size = new Size(320, 180)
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

            var unfavoriteButton = new Button
            {
                Text = "Unfavorite",
                Location = new Point(20, 125),
                Size = new Size(120, 32),
                BackColor = Color.Maroon,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Tag = favorite.FoodId
            };
            unfavoriteButton.Click += UnfavoriteButton_Click;
            card.Controls.Add(unfavoriteButton);

            return card;
        }

        private void UnfavoriteButton_Click(object? sender, EventArgs e)
        {
            if (sender is not Button button || button.Tag is not int foodId)
            {
                return;
            }

            try
            {
                CafeteriaDatabase.RemoveFavorite(currentUserId, foodId);
                LoadFavorites();
            }
            catch (Exception exception)
            {
                MessageBox.Show(
                    this,
                    $"The favorite could not be removed.\n\n{exception.Message}",
                    "Unable to remove favorite",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void navigationPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void flowFavorites_Paint_1(object sender, PaintEventArgs e)
        {

        }
    }
}
