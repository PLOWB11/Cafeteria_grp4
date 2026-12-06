using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Cafeteria_Dashboard
{
    public partial class FavoritesForm : Form
    {
        public FavoritesForm()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
        }

        private void flowFavorites_Paint(object sender, PaintEventArgs e)
        {

        }

        private void FavoritesForm_Load(object sender, EventArgs e)
        {
            CreateFoodCard("titing barako", Image.FromFile(@"D:\Images\Coffee2.jpg"));

            CreateFoodCard("BUtas", Image.FromFile(@"D:\Images\Bagels.jpg"));
            CreateFoodCard("BAcon And Eggs", Image.FromFile(@"D:\Images\baconEggs.jpg"));

            //ASDFSAFSADFASDASDSAD
            //ASDASDASD


        }

            private void CreateFoodCard(string foodName, Image foodImage)
            {
                // Main card
                Panel card = new Panel();

                card.Width = 220;
                card.Height = 250;
                card.Margin = new Padding(10);
                card.BackColor = Color.White;
                card.BorderStyle = BorderStyle.FixedSingle;

                // Food image
                PictureBox picture = new PictureBox();

                picture.Width = 200;
                picture.Height = 160;
                picture.Location = new Point(10, 10);
                picture.SizeMode = PictureBoxSizeMode.Zoom;
                picture.Image = foodImage;

                // Food name
                Label name = new Label();

                name.Text = foodName;
                name.Location = new Point(10, 180);
                name.AutoSize = true;
                name.Font = new Font("Arial", 12, FontStyle.Bold);

                // Favorite button
                Button heart = new Button();

                heart.Text = "♥";
                heart.Location = new Point(170, 175);
                heart.Size = new Size(35, 35);
                heart.FlatStyle = FlatStyle.Flat;
                heart.ForeColor = Color.Red;

                // Add controls to Panel
                card.Controls.Add(picture);
                card.Controls.Add(name);
                card.Controls.Add(heart);

                // Add Panel to FlowLayoutPanel
                flowFavorites.Controls.Add(card);
            }

    }
}
