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
            CapsuleButtonStyle.Apply(Backbtn, Color.Black);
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

            card.Width = 300;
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
            picture.Cursor = Cursors.Hand;
            picture.AccessibleName = $"View reviews for {foodName}";
            ToolTip reviewsToolTip = new();
            reviewsToolTip.SetToolTip(picture, "Click to view reviews and comments");
            picture.Click += (sender, e) => ShowFoodReviews(
                new FoodRecord(foodId, foodName, price, category, description, imagePath));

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
            btnDetails.Size = new Size(95, 35);
            btnDetails.BackColor = Color.Maroon;
            btnDetails.ForeColor = Color.White;
            btnDetails.FlatStyle = FlatStyle.Flat;
            CapsuleButtonStyle.Apply(btnDetails, Color.Black);

            btnDetails.Click += (sender, e) =>
            {
                ShowFoodDetails(
                    new FoodRecord(foodId, foodName, price, category, description, imagePath),
                    foodImage);
            };

            bool isFavorite = dashboardForm != null
                && CafeteriaDatabase.IsFavorite(dashboardForm.CurrentCustomerId, foodId);

            Button btnFavorite = new Button
            {
                Text = isFavorite ? "Unfavorite" : "Add to favorite",
                Location = new Point(110, 250),
                Size = new Size(140, 35),
                BackColor = Color.Maroon,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };
            CapsuleButtonStyle.Apply(btnFavorite, Color.Black);

            Label heartButton = new Label
            {
                Text = isFavorite ? "♥" : "♡",
                Location = new Point(255, 250),
                Size = new Size(38, 35),
                BackColor = Color.White,
                ForeColor = isFavorite ? Color.Red : Color.Gray,
                Font = new Font("Segoe UI Symbol", 20F, FontStyle.Regular),
                Padding = new Padding(0),
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand
            };
            ToolTip favoriteToolTip = new();
            favoriteToolTip.SetToolTip(btnFavorite, "Add or remove this food from favorites");
            favoriteToolTip.SetToolTip(heartButton, "Colored heart means favorite");

            void SetFavoriteState(bool value)
            {
                isFavorite = value;
                btnFavorite.Text = value ? "Unfavorite" : "Add to favorite";
                heartButton.Text = value ? "♥" : "♡";
                heartButton.ForeColor = value ? Color.Red : Color.Gray;
            }

            void ToggleFavorite()
            {
                if (dashboardForm == null)
                {
                    MessageBox.Show("Open the catalog from the dashboard to manage favorites.", "Favorites");
                    return;
                }

                try
                {
                    if (isFavorite)
                    {
                        CafeteriaDatabase.RemoveFavorite(dashboardForm.CurrentCustomerId, foodId);
                    }
                    else
                    {
                        CafeteriaDatabase.AddFavorite(dashboardForm.CurrentCustomerId, foodId);
                    }

                    SetFavoriteState(!isFavorite);
                }
                catch (Exception exception)
                {
                    MessageBox.Show(
                        this,
                        $"The favorite could not be updated.\n\n{exception.Message}",
                        "Favorites",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }

            btnFavorite.Click += (_, _) => ToggleFavorite();
            heartButton.Click += (_, _) => ToggleFavorite();

            card.Controls.Add(heartButton);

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

            if (dashboardForm == null || dashboardForm.CurrentCustomerId == 0)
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
                FoodRecord food = selectedFood;
                int customerId = dashboardForm.CurrentCustomerId;
                CafeteriaDatabase.AddCartItem(customerId, food.FoodId);

                bool imageStored = MongoFoodImageStorage.TryStoreSelectedFoodImage(
                    customerId,
                    dashboardForm.CurrentCustomerName,
                    food,
                    out string? mongoError);

                RefreshCartButton();
                addtocart.Visible = false;
                if (imageStored)
                {
                    MessageBox.Show(
                        this,
                        $"{food.Name} was added to your cart and its image was saved to MongoDB Atlas.",
                        "Added to Cart",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    // Adding to the SQL cart and uploading the optional GridFS image are
                    // separate operations. Do not make a missing environment variable
                    // look like a successful MongoDB save.
                    MessageBox.Show(
                        this,
                        $"{food.Name} was added to your cart, but its image was not saved to MongoDB Atlas.\n\n{mongoError}",
                        "MongoDB image upload warning",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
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
            int itemCount = dashboardForm == null || dashboardForm.CurrentCustomerId == 0
                ? 0
                : CafeteriaDatabase.GetCart(dashboardForm.CurrentCustomerId).Sum(item => item.Quantity);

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

        private void ShowFoodReviews(FoodRecord food)
        {
            using Form reviewsForm = new()
            {
                Text = $"Reviews - {food.Name}",
                StartPosition = FormStartPosition.CenterParent,
                Size = new Size(600, 500),
                MinimumSize = new Size(500, 400),
                BackColor = Color.White
            };

            Label heading = new()
            {
                Text = $"{food.Name} reviews",
                Dock = DockStyle.Top,
                Height = 45,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.Maroon,
                Padding = new Padding(12, 10, 0, 0)
            };

            FlowLayoutPanel reviewList = new()
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                Padding = new Padding(12),
                BackColor = Color.WhiteSmoke
            };

            TextBox commentBox = new()
            {
                Multiline = true,
                MaxLength = 1000,
                ScrollBars = ScrollBars.Vertical,
                Dock = DockStyle.Fill,
                Height = 70,
                PlaceholderText = "Write a comment about this food..."
            };

            Button postButton = new()
            {
                Text = "Post comment",
                Width = 125,
                Height = 35,
                BackColor = Color.Maroon,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Dock = DockStyle.Right
            };

            Panel commentPanel = new()
            {
                Dock = DockStyle.Bottom,
                Height = 105,
                Padding = new Padding(12)
            };
            commentPanel.Controls.Add(commentBox);
            commentPanel.Controls.Add(postButton);

            string? editingReviewId = null;

            void LoadReviews()
            {
                try
                {
                    reviewList.Controls.Clear();
                    List<FoodReviewRecord> reviews;
                    if (!MongoFoodReviewStorage.TryGetFoodReviews(
                        food.FoodId,
                        out reviews,
                        out _))
                    {
                        reviews = CafeteriaDatabase.GetFoodReviews(food.FoodId);
                    }

                    if (reviews.Count == 0)
                    {
                        reviewList.Controls.Add(new Label
                        {
                            Text = "No reviews yet. Be the first to comment!",
                            AutoSize = true,
                            Font = new Font("Segoe UI", 10),
                            Padding = new Padding(4)
                        });
                        return;
                    }

                    foreach (FoodReviewRecord review in reviews)
                    {
                        Panel reviewPanel = new()
                        {
                            Width = 530,
                            BackColor = Color.White,
                            BorderStyle = BorderStyle.FixedSingle,
                            Margin = new Padding(0, 0, 0, 8)
                        };

                        Label reviewLabel = new()
                        {
                            Text = $"{review.CustomerName}  •  {review.CreatedAt.ToLocalTime():MMM d, yyyy h:mm tt}\r\n{review.Comment}",
                            AutoSize = false,
                            Width = 510,
                            Padding = new Padding(8),
                            Dock = DockStyle.Top
                        };
                        reviewLabel.Height = reviewLabel.GetPreferredSize(new Size(reviewLabel.Width, 0)).Height;
                        reviewPanel.Height = reviewLabel.Height;
                        reviewPanel.Controls.Add(reviewLabel);

                        bool isCurrentCustomer = dashboardForm?.CurrentCustomerId == review.CustomerId;
                        if (isCurrentCustomer && !string.IsNullOrWhiteSpace(review.ReviewId))
                        {
                            FlowLayoutPanel actions = new()
                            {
                                AutoSize = false,
                                Width = reviewPanel.Width,
                                Height = 44,
                                FlowDirection = FlowDirection.LeftToRight,
                                Dock = DockStyle.Bottom,
                                Padding = new Padding(8, 0, 8, 8)
                            };

                            Button editButton = new()
                            {
                                Text = "Edit",
                                AutoSize = true,
                                BackColor = Color.Maroon,
                                ForeColor = Color.White,
                                FlatStyle = FlatStyle.Flat
                            };
                            editButton.Click += (_, _) =>
                            {
                                editingReviewId = review.ReviewId;
                                commentBox.Text = review.Comment;
                                commentBox.Focus();
                                postButton.Text = "Save review";
                            };

                            Button deleteButton = new()
                            {
                                Text = "Delete",
                                AutoSize = true,
                                BackColor = Color.DimGray,
                                ForeColor = Color.White,
                                FlatStyle = FlatStyle.Flat
                            };
                            deleteButton.Click += (_, _) =>
                            {
                                if (MessageBox.Show(
                                    reviewsForm,
                                    "Remove this food review?",
                                    "Delete review",
                                    MessageBoxButtons.YesNo,
                                    MessageBoxIcon.Question) != DialogResult.Yes)
                                {
                                    return;
                                }

                                if (MongoFoodReviewStorage.TryDeleteFoodReview(
                                    review.ReviewId!,
                                    dashboardForm!.CurrentCustomerId,
                                    out string? deleteError))
                                {
                                    if (editingReviewId == review.ReviewId)
                                    {
                                        editingReviewId = null;
                                        commentBox.Clear();
                                        postButton.Text = "Post comment";
                                    }
                                    LoadReviews();
                                }
                                else
                                {
                                    MessageBox.Show(
                                        reviewsForm,
                                        $"The review could not be removed.\r\n{deleteError}",
                                        "Food review",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Error);
                                }
                            };

                            actions.Controls.Add(editButton);
                            actions.Controls.Add(deleteButton);
                            reviewPanel.Controls.Add(actions);
                            reviewPanel.Height += actions.Height;
                        }

                        reviewList.Controls.Add(reviewPanel);
                    }
                }
                catch (Exception exception)
                {
                    reviewList.Controls.Add(new Label
                    {
                        Text = $"Reviews could not be loaded.\r\n{exception.Message}",
                        AutoSize = true,
                        MaximumSize = new Size(520, 0),
                        ForeColor = Color.Maroon,
                        BorderStyle = BorderStyle.FixedSingle,
                        Padding = new Padding(8),
                        Margin = new Padding(0, 0, 0, 8)
                    });
                }
            }

            postButton.Click += (sender, e) =>
            {
                string comment = commentBox.Text.Trim();
                if (string.IsNullOrWhiteSpace(comment))
                {
                    MessageBox.Show("Please enter a comment first.", "Food review", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    commentBox.Focus();
                    return;
                }

                if (dashboardForm == null || dashboardForm.CurrentCustomerId == 0)
                {
                    MessageBox.Show("Open the catalog from the dashboard to post a comment.", "Food review", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                try
                {
                    bool storedInMongo;
                    string? mongoError;
                    if (string.IsNullOrWhiteSpace(editingReviewId))
                    {
                        storedInMongo = MongoFoodReviewStorage.TryAddFoodReview(
                            dashboardForm.CurrentCustomerId,
                            dashboardForm.CurrentCustomerName,
                            food,
                            comment,
                            out mongoError);
                    }
                    else
                    {
                        storedInMongo = MongoFoodReviewStorage.TryUpdateFoodReview(
                            editingReviewId,
                            dashboardForm.CurrentCustomerId,
                            comment,
                            out mongoError);
                    }

                    if (!storedInMongo)
                    {
                        MessageBox.Show(
                            $"The comment was not saved. MongoDB Atlas must be available to save food reviews.\r\n\r\n{mongoError}",
                            "MongoDB Atlas unavailable",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                        return;
                    }

                    commentBox.Clear();
                    editingReviewId = null;
                    postButton.Text = "Post comment";
                    LoadReviews();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"The comment could not be posted.\r\n{ex.Message}", "Food review", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            reviewsForm.Controls.Add(reviewList);
            reviewsForm.Controls.Add(commentPanel);
            reviewsForm.Controls.Add(heading);
            LoadReviews();
            reviewsForm.ShowDialog(this);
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

        private void Dashboardpanel_leftside_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
