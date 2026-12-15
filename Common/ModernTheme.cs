using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace InventoryAndSalesManagementSystem.Common
{
    /// <summary>
    /// Provides modern color scheme and styling utilities for the application.
    /// Implements a professional, contemporary design with gradients and rounded corners.
    /// </summary>
    public static class ModernTheme
    {
        #region Color Palette

        // Primary Colors
        public static readonly Color SidebarBackground = Color.FromArgb(10, 31, 58); // deep navy
        public static readonly Color SidebarHover = Color.FromArgb(24, 48, 82); // hover
        public static readonly Color AccentBlue = Color.FromArgb(15, 118, 110); // teal brand accent

        // Backgrounds
        public static readonly Color PageBackground = Color.FromArgb(243, 246, 250); // page
        public static readonly Color CardBackground = Color.White;
        public static readonly Color CardBorder = Color.FromArgb(229, 231, 235); // #e5e7eb

        // Text Colors
        public static readonly Color TextPrimary = Color.FromArgb(31, 41, 55); // #1f2937
        public static readonly Color TextSecondary = Color.FromArgb(107, 114, 128); // #6b7280
        public static readonly Color TextLight = Color.FromArgb(156, 163, 175); // #9ca3af

        // KPI Card Gradients
        public static readonly Color KpiSalesStart = Color.FromArgb(74, 123, 236); // #4a7bec - Blue
        public static readonly Color KpiSalesEnd = Color.FromArgb(100, 150, 255);

        public static readonly Color KpiProfitStart = Color.FromArgb(123, 104, 238); // #7b68ee - Purple
        public static readonly Color KpiProfitEnd = Color.FromArgb(155, 135, 255);

        public static readonly Color KpiInventoryStart = Color.FromArgb(46, 204, 113); // #2ecc71 - Green
        public static readonly Color KpiInventoryEnd = Color.FromArgb(100, 230, 150);

        public static readonly Color KpiAlertsStart = Color.FromArgb(231, 76, 60); // #e74c3c - Red/Coral
        public static readonly Color KpiAlertsEnd = Color.FromArgb(242, 112, 100);

        // Status Colors
        public static readonly Color SuccessGreen = Color.FromArgb(46, 125, 50); // #2e7d32
        public static readonly Color WarningOrange = Color.FromArgb(255, 152, 0); // #ff9800
        public static readonly Color ErrorRed = Color.FromArgb(198, 40, 40); // #c62828
        public static readonly Color InfoBlue = Color.FromArgb(33, 150, 243); // #2196f3

        #endregion

        #region Shadow & Border Constants

        public const int CornerRadius = 12;
        public const int SmallCornerRadius = 6;

        #endregion

        #region Dashboard-style components (cards, sidebar items, tiles, headers, pills)

        public static readonly Color DangerLight = Color.FromArgb(254, 226, 226);
        public static readonly Color DangerText = Color.FromArgb(185, 28, 28);

        /// <summary>Segoe MDL2 Assets glyph font used for the line icons (built into Windows 10/11).</summary>
        public static Font IconFont(float size) => new Font("Segoe MDL2 Assets", size, FontStyle.Regular, GraphicsUnit.Point);

        public static void MakePrimary(Button b)
        {
            b.FlatStyle = FlatStyle.Flat; b.UseVisualStyleBackColor = false; b.Cursor = Cursors.Hand;
            b.BackColor = AccentBlue; b.ForeColor = Color.White;
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = PrimaryDark;
            b.FlatAppearance.MouseDownBackColor = PrimaryDark;
            b.EnabledChanged -= PrimaryEnabledChanged;
            b.EnabledChanged += PrimaryEnabledChanged;
            PrimaryEnabledChanged(b, EventArgs.Empty);
        }

        private static void PrimaryEnabledChanged(object? sender, EventArgs e)
        {
            if (sender is Button b) b.BackColor = b.Enabled ? AccentBlue : CardBorder;
        }

        public static void MakeSecondary(Button b)
        {
            b.FlatStyle = FlatStyle.Flat; b.UseVisualStyleBackColor = false; b.Cursor = Cursors.Hand;
            b.BackColor = Color.White; b.ForeColor = TextPrimary;
            b.FlatAppearance.BorderSize = 1;
            b.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            b.FlatAppearance.MouseOverBackColor = Color.FromArgb(243, 244, 246);
            b.FlatAppearance.MouseDownBackColor = Color.FromArgb(229, 231, 235);
        }

        public static void MakeDanger(Button b)
        {
            b.FlatStyle = FlatStyle.Flat; b.UseVisualStyleBackColor = false; b.Cursor = Cursors.Hand;
            b.BackColor = Color.FromArgb(254, 242, 242); b.ForeColor = DangerText;
            b.FlatAppearance.BorderSize = 1;
            b.FlatAppearance.BorderColor = Color.FromArgb(252, 202, 202);
            b.FlatAppearance.MouseOverBackColor = DangerLight;
            b.FlatAppearance.MouseDownBackColor = DangerLight;
        }

        /// <summary>Rounded corners + thin border on a card-style panel.</summary>
        public static void RoundCard(Control c, int radius = 10)
        {
            void Apply()
            {
                if (c.Width < 4 || c.Height < 4) return;
                using var path = GetRoundedRectanglePath(new Rectangle(0, 0, c.Width, c.Height), radius);
                c.Region = new Region(path);
            }
            c.SizeChanged += (s, e) => { Apply(); c.Invalidate(); };
            c.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using var pen = new Pen(CardBorder, 1.5f);
                using var path = GetRoundedRectanglePath(new Rectangle(0, 0, c.Width - 1, c.Height - 1), radius);
                e.Graphics.DrawPath(pen, path);
            };
            Apply();
        }

        /// <summary>Sidebar entry: icon glyph + label, with a rounded teal pill when active (BackColor == AccentBlue).</summary>
        public static void AttachSidebarItem(Button b, string glyph)
        {
            b.Tag = b.Text;
            b.Text = string.Empty;
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = SidebarBackground;
            b.FlatAppearance.MouseDownBackColor = SidebarBackground;
            b.Cursor = Cursors.Hand;
            bool hover = false;
            b.MouseEnter += (s, e) => { hover = true; b.Invalidate(); };
            b.MouseLeave += (s, e) => { hover = false; b.Invalidate(); };
            b.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(SidebarBackground);
                bool active = b.BackColor.ToArgb() == AccentBlue.ToArgb();
                var r = new Rectangle(12, 4, b.Width - 24, b.Height - 8);
                if (active || hover)
                {
                    using var path = GetRoundedRectanglePath(r, 8);
                    using var br = new SolidBrush(active ? AccentBlue : SidebarHover);
                    g.FillPath(br, path);
                }
                using var icon = IconFont(12F);
                TextRenderer.DrawText(g, glyph, icon, new Rectangle(r.X + 10, r.Y, 30, r.Height), Color.White,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.NoPadding);
                using var f = new Font("Segoe UI Semibold", 10F);
                TextRenderer.DrawText(g, b.Tag as string ?? string.Empty, f, new Rectangle(r.X + 44, r.Y, r.Width - 44, r.Height),
                    active ? Color.White : Color.FromArgb(203, 213, 225), TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.NoPadding);
            };
        }

        /// <summary>Quick-action tile: rounded white card with a tinted icon square above the label.</summary>
        public static void AttachTile(Button b, string glyph, string label)
        {
            b.Text = string.Empty;
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = Color.White;
            b.FlatAppearance.MouseDownBackColor = Color.White;
            b.Cursor = Cursors.Hand;
            bool hover = false;
            b.MouseEnter += (s, e) => { hover = true; b.Invalidate(); };
            b.MouseLeave += (s, e) => { hover = false; b.Invalidate(); };
            b.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                var parentBack = b.Parent?.BackColor ?? PageBackground;
                g.Clear(parentBack);
                var card = new Rectangle(0, 0, b.Width - 1, b.Height - 1);
                using (var path = GetRoundedRectanglePath(card, 10))
                {
                    using var fill = new SolidBrush(hover ? PrimaryLight : Color.White);
                    g.FillPath(fill, path);
                    using var pen = new Pen(hover ? AccentBlue : CardBorder, 1.5f);
                    g.DrawPath(pen, path);
                }
                var sq = new Rectangle((b.Width - 40) / 2, Math.Max(10, b.Height / 2 - 40), 40, 40);
                using (var path = GetRoundedRectanglePath(sq, 8))
                using (var br = new SolidBrush(hover ? Color.White : PrimaryLight))
                    g.FillPath(br, path);
                using var icon = IconFont(15F);
                TextRenderer.DrawText(g, glyph, icon, sq, AccentBlue, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                using var f = new Font("Segoe UI Semibold", 10F);
                TextRenderer.DrawText(g, label, f, new Rectangle(0, sq.Bottom + 8, b.Width, 24), TextPrimary,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.Top | TextFormatFlags.NoPadding);
            };
        }

        /// <summary>White page header with title + optional subtitle and a hairline bottom border.</summary>
        public static Panel CreatePageHeader(string title, string? subtitle = null)
        {
            var p = new Panel { Dock = DockStyle.Top, Height = subtitle == null ? 56 : 70, BackColor = Color.White };
            p.Controls.Add(new Label
            {
                Text = title, AutoSize = true, ForeColor = TextPrimary, BackColor = Color.White,
                Font = new Font("Segoe UI Semibold", 15F), Location = new Point(20, subtitle == null ? 13 : 9)
            });
            if (subtitle != null)
                p.Controls.Add(new Label { Text = subtitle, AutoSize = true, ForeColor = TextSecondary, BackColor = Color.White, Font = new Font("Segoe UI", 9.5F), Location = new Point(22, 40) });
            p.Paint += (s, e) => { using var pen = new Pen(CardBorder); e.Graphics.DrawLine(pen, 0, p.Height - 1, p.Width, p.Height - 1); };
            return p;
        }

        /// <summary>Restyles an existing coloured header panel into the white header look.</summary>
        public static void WhitenHeader(Panel header, params Label[] titles)
        {
            header.BackColor = Color.White;
            foreach (var l in titles) { l.BackColor = Color.White; l.ForeColor = TextPrimary; }
            header.Paint += (s, e) => { using var pen = new Pen(CardBorder); e.Graphics.DrawLine(pen, 0, header.Height - 1, header.Width, header.Height - 1); };
        }

        /// <summary>Rounded "pill" badge text, e.g. CRITICAL.</summary>
        public static void DrawPill(Graphics g, Rectangle bounds, string text, Color back, Color fore)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var f = new Font("Segoe UI Semibold", 8F);
            var size = TextRenderer.MeasureText(g, text, f, Size.Empty, TextFormatFlags.NoPadding);
            var r = new Rectangle(bounds.X + 4, bounds.Y + (bounds.Height - 20) / 2, size.Width + 18, 20);
            using (var path = GetRoundedRectanglePath(r, 10)) using (var br = new SolidBrush(back)) g.FillPath(br, path);
            TextRenderer.DrawText(g, text, f, r, fore, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }

        #endregion

        #region Global form styling

        public static readonly Color PrimaryButton = Color.FromArgb(15, 118, 110);
        public static readonly Color TableHeader = Color.FromArgb(243, 244, 246);
        public static readonly Color TableAltRow = Color.FromArgb(249, 250, 251);
        public static readonly Color TableSelection = Color.FromArgb(220, 242, 238);
        public static readonly Color PrimaryLight = Color.FromArgb(225, 244, 240);
        public static readonly Color PrimaryDark = Color.FromArgb(13, 98, 92);

        /// <summary>
        /// One-call modern look for a whole form: page background, flat buttons (primary actions keep
        /// their accent colour, neutral buttons become white outline buttons), clean data grids and
        /// list views. Call once at the end of a form's constructor. Layout is never changed.
        /// </summary>
        public static void Apply(Form form)
        {
            Branding.ApplyIcon(form);
            if (form.BackColor == SystemColors.Control || IsLightTint(form.BackColor))
                form.BackColor = PageBackground;
            ApplyRecursive(form);
        }

        private static bool IsLightTint(Color c) => c.R >= 235 && c.G >= 235 && c.B >= 220;

        private static void ApplyRecursive(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                switch (c)
                {
                    case DataGridView grid: StyleGrid(grid); break;
                    case Button btn: StyleButton(btn); break;
                    case ListView lv: StyleListView(lv); break;
                    case GroupBox gb: gb.ForeColor = TextPrimary; break;
                    case TextBox tb when tb.BorderStyle == BorderStyle.Fixed3D: tb.BorderStyle = BorderStyle.FixedSingle; break;
                }
                if (c.HasChildren) ApplyRecursive(c);
            }
        }

        private static bool IsNeutral(Color c) =>
            c == SystemColors.Control || c.IsSystemColor ||
            (Math.Max(c.R, Math.Max(c.G, c.B)) - Math.Min(c.R, Math.Min(c.G, c.B)) < 14 && c.R >= 220);

        private static Color Shade(Color c, float factor) =>
            Color.FromArgb(c.A, (int)Math.Clamp(c.R * factor, 0, 255), (int)Math.Clamp(c.G * factor, 0, 255), (int)Math.Clamp(c.B * factor, 0, 255));

        public static void StyleButton(Button btn)
        {
            if (btn.Name.StartsWith("btnSidebar", StringComparison.Ordinal)) return; // sidebar has its own look
            btn.FlatStyle = FlatStyle.Flat;
            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;

            if (IsNeutral(btn.BackColor))
            {
                btn.BackColor = Color.White;
                btn.ForeColor = TextPrimary;
                btn.FlatAppearance.BorderSize = 1;
                btn.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
                btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(243, 244, 246);
                btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(229, 231, 235);
            }
            else
            {
                btn.FlatAppearance.BorderSize = 0;
                btn.FlatAppearance.MouseOverBackColor = Shade(btn.BackColor, 0.9f);
                btn.FlatAppearance.MouseDownBackColor = Shade(btn.BackColor, 0.8f);
            }
        }

        public static void StyleGrid(DataGridView g)
        {
            g.BorderStyle = BorderStyle.None;
            g.BackgroundColor = Color.White;
            g.GridColor = CardBorder;
            g.EnableHeadersVisualStyles = false;
            g.RowHeadersVisible = false;
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            int rowHeight = DialogTheme.Scale(g, 30);
            g.ColumnHeadersHeight = Math.Max(g.ColumnHeadersHeight, DialogTheme.Scale(g, 34));
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.RowTemplate.Height = rowHeight;
            g.ColumnHeadersDefaultCellStyle.BackColor = TableHeader;
            g.ColumnHeadersDefaultCellStyle.ForeColor = TextPrimary;
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = TableHeader;
            g.ColumnHeadersDefaultCellStyle.SelectionForeColor = TextPrimary;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9.5F);
            g.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 6, 0);
            g.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            g.DefaultCellStyle.ForeColor = TextPrimary;
            g.DefaultCellStyle.SelectionBackColor = TableSelection;
            g.DefaultCellStyle.SelectionForeColor = TextPrimary;
            g.DefaultCellStyle.Padding = new Padding(6, 0, 6, 0);
            g.AlternatingRowsDefaultCellStyle.BackColor = TableAltRow;
            foreach (DataGridViewRow r in g.Rows) r.Height = Math.Max(r.Height, rowHeight);
        }

        public static void StyleListView(ListView lv)
        {
            lv.BorderStyle = BorderStyle.None;
            lv.FullRowSelect = true;
            lv.Font = new Font("Segoe UI", 9.5F);
        }

        #endregion

        #region Styling Methods

        /// <summary>
        /// Applies modern styling to a panel (rounded corners, border, shadow paint handler).
        /// </summary>
        public static void ApplyModernPanelStyle(Panel panel, bool addShadow = true)
        {
            panel.BackColor = CardBackground;
            panel.AutoSize = false;
            panel.Paint += (sender, e) => PaintModernPanel(sender as Panel, e, addShadow);
        }

        /// <summary>
        /// Paints a panel with rounded corners and optional shadow.
        /// </summary>
        private static void PaintModernPanel(Panel? panel, PaintEventArgs e, bool addShadow = true)
        {
            if (panel == null) return;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.Clear(panel.BackColor);

            // Draw shadow (optional)
            if (addShadow)
            {
                DrawShadow(e.Graphics, panel.ClientRectangle, CornerRadius);
            }

            // Draw rounded border
            using (var pen = new Pen(CardBorder, 1))
            using (var path = GetRoundedRectanglePath(panel.ClientRectangle, CornerRadius))
            {
                e.Graphics.DrawPath(pen, path);
            }
        }

        /// <summary>
        /// Applies a gradient background to a KPI card panel.
        /// </summary>
        public static void ApplyKpiCardGradient(Panel panel, Color gradientStart, Color gradientEnd)
        {
            panel.Paint += (sender, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.Clear(panel.BackColor);

                // Draw shadow
                DrawShadow(e.Graphics, panel.ClientRectangle, CornerRadius);

                // Draw gradient
                using (var brush = new LinearGradientBrush(
                    panel.ClientRectangle,
                    gradientStart,
                    gradientEnd,
                    LinearGradientMode.ForwardDiagonal))
                using (var path = GetRoundedRectanglePath(panel.ClientRectangle, CornerRadius))
                {
                    e.Graphics.FillPath(brush, path);

                    using (var pen = new Pen(CardBorder, 1))
                    {
                        e.Graphics.DrawPath(pen, path);
                    }
                }
            };
        }

        /// <summary>
        /// Creates a rounded rectangle GraphicsPath.
        /// </summary>
        public static GraphicsPath GetRoundedRectanglePath(Rectangle bounds, int radius)
        {
            var path = new GraphicsPath();
            int diameter = radius * 2;

            path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
            path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
            path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();

            return path;
        }

        /// <summary>
        /// Draws a subtle shadow effect for depth.
        /// </summary>
        public static void DrawShadow(Graphics g, Rectangle bounds, int cornerRadius)
        {
            var shadowBounds = new Rectangle(bounds.X, bounds.Y + 2, bounds.Width, bounds.Height - 2);

            using (var brush = new SolidBrush(Color.FromArgb(20, 0, 0, 0)))
            using (var path = GetRoundedRectanglePath(shadowBounds, cornerRadius))
            {
                g.FillPath(brush, path);
            }
        }

        /// <summary>
        /// Applies modern button styling with rounded corners.
        /// </summary>
        public static void ApplyModernButtonStyle(Button button, Color backgroundColor, Color textColor)
        {
            button.BackColor = backgroundColor;
            button.ForeColor = textColor;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            button.Cursor = Cursors.Hand;
            button.Paint += (sender, e) => PaintModernButton(sender as Button, e, backgroundColor);
        }

        /// <summary>
        /// Paints a button with rounded corners.
        /// </summary>
        private static void PaintModernButton(Button? button, PaintEventArgs e, Color baseColor)
        {
            if (button == null) return;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.Clear(button.BackColor);

            var buttonBounds = new Rectangle(0, 0, button.Width - 1, button.Height - 1);

            using (var brush = new SolidBrush(baseColor))
            using (var path = GetRoundedRectanglePath(buttonBounds, SmallCornerRadius))
            {
                e.Graphics.FillPath(brush, path);
            }

            // Draw text
            var textSize = e.Graphics.MeasureString(button.Text, button.Font);
            var textX = (button.Width - textSize.Width) / 2;
            var textY = (button.Height - textSize.Height) / 2;

            using (var brush = new SolidBrush(button.ForeColor))
            {
                e.Graphics.DrawString(button.Text, button.Font, brush, textX, textY);
            }
        }

        /// <summary>
        /// Sets up a sidebar button with appropriate styling and hover effects.
        /// </summary>
        public static void StyleSidebarButton(Button button, bool isActive = false)
        {
            button.BackColor = isActive ? AccentBlue : SidebarBackground;
            button.ForeColor = Color.White;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Font = new Font("Segoe UI", 10F, isActive ? FontStyle.Bold : FontStyle.Regular);
            button.TextAlign = ContentAlignment.MiddleLeft;
            button.Padding = new Padding(16, 0, 0, 0);
            button.Height = 48;
            button.Cursor = Cursors.Hand;

            button.MouseEnter += (s, e) =>
            {
                if (button.BackColor != AccentBlue)
                    button.BackColor = SidebarHover;
            };

            button.MouseLeave += (s, e) =>
            {
                if (button.BackColor != AccentBlue)
                    button.BackColor = SidebarBackground;
            };
        }

        /// <summary>
        /// Applies modern label styling for titles.
        /// </summary>
        public static void StyleTitleLabel(Label label, int fontSize = 32)
        {
            label.ForeColor = TextPrimary;
            label.Font = new Font("Segoe UI", fontSize, FontStyle.Bold);
            label.AutoSize = true;
        }

        /// <summary>
        /// Applies modern label styling for subtitles.
        /// </summary>
        public static void StyleSubtitleLabel(Label label)
        {
            label.ForeColor = TextSecondary;
            label.Font = new Font("Segoe UI", 14F, FontStyle.Regular);
            label.AutoSize = true;
        }

        /// <summary>
        /// Applies modern label styling for card titles.
        /// </summary>
        public static void StyleCardTitleLabel(Label label)
        {
            label.ForeColor = TextSecondary;
            label.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
            label.AutoSize = true;
        }

        /// <summary>
        /// Applies modern label styling for card values (large numbers).
        /// </summary>
        public static void StyleCardValueLabel(Label label, Color textColor = default)
        {
            label.ForeColor = textColor == default ? Color.White : textColor;
            label.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
            label.AutoSize = true;
        }

        /// <summary>
        /// Applies background color and styling to a panel for the page background.
        /// </summary>
        public static void StylePageBackground(Panel panel)
        {
            panel.BackColor = PageBackground;
        }

        #endregion
    }
}
