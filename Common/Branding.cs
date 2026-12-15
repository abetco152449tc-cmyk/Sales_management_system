using System.Drawing;
using System.Reflection;

namespace InventoryAndSalesManagementSystem.Common
{
    /// <summary>The Closewise brand assets (embedded in the exe, loaded once).</summary>
    public static class Branding
    {
        public const string Name = "Closewise";
        public const string Tagline = "Sales Management";

        /// <summary>Full logo: symbol + "Closewise" + tagline, transparent background (use on light surfaces).</summary>
        public static readonly Image Logo = Load("logo.png");

        /// <summary>Symbol only, transparent background (use where space is tight).</summary>
        public static readonly Image Mark = Load("logo-mark.png");

        /// <summary>Window / taskbar icon.</summary>
        public static readonly Icon? AppIcon = LoadIcon();

        private static Stream? Open(string file) =>
            Assembly.GetExecutingAssembly().GetManifestResourceStream("Assets." + file);

        private static Image Load(string file)
        {
            using var s = Open(file);
            if (s == null) return new Bitmap(1, 1);
            using var tmp = Image.FromStream(s);
            return new Bitmap(tmp); // detach from the stream
        }

        private static Icon? LoadIcon()
        {
            using var s = Open("app.ico");
            return s == null ? null : new Icon(s);
        }

        /// <summary>Gives a form the brand icon.</summary>
        public static void ApplyIcon(Form form)
        {
            if (AppIcon != null) form.Icon = AppIcon;
        }

        /// <summary>Draws <paramref name="img"/> centred inside a rectangle, preserving aspect ratio.</summary>
        public static void DrawFit(Graphics g, Image img, Rectangle bounds)
        {
            float scale = Math.Min((float)bounds.Width / img.Width, (float)bounds.Height / img.Height);
            float w = img.Width * scale, h = img.Height * scale;
            g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            g.DrawImage(img, bounds.X + (bounds.Width - w) / 2, bounds.Y + (bounds.Height - h) / 2, w, h);
        }
    }
}
