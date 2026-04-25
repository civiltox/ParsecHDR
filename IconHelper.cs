using System.Drawing;

namespace ParsecHDR;

static class IconHelper
{
    private static readonly Bitmap _bmp;
    private static readonly Icon _icon;

    static IconHelper()
    {
        _bmp = new Bitmap(16, 16);
        using (var g = Graphics.FromImage(_bmp))
        {
            g.Clear(Color.FromArgb(40, 40, 45));
            g.FillEllipse(Brushes.Orange, 4, 4, 8, 8);
            g.FillEllipse(Brushes.LightYellow, 5, 5, 4, 4);
        }
        _icon = Icon.FromHandle(_bmp.GetHicon());
    }

    public static Icon CreateTrayIcon() => _icon;
}
