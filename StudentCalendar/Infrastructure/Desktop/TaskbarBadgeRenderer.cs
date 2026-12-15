using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;

namespace StudentCalendar.Infrastructure.Desktop;

public static class TaskbarBadgeRenderer
{
    public static IntPtr CreateCountBadgeIcon(int count)
    {
        const int size = 32;
        using Bitmap bitmap = new(size, size, PixelFormat.Format32bppArgb);
        using Graphics graphics = Graphics.FromImage(bitmap);

        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
        graphics.Clear(Color.Transparent);

        using SolidBrush backgroundBrush = new(Color.FromArgb(220, 38, 38));
        using Pen borderPen = new(Color.White, 2f);
        graphics.FillEllipse(backgroundBrush, 2, 2, size - 4, size - 4);
        graphics.DrawEllipse(borderPen, 2, 2, size - 4, size - 4);

        string badgeText = count > 9 ? "9+" : count.ToString();
        float fontSize = badgeText.Length > 1 ? 12.5f : 15f;

        using Font font = new("Segoe UI", fontSize, FontStyle.Bold, GraphicsUnit.Pixel);
        using SolidBrush textBrush = new(Color.White);
        using StringFormat format = new()
        {
            Alignment = StringAlignment.Center,
            LineAlignment = StringAlignment.Center
        };

        RectangleF textBounds = new(0, 1, size, size);
        graphics.DrawString(badgeText, font, textBrush, textBounds, format);

        return bitmap.GetHicon();
    }
}