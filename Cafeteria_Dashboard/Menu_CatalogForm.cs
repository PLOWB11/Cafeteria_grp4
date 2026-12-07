using System;
using System.ComponentModel;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;

namespace Cafeteria_Dashboard
{
    public partial class Menu_CatalogForm : Form
    {
        private readonly dashboard? dashboardForm;
        private readonly List<Image> menuImages = new();

        public Menu_CatalogForm() : this(null)
        {
        }

        public Menu_CatalogForm(dashboard? dashboardForm)
        {
            InitializeComponent();
            this.dashboardForm = dashboardForm;
            WindowState = FormWindowState.Maximized;

            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                LoadMenuImages();
            }
        }

        private void LoadMenuImages()
        {
            SetMenuImage(chickenAdoboButton, "breakfast", "bacon and eggs.jpg", "Bacon and Eggs", "Add to Favorites  ♥");
            SetMenuImage(beefTapaButton, "breakfast", "bagels.jpg", "Bagels", "Add to Favorites  ♥");
            SetMenuImage(pancitCantonButton, "lunch foods", "chicken sandwich.jpg", "Chicken Sandwich", "Add to Favorites  ♥");
            SetMenuImage(chickenSandwichButton, "dinner foods", "roasted chicken.jpg", "Roasted Chicken", "Add to Favorites  ♥");
            SetMenuImage(gardenSaladButton, "snacks and appetizers", "chicken wings.jpg", "Chicken Wings", "Add to Favorites  ♥");
            SetMenuImage(icedCoffeeButton, "dessert", "brownies.jpg", "Brownies", "Add to Favorites  ♥");

            FormClosed += (_, _) =>
            {
                foreach (var image in menuImages)
                {
                    image.Dispose();
                }
            };
        }

        private void SetMenuImage(Button button, string category, string fileName, string menuName, string actionText)
        {
            var imagePath = Path.Combine(AppContext.BaseDirectory, "images", category, fileName);
            using var imageStream = File.OpenRead(imagePath);
            using var sourceImage = Image.FromStream(imageStream);
            var cardImage = new Bitmap(sourceImage.Width, sourceImage.Height);

            using (var graphics = Graphics.FromImage(cardImage))
            using (var imageAttributes = new ImageAttributes())
            {
                var darkening = new ColorMatrix
                {
                    Matrix00 = 0.58f,
                    Matrix11 = 0.58f,
                    Matrix22 = 0.58f,
                    Matrix33 = 1f,
                    Matrix44 = 1f
                };
                imageAttributes.SetColorMatrix(darkening);
                graphics.DrawImage(
                    sourceImage,
                    new Rectangle(0, 0, cardImage.Width, cardImage.Height),
                    0,
                    0,
                    sourceImage.Width,
                    sourceImage.Height,
                    GraphicsUnit.Pixel,
                    imageAttributes);
            }

            menuImages.Add(cardImage);
            button.BackgroundImage = cardImage;
            button.BackgroundImageLayout = ImageLayout.Zoom;
            button.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            button.ForeColor = Color.White;
            button.Text = $"{menuName}\r\n{actionText}";
            button.TextAlign = ContentAlignment.BottomCenter;
            button.Tag = menuName;
        }

        private void menuItemButton_Click(object sender, EventArgs e)
        {
            if (sender is Button { Tag: string menuName })
            {
                var favoritesForm = new FavoritesForm(dashboardForm, menuName);
                favoritesForm.Show();
                Close();
            }
        }

        private void backButton_Click(object sender, EventArgs e)
        {
            ReturnToDashboard();
        }

        private void ReturnToDashboard()
        {
            if (dashboardForm != null)
            {
                dashboardForm.Show();
                dashboardForm.Activate();
            }

            Close();
        }

        private void Menu_CatalogForm_Load(object sender, EventArgs e)
        {

        }

        private void Minimizedlbl3_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void Maximizedlbl3_Click(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Maximized)
            {
                this.WindowState = FormWindowState.Normal;

            }
            else
            {
                this.WindowState = FormWindowState.Maximized;

            }
        }

        private void Closelbl3_Click(object sender, EventArgs e)
        {
            ReturnToDashboard();
        }
    }
}
