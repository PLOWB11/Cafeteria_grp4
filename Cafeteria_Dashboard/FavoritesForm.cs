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
        private readonly int currentCustomerId;

        public FavoritesForm() : this(null)
        {
        }

        public FavoritesForm(dashboard? dashboardForm, string? selectedMenuItem = null)
        {
            InitializeComponent();
            CapsuleButtonStyle.Apply(backButton);
            this.dashboardForm = dashboardForm;
            currentCustomerId = dashboardForm?.CurrentCustomerId ?? 0;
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

            List<FavoriteRecord> favoriteItems = currentCustomerId == 0
                ? new List<FavoriteRecord>()
                : CafeteriaDatabase.GetFavorites(currentCustomerId);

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
                Size = new Size(320, 250)
            };

            PictureBox foodImage = new()
            {
                Location = new Point(20, 20),
                Size = new Size(105, 105),
                SizeMode = PictureBoxSizeMode.Zoom,
                Image = LoadFoodImage(favorite.ImagePath)
            };
            card.Disposed += (_, _) => foodImage.Image?.Dispose();
            card.Controls.Add(foodImage);

            card.Controls.Add(new Label
            {
                Text = favorite.Name,
                Location = new Point(140, 38),
                Size = new Size(150, 55),
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(55, 35, 25)
            });

            Button unfavoriteButton = new()
            {
                Text = "Unfavorite",
                Location = new Point(20, 145),
                Size = new Size(120, 34),
                BackColor = Color.Maroon,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Tag = favorite.FoodId
            };
            unfavoriteButton.FlatAppearance.BorderSize = 0;
            unfavoriteButton.Click += UnfavoriteButton_Click;
            card.Controls.Add(unfavoriteButton);

            card.Controls.Add(new Label
            {
                Text = $"{favorite.Category} • ₱{favorite.Price:0.00}",
                Location = new Point(140, 100),
                AutoSize = true,
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.DimGray
            });

            return card;
        }

        private static Image LoadFoodImage(string relativePath)
        {
            string imagePath = Path.Combine(
                Application.StartupPath,
                relativePath.Replace('/', Path.DirectorySeparatorChar));

            if (File.Exists(imagePath))
            {
                using Image original = Image.FromFile(imagePath);
                return new Bitmap(original);
            }

            Bitmap placeholder = new(105, 105);
            using Graphics graphics = Graphics.FromImage(placeholder);
            graphics.Clear(Color.LightGray);
            graphics.DrawString("Image not found", SystemFonts.DefaultFont, Brushes.Black, 5, 42);
            return placeholder;
        }

        private void UnfavoriteButton_Click(object? sender, EventArgs e)
        {
            if (sender is not Button button || button.Tag is not int foodId)
            {
                return;
            }

            try
            {
                CafeteriaDatabase.RemoveFavorite(currentCustomerId, foodId);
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
