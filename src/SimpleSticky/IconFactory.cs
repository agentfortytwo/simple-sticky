using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;

namespace SimpleSticky;

/// <summary>Draws the tray icon at runtime so no binary assets are needed.</summary>
public static class IconFactory
{
    public static Icon CreateTrayIcon()
    {
        using var bitmap = new Bitmap(64, 64);
        using (var g = Graphics.FromImage(bitmap))
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.Transparent);

            using var body = RoundedRect(new RectangleF(6, 6, 52, 52), 10);
            using var bodyBrush = new SolidBrush(Color.FromArgb(255, 243, 166));
            g.FillPath(bodyBrush, body);

            using var headerBrush = new SolidBrush(Color.FromArgb(255, 232, 115));
            g.SetClip(body);
            g.FillRectangle(headerBrush, 6, 6, 52, 14);
            g.ResetClip();

            using var linePen = new Pen(Color.FromArgb(90, 80, 40), 4)
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round
            };
            g.DrawLine(linePen, 16, 32, 48, 32);
            g.DrawLine(linePen, 16, 43, 40, 43);
        }

        var handle = bitmap.GetHicon();
        try
        {
            // Clone so the icon survives after the native handle is destroyed.
            return (Icon)Icon.FromHandle(handle).Clone();
        }
        finally
        {
            DestroyIcon(handle);
        }
    }

    private static GraphicsPath RoundedRect(RectangleF bounds, float radius)
    {
        var path = new GraphicsPath();
        var d = radius * 2;
        path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
        path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
        path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
        path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool DestroyIcon(IntPtr handle);
}
