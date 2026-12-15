using System.Drawing.Drawing2D;

namespace InventoryAndSalesManagementSystem.Common
{
    /// <summary>
    /// Shared look for the small CRUD pop-ups (Categories, Suppliers): white page, small captions
    /// above inputs, teal/white/danger buttons and a bordered white grid card.
    /// </summary>
    public static class DialogTheme
    {
        private static readonly Color Ink = Color.FromArgb(17, 24, 39);
        private static readonly Color Muted = Color.FromArgb(107, 114, 128);
        private static readonly Color Line = Color.FromArgb(229, 231, 235);

        public static int Scale(Control c, int v) => (int)Math.Round(v * c.DeviceDpi / 96f);

        /// <summary>
        /// For dialogs built in code with 96-DPI coordinates: scales the finished form (positions,
        /// sizes, padding) to the display. Call once, after every control has been added.
        /// </summary>
        public static void ScaleForDpi(Form form)
        {
            form.SuspendLayout();
            form.AutoScaleDimensions = new SizeF(96F, 96F);
            form.AutoScaleMode = AutoScaleMode.Dpi;
            form.ResumeLayout(false);
            form.PerformLayout();
        }

        public static void Caption(Label l, string text, int x, int y, Control scaleBy)
        {
            l.AutoSize = true; l.Text = text; l.ForeColor = Ink; l.BackColor = Color.White;
            l.Font = new Font("Segoe UI Semibold", 8.5F);
            l.Location = new Point(Scale(scaleBy, x), Scale(scaleBy, y));
        }

        public static void Input(TextBox t, int x, int y, int w, Control scaleBy)
        {
            t.Font = new Font("Segoe UI", 9.5F);
            t.SetBounds(Scale(scaleBy, x), Scale(scaleBy, y), Scale(scaleBy, w), Scale(scaleBy, 28));
        }

        public static void ActionButton(Button b, int x, int y, Control scaleBy)
        {
            b.Font = new Font("Segoe UI Semibold", 8.5F);
            b.SetBounds(Scale(scaleBy, x), Scale(scaleBy, y), Scale(scaleBy, 68), Scale(scaleBy, 30));
        }

        /// <summary>Wraps a grid in a white rounded card and styles it with small grey headers.</summary>
        public static Panel GridCard(DataGridView g, Control scaleBy)
        {
            var card = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(1) };
            card.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using var pen = new Pen(Line);
                using var path = ModernTheme.GetRoundedRectanglePath(new Rectangle(0, 0, card.Width - 1, card.Height - 1), 8);
                e.Graphics.DrawPath(pen, path);
            };
            g.Parent?.Controls.Remove(g);
            g.Dock = DockStyle.Fill;
            card.Controls.Add(g);

            StyleGrid(g, scaleBy);
            return card;
        }

        /// <summary>White grid with small grey uppercase headers and hairline row separators.</summary>
        public static void StyleGrid(DataGridView g, Control scaleBy)
        {
            g.BorderStyle = BorderStyle.None; g.BackgroundColor = Color.White;
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.White;
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.ColumnHeadersHeight = Scale(scaleBy, 32);
            g.RowTemplate.Height = Scale(scaleBy, 32);
            g.ColumnHeadersDefaultCellStyle.BackColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Muted;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 7.5F);
            g.ColumnHeadersDefaultCellStyle.Padding = new Padding(Scale(scaleBy, 12), 0, Scale(scaleBy, 6), 0);
            g.DefaultCellStyle.Font = new Font("Segoe UI", 8.5F);
            g.DefaultCellStyle.Padding = new Padding(Scale(scaleBy, 12), 0, Scale(scaleBy, 6), 0);
            g.GridColor = Line;
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            g.AllowUserToResizeRows = false;
            foreach (DataGridViewColumn c in g.Columns) c.HeaderText = c.HeaderText.ToUpperInvariant();
        }
    }
}