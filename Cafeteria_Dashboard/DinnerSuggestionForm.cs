using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace Cafeteria_Dashboard
{
    public partial class DinnerSuggestionForm : Form
    {
        private readonly dashboard? dashboardForm;

        public DinnerSuggestionForm() : this(null)
        {
        }

        public DinnerSuggestionForm(dashboard? dashboardForm)
        {
            InitializeComponent();
            this.dashboardForm = dashboardForm;
        }

        private void DinnerSuggestionForm_Load(object sender, EventArgs e)
        {

        }

        private void Minimizedlbl2_Click(object sender, EventArgs e)
        {
            WindowControlActions.Minimize(this);
        }

        private void label2_Click(object sender, EventArgs e)
        {
            WindowControlActions.ExitApplication();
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

        private void label1_Click(object sender, EventArgs e)
        {
            WindowControlActions.ToggleMaximize(this);
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Breakfastbutton_Click(object sender, EventArgs e)
        {
            ShowFoodsFromCategory("breakfast");
        }

        private void lunchfoodsbutton_Click(object sender, EventArgs e)
        {
            ShowFoodsFromCategory("lunch foods");
        }

        private void Dinnerfoodsbutton_Click(object sender, EventArgs e)
        {
            ShowFoodsFromCategory("dinner foods");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ShowFoodsFromCategory(null);
        }

        private void ShowFoodsFromCategory(string? categoryFolder)
        {
            string imagesDirectory = Path.Combine(AppContext.BaseDirectory, "images");
            PictureBox[] pictureBoxes =
            {
                pictureBox1,
                pictureBox2,
                pictureBox3,
                pictureBox4,
                pictureBox5,
                pictureBox6
            };

            if (!Directory.Exists(imagesDirectory))
            {
                MessageBox.Show(this, "The food image folder could not be found.", "Images unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string searchDirectory = categoryFolder == null
                ? imagesDirectory
                : Path.Combine(imagesDirectory, categoryFolder);

            if (!Directory.Exists(searchDirectory))
            {
                MessageBox.Show(this, "The selected food image folder could not be found.", "Images unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string[] imagePaths = Directory
                .EnumerateFiles(searchDirectory, "*.*", SearchOption.TopDirectoryOnly)
                .Where(path => path.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase)
                    || path.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase)
                    || path.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
                .OrderBy(_ => Random.Shared.Next())
                .Take(pictureBoxes.Length)
                .ToArray();

            if (imagePaths.Length < pictureBoxes.Length)
            {
                MessageBox.Show(this, "There are not enough food images to fill the suggestions.", "Images unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            for (int i = 0; i < pictureBoxes.Length; i++)
            {
                Image? previousImage = pictureBoxes[i].Image;
                pictureBoxes[i].Image = null;
                previousImage?.Dispose();

                using Image image = Image.FromFile(imagePaths[i]);
                pictureBoxes[i].Image = new Bitmap(image);
                pictureBoxes[i].SizeMode = PictureBoxSizeMode.Zoom;
            }
        }
    }
}
