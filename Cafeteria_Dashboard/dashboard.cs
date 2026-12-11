using Cafeteria_Dashboard.Database;

namespace Cafeteria_Dashboard
{
    public partial class dashboard : Form
    {
        private readonly ListBox searchResultsListBox = new();
        private List<FoodRecord> currentSearchResults = new();
        public int CurrentCustomerId { get; }
        public string CurrentCustomerName { get; }

        public dashboard(string customerName)
        {
            InitializeComponent();
            FormDragHelper.EnableDrag(this, panel2);

            greet.Text = "Welcome " + customerName + "!";
            CurrentCustomerName = customerName.Trim();
            CurrentCustomerId = CafeteriaDatabase.GetOrCreateCustomer(customerName);
            favorites_icon.Click += Favoritelbl_Click;
            menu_icon.Click += label2_Click_1;
            ds_icon.Click += DinnerSuggestionlbl_Click;
            cartlogo.Click += MyCartlbl_Click;

            searchResultsListBox.Location = new Point(panel3.Left, panel3.Bottom);
            searchResultsListBox.Size = new Size(panel3.Width, 180);
            searchResultsListBox.Font = new Font("Segoe UI", 11F);
            searchResultsListBox.Visible = false;
            searchResultsListBox.BringToFront();
            Controls.Add(searchResultsListBox);
            searchResultsListBox.MouseClick += SearchResultsListBox_MouseClick;
            SearchbarTxtbox.TextChanged += SearchbarTxtbox_TextChanged;

        }




        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {
            WindowControlActions.ExitApplication();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            WindowControlActions.Minimize(this);
        }

        private void label3_Click(object sender, EventArgs e)
        {
            WindowControlActions.ToggleMaximize(this);
        }

        private void panel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void greet_Click(object sender, EventArgs e)
        {

        }

        private void panel5_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void flowLayoutPanel1_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void SearchbarTxtbox_TextChanged(object? sender, EventArgs e)
        {
            string searchText = SearchbarTxtbox.Text.Trim();
            if (string.IsNullOrWhiteSpace(searchText))
            {
                searchResultsListBox.Visible = false;
                searchResultsListBox.DataSource = null;
                currentSearchResults.Clear();
                BestSellerlbl.Text = "Best Seller";
                RenderFeaturedFoods(CafeteriaDatabase.GetFoods().Take(6));
                return;
            }

            List<FoodRecord> matchingFoods = CafeteriaDatabase.GetFoods(searchText: searchText);
            currentSearchResults = matchingFoods;
            var results = matchingFoods
                .Select(food => $"{food.Name} ({food.Category})")
                .ToList();

            searchResultsListBox.DataSource = results;
            searchResultsListBox.Visible = results.Count > 0;
            searchResultsListBox.BringToFront();

            BestSellerlbl.Text = results.Count > 0 ? "Search Results" : "No Results";
            RenderFeaturedFoods(matchingFoods.Take(6));
        }

        private void SearchResultsListBox_MouseClick(object? sender, MouseEventArgs e)
        {
            int selectedIndex = searchResultsListBox.IndexFromPoint(e.Location);
            if (selectedIndex < 0 || selectedIndex >= currentSearchResults.Count)
            {
                return;
            }

            SearchbarTxtbox.Text = currentSearchResults[selectedIndex].Name;
            SearchbarTxtbox.SelectionStart = SearchbarTxtbox.Text.Length;
            searchResultsListBox.Visible = false;
            SearchbarTxtbox.Focus();
        }

        private void RenderFeaturedFoods(IEnumerable<FoodRecord> foods)
        {
            ClearFoodCards(Featured_Menu_Fpanel);

            foreach (FoodRecord food in foods)
            {
                FoodCard.CreateFoodCard(
                    food.Name,
                    $"₱{food.Price:0.00}",
                    food.Description,
                    LoadFoodImage(food.ImagePath),
                    Featured_Menu_Fpanel,
                    CafeteriaDatabase.IsFavorite(CurrentCustomerId, food.FoodId),
                    () => AddToFavorites(food));
            }
        }

        private bool AddToFavorites(FoodRecord food)
        {
            try
            {
                CafeteriaDatabase.AddFavorite(CurrentCustomerId, food.FoodId);
                MessageBox.Show(
                    this,
                    $"{food.Name} was added to your favorites.",
                    "Favorites",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return true;
            }
            catch (Exception exception)
            {
                MessageBox.Show(
                    this,
                    $"The food could not be added to your favorites.\n\n{exception.Message}",
                    "Favorites",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return false;
            }
        }

        private static void ClearFoodCards(Control container)
        {
            while (container.Controls.Count > 0)
            {
                Control control = container.Controls[0];
                container.Controls.Remove(control);
                control.Dispose();
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }



        private void label2_Click_1(object sender, EventArgs e)
        {
            Menu_CatalogForm menuForm = new Menu_CatalogForm(this);
            menuForm.Show();
            this.Hide();

        }

        private void Favoritelbl_Click(object sender, EventArgs e)
        {
            FavoritesForm favoritesForm = new FavoritesForm(this);
            favoritesForm.Show();
            this.Hide();
        }

        private void DinnerSuggestionlbl_Click(object sender, EventArgs e)
        {
            DinnerSuggestionForm dinnerSuggestionForm = new DinnerSuggestionForm(this);
            dinnerSuggestionForm.Show();
            this.Hide();
        }

        private void favorites_icon_Click(object sender, EventArgs e)
        {

        }

        private void menu_icon_Click(object sender, EventArgs e)
        {

        }

        private void ds_icon_Click(object sender, EventArgs e)
        {

        }

        private void Featured_Menu_Fpanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Recently_Added_fpanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Featured_Menu_Fpanel_MouseHover(object sender, EventArgs e)
        {

        }

        private void panel2_MouseDown(object sender, MouseEventArgs e)
        {

        }

        private void dashboard_Load(object sender, EventArgs e)
        {
            Recently_Added_fpanel.Controls.Clear();

            RenderFeaturedFoods(CafeteriaDatabase.GetFoods().Take(6));
            Recently_added_lbl.Text = "Recently Purchased";
            ShowNoPurchasesMessage();
        }

        public void RefreshRecentlyPurchasedFoods()
        {
            Recently_Added_fpanel.Controls.Clear();
            Recently_added_lbl.Text = "Recently Purchased";

            List<FoodRecord> recentFoods = CafeteriaDatabase.GetRecentlyPurchasedFoods(CurrentCustomerId, 4);

            if (recentFoods.Count == 0)
            {
                ShowNoPurchasesMessage();
                return;
            }

            foreach (FoodRecord food in recentFoods)
            {
                FoodCard.CreateFoodCard(
                    food.Name,
                    $"₱{food.Price:0.00}",
                    food.Description,
                    LoadFoodImage(food.ImagePath),
                    Recently_Added_fpanel,
                    CafeteriaDatabase.IsFavorite(CurrentCustomerId, food.FoodId),
                    () => AddToFavorites(food));
            }
        }

        private void ShowNoPurchasesMessage()
        {
            Recently_Added_fpanel.Controls.Add(new Label
            {
                Text = "No purchases yet.",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                AutoSize = true,
                Margin = new Padding(20)
            });
        }

        private static Image LoadFoodImage(string relativePath)
        {
            string imagePath = Path.Combine(
                Application.StartupPath,
                relativePath.Replace('/', Path.DirectorySeparatorChar));

            using Image image = Image.FromFile(imagePath);
            return new Bitmap(image);
        }

        private void BestSellerlbl_Click(object sender, EventArgs e)
        {

        }

        private void MyCartlbl_Click(object sender, EventArgs e)
        {
            MyCart myCartForm = new(this, this);
            myCartForm.Show();
            Hide();
        }
    }
}
