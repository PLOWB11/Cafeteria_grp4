
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Cafeteria_Dashboard
{
    public partial class Menu_CatalogForm : Form
    {//ghfghfg
        private readonly dashboard? dashboardForm;

        public Menu_CatalogForm() : this(null)
        {
        }

        public Menu_CatalogForm(dashboard? dashboardForm)
        {
            InitializeComponent();
            FormDragHelper.EnableDrag(this, panel2);
            this.dashboardForm = dashboardForm;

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
            Close_lbl.Click += Close_lbl_Click;
            Minimized_lbl.Click += Minimized_lbl_Click;
            Maximized_lbl.Click += Maximized_lbl_Click;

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
            Image foodImage)
        {
            Panel card = new Panel();

            card.Width = 230;
            card.Height = 300;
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

        // =========================================
        // LOAD FOOD IMAGE
        // =========================================

        private Image LoadFoodImage(string fileName)
        {
            string imagePath = Path.Combine(
                Application.StartupPath,
                "Images",
                fileName
            );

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

        private void LoadSampleFoods()
        {
            ClearFoodCards();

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

        // =========================================
        // FILTER FOOD BY CATEGORY
        // =========================================

        private void FilterCategory(string category)
        {
            LoadSampleFoods();

            foreach (Control control in flowMenuCatalog.Controls)
            {
                if (control is Panel card)
                {
                    string foodCategory = card.Tag?.ToString() ?? "";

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
            string searchText = SearchbarTxtbox.Text.Trim();

            foreach (Control control in flowMenuCatalog.Controls)
            {
                if (control is Panel card)
                {
                    Label foodName = null;

                    foreach (Control item in card.Controls)
                    {
                        if (item is Label label)
                        {
                            foodName = label;
                            break;
                        }
                    }

                    if (foodName != null)
                    {
                        card.Visible = foodName.Text.IndexOf(
                            searchText,
                            StringComparison.OrdinalIgnoreCase
                        ) >= 0;
                    }
                }
            }
        }

        // =========================================
        // WINDOW EVENTS
        // =========================================

        private void Minimized_lbl_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
        }

        private void Maximized_lbl_Click(object sender, EventArgs e)
        {
            if (WindowState == FormWindowState.Maximized)
            {
                WindowState = FormWindowState.Normal;
            }
            else
            {
                WindowState = FormWindowState.Maximized;
            }
        }

        private void Close_lbl_Click(object sender, EventArgs e)
        {
            Close();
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
    }
}
