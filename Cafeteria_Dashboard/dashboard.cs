

using Cafeteria_Dashboard.Database;

namespace Cafeteria_Dashboard
{
    public partial class dashboard : Form
    {
        private readonly ListBox searchResultsListBox = new();
        public int CurrentUserId { get; }

        public dashboard(string username)
        {
            InitializeComponent();
            FormDragHelper.EnableDrag(this, panel2);

            greet.Text = "Welcome " + username + "!";
            CurrentUserId = CafeteriaDatabase.GetOrCreateUser(username);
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
                return;
            }

            var results = CafeteriaDatabase
                .GetFoods(searchText: searchText)
                .Select(food => $"{food.Name} ({food.Category})")
                .ToList();

            searchResultsListBox.DataSource = results;
            searchResultsListBox.Visible = results.Count > 0;
            searchResultsListBox.BringToFront();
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
            Featured_Menu_Fpanel.Controls.Clear();
            Recently_Added_fpanel.Controls.Clear();

            List<FoodRecord> foods = CafeteriaDatabase.GetFoods();
            foreach (FoodRecord food in foods.Take(6))
            {
                FoodCard.CreateFoodCard(
                    food.Name,
                    $"₱{food.Price:0.00}",
                    food.Description,
                    LoadFoodImage(food.ImagePath),
                    Featured_Menu_Fpanel);
            }

            foreach (FoodRecord food in CafeteriaDatabase.GetRecentlyAddedFoods(4))
            {
                FoodCard.CreateFoodCard(
                    food.Name,
                    $"₱{food.Price:0.00}",
                    food.Description,
                    LoadFoodImage(food.ImagePath),
                    Recently_Added_fpanel);
            }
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
            MyCart myCartForm = new MyCart();
            myCartForm.Show();
            this.Hide();
        }
    }
}
