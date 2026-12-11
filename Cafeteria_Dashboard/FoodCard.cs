
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Cafeteria_Dashboard
{
    public class FoodCard
    {
        public static void CreateFoodCard(
            string foodName,
            string priceText,
            string foodDescription,
            Image foodImage,
            FlowLayoutPanel targetPanel,
            bool isFavorite = false,
            Func<bool>? favoriteAction = null)
        {
            // Main Card
            Panel card = new Panel();

            card.Size = new Size(220, 250);
            card.Margin = new Padding(10);
            card.BackColor = Color.White;
            card.BorderStyle = BorderStyle.FixedSingle;

            // Food Image
            PictureBox picture = new PictureBox();

            picture.Size = new Size(200, 150);
            picture.Location = new Point(10, 10);
            picture.SizeMode = PictureBoxSizeMode.Zoom;
            picture.Image = foodImage;
            card.Disposed += (_, _) => picture.Image?.Dispose();

            // Food Name
            Label name = new Label();

            name.Text = foodName;
            name.Location = new Point(10, 165);
            name.Size = new Size(190, 25);
            name.Font = new Font("Arial", 11, FontStyle.Bold);

            // Food Price
            Label price = new Label();

            price.Text = priceText;
            price.Location = new Point(10, 195);
            price.AutoSize = true;
            price.ForeColor = Color.FromArgb(0, 98, 65);
            price.Font = new Font("Arial", 11, FontStyle.Bold);

            // Favorite Button
            Button heart = new Button();

            heart.Text = isFavorite ? "♥" : "♡";
            heart.Location = new Point(175, 195);
            heart.Size = new Size(30, 30);
            heart.FlatStyle = FlatStyle.Flat;
            heart.FlatAppearance.BorderSize = 0;
            heart.ForeColor = Color.Red;
            heart.BackColor = Color.White;
            heart.Cursor = Cursors.Hand;
            heart.Click += (_, _) =>
            {
                if (favoriteAction?.Invoke() == true)
                {
                    heart.Text = "♥";
                }
            };

            // Description Tooltip
            ToolTip foodTip = new ToolTip();
            foodTip.SetToolTip(picture, foodDescription);
            foodTip.SetToolTip(heart, "Add to favorites");

            // Add controls
            card.Controls.Add(picture);
            card.Controls.Add(name);
            card.Controls.Add(price);
            card.Controls.Add(heart);

            // Add card to selected panel
            targetPanel.Controls.Add(card);
        }
    }
}
