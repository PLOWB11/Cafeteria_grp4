using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Cafeteria_Dashboard.Database;

namespace Cafeteria_Dashboard
{
    public partial class MyCart : Form
    {
        private readonly Form? returnForm;
        private readonly dashboard? dashboardForm;

        public MyCart() : this(null, null)
        {
        }

        public MyCart(Form? returnForm, dashboard? dashboardForm)
        {
            InitializeComponent();
            this.returnForm = returnForm;
            this.dashboardForm = dashboardForm;
            Checkoutbtn.Click += Checkoutbtn_Click;
            CancelBtn.Click += CancelBtn_Click;
            Add_moreBTN.Click += Add_moreBTN_Click;
            addedtocartfoodspanel_fl.FlowDirection = FlowDirection.TopDown;
            addedtocartfoodspanel_fl.WrapContents = false;
            Receipt_panel.FlowDirection = FlowDirection.TopDown;
            Receipt_panel.WrapContents = false;
        }

        private void MyCart_Load(object sender, EventArgs e)
        {
            RefreshCart();
        }

        private void RefreshCart()
        {
            ClearControls(addedtocartfoodspanel_fl);
            ClearControls(Receipt_panel);

            if (CartContents.Items.Count == 0)
            {
                addedtocartfoodspanel_fl.Controls.Add(new Label
                {
                    Text = "Your cart is empty.",
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                    AutoSize = true,
                    Margin = new Padding(20)
                });
            }

            decimal total = 0m;
            foreach (CartLine line in CartContents.Items)
            {
                total += line.Food.Price * line.Quantity;
                AddCartItemCard(line);
            }

            AddReceiptSummary(total);
            Checkoutbtn.Enabled = CartContents.Items.Count > 0;
        }

        private static void ClearControls(Control container)
        {
            while (container.Controls.Count > 0)
            {
                Control control = container.Controls[0];
                container.Controls.Remove(control);
                control.Dispose();
            }
        }

        private void AddCartItemCard(CartLine line)
        {
            Panel itemPanel = new()
            {
                Size = new Size(660, 160),
                BackColor = Color.White,
                Margin = new Padding(10),
                BorderStyle = BorderStyle.FixedSingle
            };

            PictureBox foodPicture = new()
            {
                Location = new Point(10, 10),
                Size = new Size(150, 120),
                SizeMode = PictureBoxSizeMode.Zoom,
                Image = LoadFoodImage(line.Food.ImagePath)
            };
            itemPanel.Disposed += (_, _) => foodPicture.Image?.Dispose();

            itemPanel.Controls.Add(foodPicture);
            itemPanel.Controls.Add(new Label
            {
                Text = line.Food.Name,
                Location = new Point(175, 20),
                Size = new Size(450, 30),
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                AutoEllipsis = true
            });
            itemPanel.Controls.Add(new Label
            {
                Text = $"{line.Food.Category}  |  ₱{line.Food.Price:0.00} each",
                Location = new Point(175, 58),
                Size = new Size(460, 25),
                Font = new Font("Segoe UI", 10F)
            });

            Label quantityLabel = new()
            {
                Text = $"Quantity: {line.Quantity}",
                Location = new Point(175, 98),
                Size = new Size(105, 28),
                Font = new Font("Segoe UI", 10F),
                TextAlign = ContentAlignment.MiddleLeft
            };
            itemPanel.Controls.Add(quantityLabel);

            Button decreaseButton = new()
            {
                Text = "−",
                Location = new Point(280, 96),
                Size = new Size(32, 30),
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                Enabled = line.Quantity > 1
            };
            decreaseButton.Click += (_, _) =>
            {
                line.Decrement();
                RefreshCart();
            };
            itemPanel.Controls.Add(decreaseButton);

            Button increaseButton = new()
            {
                Text = "+",
                Location = new Point(316, 96),
                Size = new Size(32, 30),
                Font = new Font("Segoe UI", 12F, FontStyle.Bold)
            };
            increaseButton.Click += (_, _) =>
            {
                line.Increment();
                RefreshCart();
            };
            itemPanel.Controls.Add(increaseButton);

            itemPanel.Controls.Add(new Label
            {
                Text = $"Subtotal: ₱{line.Food.Price * line.Quantity:0.00}",
                Location = new Point(365, 98),
                Size = new Size(250, 28),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.Maroon,
                TextAlign = ContentAlignment.MiddleLeft
            });

            addedtocartfoodspanel_fl.Controls.Add(itemPanel);
        }

        private void AddReceiptSummary(decimal total)
        {
            Receipt_panel.Controls.Add(new Label
            {
                Text = "Order Summary",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                AutoSize = true,
                Margin = new Padding(15)
            });

            foreach (CartLine line in CartContents.Items)
            {
                Receipt_panel.Controls.Add(new Label
                {
                    Text = $"{line.Food.Name} x{line.Quantity}  ₱{line.Food.Price * line.Quantity:0.00}",
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 10F),
                    Size = new Size(620, 35),
                    Margin = new Padding(15, 5, 5, 5),
                    AutoEllipsis = true
                });
            }

            Receipt_panel.Controls.Add(new Label
            {
                Text = $"Total: ₱{total:0.00}",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                AutoSize = true,
                Margin = new Padding(15, 20, 5, 5)
            });
        }

        private static Image LoadFoodImage(string relativePath)
        {
            string imagePath = Path.Combine(
                Application.StartupPath,
                relativePath.Replace('/', Path.DirectorySeparatorChar));

            if (File.Exists(imagePath))
            {
                using Image original = Image.FromFile(imagePath);
                return new Bitmap(original);
            }

            Bitmap placeholder = new(150, 120);
            using Graphics graphics = Graphics.FromImage(placeholder);
            graphics.Clear(Color.LightGray);
            graphics.DrawString("Image not found", SystemFonts.DefaultFont, Brushes.Black, 10, 50);
            return placeholder;
        }

        private void Checkoutbtn_Click(object? sender, EventArgs e)
        {
            if (CartContents.Items.Count == 0)
            {
                return;
            }

            if (dashboardForm is null || dashboardForm.CurrentUserId == 0)
            {
                MessageBox.Show(this, "Please sign in before checking out.", "Checkout unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int itemCount = CartContents.ItemCount;
            decimal total = CartContents.Items.Sum(item => item.Food.Price * item.Quantity);
            var items = CartContents.Items
                .Select(item => (item.Food.FoodId, item.Quantity, item.Food.Price))
                .ToList();

            try
            {
                int orderId = CafeteriaDatabase.CreateOrder(dashboardForm.CurrentUserId, items);
                CartContents.Clear();
                RefreshCart();
                ShowOrderConfirmation(orderId, itemCount, total);
            }
            catch (Exception exception)
            {
                MessageBox.Show(this, $"The order could not be saved.\n\n{exception.Message}", "Checkout failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowOrderConfirmation(int orderId, int itemCount, decimal total)
        {
            using Form confirmation = new()
            {
                Text = "Order Placed",
                ClientSize = new Size(430, 250),
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                BackColor = Color.White,
                MaximizeBox = false,
                MinimizeBox = false,
                ShowInTaskbar = false,
                Font = new Font("Segoe UI", 10F)
            };

            confirmation.Controls.Add(new Label
            {
                Text = "CHECKOUT SUCCESSFUL",
                Location = new Point(20, 18),
                Size = new Size(390, 30),
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.Maroon,
                TextAlign = ContentAlignment.MiddleCenter
            });
            confirmation.Controls.Add(new Label
            {
                Text = $"ORDER #{orderId}",
                Location = new Point(20, 58),
                Size = new Size(390, 48),
                Font = new Font("Segoe UI", 22F, FontStyle.Bold),
                ForeColor = Color.Maroon,
                TextAlign = ContentAlignment.MiddleCenter
            });
            confirmation.Controls.Add(new Label
            {
                Text = $"{itemCount} item(s)  •  Total: ₱{total:0.00}\nPlease proceed to the counter and provide this order number.",
                Location = new Point(25, 115),
                Size = new Size(380, 58),
                Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                ForeColor = Color.Maroon,
                TextAlign = ContentAlignment.MiddleCenter
            });

            Button okButton = new()
            {
                Text = "OK",
                DialogResult = DialogResult.OK,
                Location = new Point(165, 190),
                Size = new Size(100, 34),
                BackColor = Color.Maroon,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            confirmation.AcceptButton = okButton;
            confirmation.Controls.Add(okButton);
            confirmation.ShowDialog(this);
        }

        private void CancelBtn_Click(object? sender, EventArgs e)
        {
            if (CartContents.Items.Count == 0)
            {
                return;
            }

            DialogResult result = MessageBox.Show(
                this,
                "Remove all items from your cart?",
                "Clear Cart",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                CartContents.Clear();
                RefreshCart();
            }
        }

        private void Add_moreBTN_Click(object? sender, EventArgs e)
        {
            Menu_CatalogForm catalogForm = new(dashboardForm ?? returnForm as dashboard);
            catalogForm.Show();
            Hide();
        }

        private void minimized_lbl_cart_Click(object sender, EventArgs e)
        {
            WindowControlActions.Minimize(this);
        }

        private void close__lbl_cart_Click(object sender, EventArgs e)
        {
            WindowControlActions.ExitApplication();
        }

        private void maximized_lbl_cart_Click(object sender, EventArgs e)
        {
            WindowControlActions.ToggleMaximize(this);
        }

        private void BackBtn_Click(object sender, EventArgs e)
        {
            if (returnForm == null)
            {
                Close();
                return;
            }

            returnForm.Show();
            returnForm.Activate();
            Close();
        }
    }

    internal sealed class CartLine(FoodRecord food)
    {
        public FoodRecord Food { get; } = food;
        public int Quantity { get; private set; } = 1;

        public void Increment() => Quantity++;

        public void Decrement()
        {
            if (Quantity > 1)
            {
                Quantity--;
            }
        }
    }

    internal static class CartContents
    {
        private static readonly List<CartLine> items = new();

        public static IReadOnlyList<CartLine> Items => items;
        public static int ItemCount => items.Sum(item => item.Quantity);

        public static void Add(FoodRecord food)
        {
            CartLine? existing = items.FirstOrDefault(item => item.Food.FoodId == food.FoodId);
            if (existing == null)
            {
                items.Add(new CartLine(food));
                return;
            }

            existing.Increment();
        }

        public static void Clear() => items.Clear();
    }
}
