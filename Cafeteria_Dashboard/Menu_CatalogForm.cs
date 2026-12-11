
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Cafeteria_Dashboard.Database;

namespace Cafeteria_Dashboard
{
    public partial class Menu_CatalogForm : Form
    {//ghfghfg
        private readonly dashboard? dashboardForm;
        private string? selectedCategory;
        private FoodRecord? selectedFood;

        public Menu_CatalogForm() : this(null)
        {
        }

        public Menu_CatalogForm(dashboard? dashboardForm)
        {
            InitializeComponent();
            FormDragHelper.EnableDrag(this, panel2);
            this.dashboardForm = dashboardForm;

            picturebox_pic.SizeMode = PictureBoxSizeMode.Zoom;
            label1.ForeColor = Color.White;
            Fooddescription.ForeColor = Color.White;
            Ingredients.ForeColor = Color.White;
            Nutritional_Information.ForeColor = Color.White;

            picturebox_pic.Visible = false;
            label1.Visible = false;
            Price.Visible = false;
            Fooddescription.Visible = false;
            Ingredients.Visible = false;
            Nutritional_Information.Visible = false;

            // Window settings
            WindowState = FormWindowState.Maximized;

            // Category button events
            btnAll.Click += btnAll_Click;
            btnBreakfast.Click += btnBreakfast_Click;
            btnLunch.Click += btnLunch_Click;
            btnDinner.Click += btnDinner_Click;
            btnSnacksAppetizers.Click += btnSnacksAppetizers_Click;
            btnDesserts.Click += btnDesserts_Click;
            btnBeverages.Click += btnBeverages_Click;

            // Window control events
            //  Close_lbl.Click += Close_lbl_Click;
            //Minimized_lbl.Click += Minimized_lbl_Click;
            // Maximized_lbl.Click += Maximized_lbl_Click;

            addtocart.Enabled = false;
            addtocart.Visible = false;
            addtocart.Click += AddToCart_Click;

            Go_to_Cart.Visible = false;
            Go_to_Cart.Click += GoToCart_Click;

            // Search event
            SearchbarTxtbox.TextChanged += SearchbarTxtbox_TextChanged;
        }

        // =========================================
        // CREATE FOOD CARD
        // =========================================

        private void CreateFoodCard(
            int foodId,
            string foodName,
            decimal price,
            string category,
            string description,
            string imagePath,
            Image foodImage)
        {
            Panel card = new Panel();

            card.Width = 230;
            card.Height = 335;
            card.Margin = new Padding(10);
            card.BackColor = Color.White;
            card.BorderStyle = BorderStyle.FixedSingle;

            // Store category for filtering
            card.Tag = category;

            PictureBox picture = new PictureBox();

            picture.Width = 210;
            picture.Height = 165;
            picture.Location = new Point(10, 10);
            picture.SizeMode = PictureBoxSizeMode.Zoom;
            picture.Image = foodImage;

            // Dispose image when card is removed
            card.Disposed += (s, e) =>
            {
                picture.Image?.Dispose();
            };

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
            btnDetails.Size = new Size(100, 35);
            btnDetails.BackColor = Color.Maroon;
            btnDetails.ForeColor = Color.White;
            btnDetails.FlatStyle = FlatStyle.Flat;

            btnDetails.Click += (sender, e) =>
            {
                ShowFoodDetails(
                    new FoodRecord(foodId, foodName, price, category, description, imagePath),
                    foodImage);
            };

            Button btnFavorite = new Button
            {
                Text = "Favorite",
                Location = new Point(120, 250),
                Size = new Size(100, 35),
                BackColor = Color.Maroon,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            btnFavorite.Click += (sender, e) =>
            {
                if (dashboardForm == null)
                {
                    MessageBox.Show("Open the catalog from the dashboard to save favorites.", "Favorites");
                    return;
                }

                CafeteriaDatabase.AddFavorite(dashboardForm.CurrentUserId, foodId);
                MessageBox.Show($"{foodName} was added to your favorites.", "Favorites");
            };

            card.Controls.Add(picture);
            card.Controls.Add(name);
            card.Controls.Add(foodPrice);
            card.Controls.Add(btnDetails);
            card.Controls.Add(btnFavorite);

            flowMenuCatalog.Controls.Add(card);
        }

        // =========================================
        // LOAD FOOD IMAGE
        // =========================================

        private Image LoadFoodImage(string relativePath)
        {
            string imagePath = Path.Combine(
                Application.StartupPath,
                relativePath.Replace('/', Path.DirectorySeparatorChar));

            if (File.Exists(imagePath))
            {
                using (Image original = Image.FromFile(imagePath))
                {
                    return new Bitmap(original);
                }
            }

            // Placeholder if image is missing
            Bitmap placeholder = new Bitmap(210, 165);

            using (Graphics g = Graphics.FromImage(placeholder))
            {
                g.Clear(Color.LightGray);

                using (Font font = new Font("Arial", 11))
                using (Brush brush = new SolidBrush(Color.Black))
                {
                    g.DrawString(
                        "Image not found",
                        font,
                        brush,
                        35,
                        70
                    );
                }
            }

            return placeholder;
        }

        // =========================================
        // CLEAR FOOD CARDS
        // =========================================

        private void ClearFoodCards()
        {
            while (flowMenuCatalog.Controls.Count > 0)
            {
                Control control = flowMenuCatalog.Controls[0];

                flowMenuCatalog.Controls.Remove(control);
                control.Dispose();
            }
        }

        // =========================================
        // LOAD SAMPLE FOODS
        // =========================================

        private void LoadFoods(string? category = null, string? searchText = null)
        {
            ClearFoodCards();

            foreach (FoodRecord food in CafeteriaDatabase.GetFoods(category, searchText))
            {
                CreateFoodCard(
                    food.FoodId,
                    food.Name,
                    food.Price,
                    food.Category,
                    food.Description,
                    food.ImagePath,
                    LoadFoodImage(food.ImagePath));
            }
        }

        private void ShowFoodDetails(FoodRecord food, Image foodImage)
        {
            Image? previousImage = picturebox_pic.Image;
            picturebox_pic.Image = new Bitmap(foodImage);
            previousImage?.Dispose();
            selectedFood = food;
            addtocart.Enabled = true;
            addtocart.Visible = true;

            (string descriptionText, string ingredientsText, string nutritionText) =
                DinnerSuggestionForm.GetFoodDetails(food.Name);

            label1.Text = food.Name;
            Price.Text = $"Price: ₱{food.Price:0.00}";
            Fooddescription.Text = $"Food Description:\n{descriptionText}";
            Ingredients.Text = $"Ingredients:\n{ingredientsText}";
            Nutritional_Information.Text = $"Nutritional Information:\n{nutritionText}";

            picturebox_pic.Visible = true;
            label1.Visible = true;
            Price.Visible = true;
            Fooddescription.Visible = true;
            Ingredients.Visible = true;
            Nutritional_Information.Visible = true;

            label1.BringToFront();
            Price.BringToFront();
            Fooddescription.BringToFront();
            Ingredients.BringToFront();
            Nutritional_Information.BringToFront();
        }

        private void AddToCart_Click(object? sender, EventArgs e)
        {
            if (selectedFood == null)
            {
                return;
            }

            if (dashboardForm == null || dashboardForm.CurrentUserId == 0)
            {
                MessageBox.Show(
                    this,
                    "Open the catalog from a signed-in dashboard to save items to your cart.",
                    "Cart unavailable",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                CafeteriaDatabase.AddCartItem(dashboardForm.CurrentUserId, selectedFood.FoodId);
                RefreshCartButton();
                addtocart.Visible = false;
                MessageBox.Show(
                    this,
                    $"{selectedFood.Name} was added to your cart.",
                    "Added to Cart",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception exception)
            {
                MessageBox.Show(
                    this,
                    $"The item could not be saved to your cart.\n\n{exception.Message}",
                    "Unable to add to cart",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void RefreshCartButton()
        {
            int itemCount = dashboardForm == null || dashboardForm.CurrentUserId == 0
                ? 0
                : CafeteriaDatabase.GetCart(dashboardForm.CurrentUserId).Sum(item => item.Quantity);

            Go_to_Cart.Text = $"Go to Cart ({itemCount})";
            Go_to_Cart.Visible = itemCount > 0;
        }

        private void GoToCart_Click(object? sender, EventArgs e)
        {
            MyCart cartForm = new(this, dashboardForm);
            cartForm.Show();
            Hide();
        }

        // =========================================
        // FILTER FOOD BY CATEGORY
        // =========================================

        private void FilterCategory(string category)
        {
            selectedCategory = category == "All" ? null : category;
            LoadFoods(selectedCategory, SearchbarTxtbox.Text.Trim());
        }

        // =========================================
        // FORM LOAD
        // =========================================

        private void Menu_CatalogForm_Load(object sender, EventArgs e)
        {
            LoadFoods();
            RefreshCartButton();
        }

        // =========================================
        // CATEGORY BUTTON EVENTS
        // =========================================

        private void btnAll_Click(object sender, EventArgs e)
        {
            FilterCategory("All");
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

        private void btnBeverages_Click(object sender, EventArgs e)
        {
            FilterCategory("Beverages");
        }

        // =========================================
        // SEARCH FOOD
        // =========================================

        private void SearchbarTxtbox_TextChanged(object sender, EventArgs e)
        {
            LoadFoods(selectedCategory, SearchbarTxtbox.Text.Trim());
        }

        // =========================================
        // WINDOW EVENTS
        // =========================================

        private void Minimized_lbl_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
        }





        private void greet_Click(object sender, EventArgs e)
        {
        }

        private void Backbtn_Click(object sender, EventArgs e)
        {
            if (dashboardForm != null)
            {
                dashboardForm.Show();
                dashboardForm.Activate();
            }

            Close();
        }

        private void minimizedlbl_mcatalog_Click(object sender, EventArgs e)
        {
            WindowControlActions.Minimize(this);
        }

        private void maximizedlbl_mcatalog_Click(object sender, EventArgs e)
        {
            WindowControlActions.ToggleMaximize(this);
        }

        private void closelbl_mcatalog_Click(object sender, EventArgs e)
        {
            WindowControlActions.ExitApplication();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
