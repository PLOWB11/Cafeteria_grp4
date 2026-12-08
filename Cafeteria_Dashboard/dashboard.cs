

namespace Cafeteria_Dashboard
{
    public partial class dashboard : Form
    {
        public dashboard(string username)
        {
            InitializeComponent();
            FormDragHelper.EnableDrag(this, panel2);

            greet.Text = "Welcome " + username + "!";
            favorites_icon.Click += Favoritelbl_Click;
            menu_icon.Click += label2_Click_1;
            ds_icon.Click += ds_icon_Click;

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
            FavoritesForm favoritesForm = new FavoritesForm(this)
            {
                TopLevel = false,
                FormBorderStyle = FormBorderStyle.None,
                WindowState = FormWindowState.Normal,
                Dock = DockStyle.Fill
            };

            Controls.Add(favoritesForm);
            favoritesForm.Show();
            favoritesForm.BringToFront();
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

            FoodCard.CreateFoodCard(
                "BBQ Ribs",
                "₱189",
                "Tender and juicy barbecue ribs.",
                Image.FromFile(Path.Combine(Application.StartupPath, "images", "dinner foods", "bbq ribs.jpg")),
                Featured_Menu_Fpanel
            );
            FoodCard.CreateFoodCard(
               "BBQ Ribs",
               "₱189",
               "Tender and juicy barbecue ribs.",
               Image.FromFile(Path.Combine(Application.StartupPath, "images", "dinner foods", "bbq ribs.jpg")),
               Featured_Menu_Fpanel
           );
            FoodCard.CreateFoodCard(
               "BBQ Ribs",
               "₱189",
               "Tender and juicy barbecue ribs.",
               Image.FromFile(Path.Combine(Application.StartupPath, "images", "dinner foods", "bbq ribs.jpg")),
               Featured_Menu_Fpanel
           );
            FoodCard.CreateFoodCard(
                "BBQ Ribs",
                "₱189",
                "Tender and juicy barbecue ribs.",
                Image.FromFile(Path.Combine(Application.StartupPath, "images", "dinner foods", "bbq ribs.jpg")),
                Featured_Menu_Fpanel
            ); 

            FoodCard.CreateFoodCard(
                "BBQ Ribs",
                "₱189",
                "Tender and juicy barbecue ribs.",
                Image.FromFile(Path.Combine(Application.StartupPath, "images", "dinner foods", "bbq ribs.jpg")),
               Recently_Added_fpanel
            );
        }

        private void BestSellerlbl_Click(object sender, EventArgs e)
        {

        }
    }
}
