namespace Cafeteria_Dashboard
{
    public partial class dashboard : Form
    {
        public dashboard(string username)
        {
            InitializeComponent();

            greet.Text = "Welcome " + username + "!";
            favorites_icon.Click += Favoritelbl_Click;
            menu_icon.Click += label2_Click_1;
            ds_icon.Click += ds_icon_Click;

        }

        private void Form1_Load(object sender, EventArgs e)
        {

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
            this.Close();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void label3_Click(object sender, EventArgs e)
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

        
    }
}
