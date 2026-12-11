using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Cafeteria_Dashboard;

public static class CapsuleButtonStyle
{
    private const float BorderWidth = 3F;

    public static void Apply(Button button, Color? borderColor = null)
    {
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 0;
        button.Cursor = Cursors.Hand;
        button.Resize += (sender, e) => UpdateButtonShape(button);
        button.Paint += (sender, e) =>
        {
            if (borderColor.HasValue)
            {
                DrawBorder(button, e.Graphics, borderColor.Value);
            }
        };
        UpdateButtonShape(button);
    }

    private static void DrawBorder(Button button, Graphics graphics, Color borderColor)
    {
        if (button.Width <= BorderWidth || button.Height <= BorderWidth)
        {
            return;
        }

        RectangleF bounds = new(
            BorderWidth / 2,
            BorderWidth / 2,
            button.Width - BorderWidth,
            button.Height - BorderWidth);

        using GraphicsPath path = CreateCapsulePath(bounds);
        using Pen pen = new(borderColor, BorderWidth)
        {
            Alignment = PenAlignment.Center
        };

        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        graphics.DrawPath(pen, path);
    }

    private static void UpdateButtonShape(Button button)
    {
        if (button.Width <= 0 || button.Height <= 0)
        {
            return;
        }

        using GraphicsPath path = CreateCapsulePath(new RectangleF(0, 0, button.Width, button.Height));
        Region? previousRegion = button.Region;
        button.Region = new Region(path);
        previousRegion?.Dispose();
    }

    private static GraphicsPath CreateCapsulePath(RectangleF bounds)
    {
        float diameter = bounds.Height;
        GraphicsPath path = new();
        path.AddArc(bounds.X, bounds.Y, diameter, diameter, 90, 180);
        path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 180);
        path.CloseFigure();
        return path;
    }
}
