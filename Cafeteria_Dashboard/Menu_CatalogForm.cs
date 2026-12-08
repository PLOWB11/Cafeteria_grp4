
using System;
using System.Drawing;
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

        // =========================================
        // CREATE FOOD CARD
        // =========================================

        private void CreateFoodCard(
            int foodId,
            string foodName,
            decimal price,
            string category,
            Image foodImage)
        {
            Panel card = new Panel();

            card.Width = 230;
            card.Height = 300;
            card.Margin = new Padding(10);
            card.BackColor = Color.White;
            card.BorderStyle = BorderStyle.FixedSingle;

            PictureBox picture = new PictureBox();

            picture.Width = 210;
            picture.Height = 165;
            picture.Location = new Point(10, 10);
            picture.SizeMode = PictureBoxSizeMode.Zoom;
            picture.Image = foodImage;

            Label name = new Label();

            name.Text = foodName;
            name.Location = new Point(10, 185);
            name.Font = new Font("Arial", 12, FontStyle.Bold);
            name.AutoSize = true;

            Label foodPrice = new Label();

            foodPrice.Text = "₱" + price.ToString("0.00");
            foodPrice.Location = new Point(10, 215);
            foodPrice.Font = new Font("Arial", 11);
            foodPrice.AutoSize = true;

            Button btnDetails = new Button();

            btnDetails.Text = "View Details";
            btnDetails.Location = new Point(10, 250);
            btnDetails.Size = new Size(210, 35);
            btnDetails.BackColor = Color.Maroon;
            btnDetails.ForeColor = Color.White;
            btnDetails.FlatStyle = FlatStyle.Flat;

            btnDetails.Click += (sender, e) =>
            {
                MessageBox.Show(
                    "Food ID: " + foodId +
                    "\nFood Name: " + foodName +
                    "\nPrice: ₱" + price.ToString("0.00") +
                    "\nCategory: " + category,
                    "Food Details"
                );
            };

            card.Controls.Add(picture);
            card.Controls.Add(name);
            card.Controls.Add(foodPrice);
            card.Controls.Add(btnDetails);

            flowMenuCatalog.Controls.Add(card);
        }

       

        private void LoadSampleFoods()
        {
            flowMenuCatalog.Controls.Clear();

            // BREAKFAST
            CreateFoodCard(1, "Pancakes", 120,
                "Breakfast", LoadFoodImage("pancakes.jpg"));

            CreateFoodCard(2, "Ham and Egg", 100,
                "Breakfast", LoadFoodImage("ham.jpg"));

            // LUNCH
            CreateFoodCard(3, "Chicken Adobo", 150,
                "Lunch", LoadFoodImage("adobo.jpg"));

            CreateFoodCard(4, "Beef Steak", 180,
                "Lunch", LoadFoodImage("beef.jpg"));

            // DINNER
            CreateFoodCard(5, "Grilled Fish", 160,
                "Dinner", LoadFoodImage("fish.jpg"));

            // SNACKS AND APPETIZERS
            CreateFoodCard(6, "French Fries", 70,
                "Snacks & Appetizers", LoadFoodImage("fries.jpg"));

            CreateFoodCard(7, "Lumpia", 80,
                "Snacks & Appetizers", LoadFoodImage("lumpia.jpg"));

            // DESSERTS
            CreateFoodCard(8, "Chocolate Cake", 90,
                "Desserts", LoadFoodImage("cake.jpg"));

            // BEVERAGES
            CreateFoodCard(9, "Iced Tea", 45,
                "Beverages", LoadFoodImage("tea.jpg"));
        }

       

        private Image LoadFoodImage(string fileName)
        {
            string imagePath = System.IO.Path.Combine(
                Application.StartupPath,
                "Images",
                fileName
            );

            if (System.IO.File.Exists(imagePath))
            {
                using (Image original = Image.FromFile(imagePath))
                {
                    return new Bitmap(original);
                }
            }

            // Show placeholder if image is missing
            Bitmap placeholder = new Bitmap(210, 165);

            using (Graphics g = Graphics.FromImage(placeholder))
            {
                g.Clear(Color.LightGray);

                using (Font font = new Font("Arial", 11))
                using (Brush brush = new SolidBrush(Color.Black))
                {
                    g.DrawString("Image not found", font, brush, 35, 70);
                }
            }

            return placeholder;
        }

        // =========================================
        // FILTER FOOD BY CATEGORY
        // =========================================

        private void FilterCategory(string category)
        {
            flowMenuCatalog.Controls.Clear();

            
            LoadSampleFoods();

            foreach (Control control in flowMenuCatalog.Controls)
            {
                Panel card = control as Panel;

                if (card != null)
                {
                    string foodCategory = "";

                    foreach (Control item in card.Controls)
                    {
                        // Category is stored in the card's Tag
                        foodCategory = card.Tag?.ToString() ?? "";
                    }

                    card.Visible =
                        category == "All" ||
                        foodCategory == category;
                }
            }
        }

        // =========================================
        // FORM LOAD
        // =========================================

        private void Menu_CatalogForm_Load(object sender, EventArgs e)
        {
            LoadSampleFoods();
        }

        // =========================================
        // CATEGORY BUTTON EVENTS
        // =========================================

        private void btnAll_Click(object sender, EventArgs e)
        {
            LoadSampleFoods();
        }

        private void btnBreakfast_Click(object sender, EventArgs e)
        {
            FilterCategory("Breakfast");
        }

        private void btnLunch_Click(object sender, EventArgs e)
        {
            FilterCategory("Lunch");
        }

        private void btnDinner_Click(object sender, EventArgs e)
        {
            FilterCategory("Dinner");
        }

        private void btnSnacksAppetizers_Click(object sender, EventArgs e)
        {
            FilterCategory("Snacks & Appetizers");
        }

        private void btnDesserts_Click(object sender, EventArgs e)
        {
            FilterCategory("Desserts");
        }
            var imagePath = Path.Combine(AppContext.BaseDirectory, "images", category, fileName);
            using var imageStream = File.OpenRead(imagePath);
            using var sourceImage = Image.FromStream(imageStream);
            var cardImage = new Bitmap(sourceImage.Width, sourceImage.Height);

        private void btnBeverages_Click(object sender, EventArgs e)
        {
            FilterCategory("Beverages");
        }

        // =========================================
        // WINDOW EVENTS
        // =========================================

        private void Minimizedlbl3_Click(object sender, EventArgs e)
        {
            ReturnToDashboard();
        }

        private void ReturnToDashboard()
        {
            if (this.WindowState == FormWindowState.Maximized)
                this.WindowState = FormWindowState.Normal;
            else
                this.WindowState = FormWindowState.Maximized;
            }
        }

        private void Closelbl3_Click(object sender, EventArgs e)
        {
            WindowControlActions.ExitApplication();
        }

        private void greet_Click(object sender, EventArgs e)
        {
        }
    }
}
