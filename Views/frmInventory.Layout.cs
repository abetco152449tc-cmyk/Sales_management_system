using System.Drawing.Drawing2D;
using InventoryAndSalesManagementSystem.Common;

namespace InventoryAndSalesManagementSystem
{
    // Inventory screen layout: white cards on a pale page, teal accents, pill badges in the grid.
    // Sizes are 96-dpi design units passed through S() so everything fits at any display scaling.
    public partial class frmInventory
    {
        private static readonly Color Teal = Color.FromArgb(15, 118, 110);
        private static readonly Color Ink = Color.FromArgb(17, 24, 39);
        private static readonly Color Muted = Color.FromArgb(107, 114, 128);
        private static readonly Color Line = Color.FromArgb(229, 231, 235);

        private int S(int v) => (int)Math.Round(v * DeviceDpi / 96f);

        private Panel NewCard()
        {
            var p = new Panel { BackColor = Color.White };
            p.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using var pen = new Pen(Line);
                using var path = ModernTheme.GetRoundedRectanglePath(new Rectangle(0, 0, p.Width - 1, p.Height - 1), 8);
                e.Graphics.DrawPath(pen, path);
            };
            return p;
        }

        private static void TopRule(Control p)
        {
            p.Paint += (s, e) => { using var pen = new Pen(Line); e.Graphics.DrawLine(pen, 0, 0, p.Width, 0); };
        }

        private static void Cap(Label l, string text, float size, Color color, bool semibold = false)
        {
            l.AutoSize = true; l.Text = text; l.ForeColor = color; l.BackColor = Color.Transparent;
            l.Font = new Font(semibold ? "Segoe UI Semibold" : "Segoe UI", size);
        }

        private void ApplyReferenceLayout()
        {
            var page = ModernTheme.PageBackground;
            const int px = 16;

            // ---------- header: logo + title + subtitle ----------
            pnlHeader.Height = S(64);
            var logo = new PictureBox { Size = new Size(S(34), S(34)), Location = new Point(S(20), S(15)), BackColor = Color.White };
            logo.Paint += (s, e) => Branding.DrawFit(e.Graphics, Branding.Mark, logo.ClientRectangle);
            pnlHeader.Controls.Add(logo);
            Cap(lblPageTitle, "Inventory", 13F, Ink, true);
            lblPageTitle.Location = new Point(S(64), S(10));
            Cap(lblPageSubtitle, "Manage products, stock, and inventory", 8F, Muted);
            lblPageSubtitle.Location = new Point(S(65), S(38));

            // ---------- sidebar ----------
            pnlSidebar.Width = S(190);
            btnSidebarBatches.Text = "Audit Report";
            btnSidebarProducts.BackColor = Teal; // Products is the open page

            // ---------- page ----------
            pnlMainContent.BackColor = page;
            pnlMainContent.Padding = new Padding(S(20), S(16), S(20), S(8));

            BuildFiltersCard(page);
            BuildProductsCard(page);
            StyleActionsRow(page);
            StyleDetailsCard(page);
            StyleFooter();
        }

        // ---------------- search + filters ----------------
        private void BuildFiltersCard(Color page)
        {
            const int px = 16;
            pnlSearch.BackColor = page; pnlSearch.Padding = Padding.Empty;
            pnlSearch.Height = S(112) + S(12);
            var card = NewCard();
            card.Location = Point.Empty; card.Height = S(112);
            card.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            card.Width = pnlSearch.Width;
            pnlSearch.SizeChanged += (s, e) => card.Width = pnlSearch.Width;
            pnlSearch.Controls.Add(card);

            lblSearch.Visible = false;
            // Filters apply as you type / pick, so no "Apply" button; advanced search and expiry
            // tracking don't exist, so their controls aren't shown at all.
            foreach (var c in new Control[] { btnAdvancedSearch, btnApplyFilters, chkExpiringSoon }) c.Visible = false;
            foreach (var c in new Control[] { txtSearch, btnSearch, lblCategory, cmbCategory, lblSupplier, cmbSupplier,
                                              lblStatus, cmbStatus, chkLowStock, chkFlaggedForReview,
                                              btnClearFilters, pnlMessage, progressBar })
                card.Controls.Add(c);

            txtSearch.Font = new Font("Segoe UI", 9.5F);
            txtSearch.PlaceholderText = "Search by name, code, or barcode...";
            txtSearch.SetBounds(S(px), S(16), S(420), S(30));
            btnSearch.SetBounds(S(px + 430), S(15), S(76), S(32));
            btnClearFilters.SetBounds(S(px + 514), S(15), S(100), S(32));
            foreach (var b in new[] { btnSearch, btnClearFilters }) b.Font = new Font("Segoe UI Semibold", 8.5F);

            var capFont = 8F;
            Cap(lblCategory, "Category", capFont, Muted, true); lblCategory.Location = new Point(S(px), S(54));
            Cap(lblSupplier, "Supplier", capFont, Muted, true); lblSupplier.Location = new Point(S(px + 190), S(54));
            Cap(lblStatus, "Status", capFont, Muted, true); lblStatus.Location = new Point(S(px + 400), S(54));
            foreach (var cb in new[] { cmbCategory, cmbSupplier, cmbStatus }) cb.Font = new Font("Segoe UI", 9F);
            cmbCategory.SetBounds(S(px), S(73), S(180), S(28));
            cmbSupplier.SetBounds(S(px + 190), S(73), S(200), S(28));
            cmbStatus.SetBounds(S(px + 400), S(73), S(100), S(28));
            int cx = px + 518;
            foreach (var chk in new[] { chkLowStock, chkFlaggedForReview })
            {
                chk.AutoSize = true; chk.Font = new Font("Segoe UI", 8.5F); chk.ForeColor = Muted; chk.BackColor = Color.White;
                chk.Location = new Point(S(cx), S(76));
                cx += 104;
            }

            pnlMessage.SetBounds(S(px + 630), S(14), S(440), S(34));
            progressBar.SetBounds(S(px + 630), S(28), S(160), S(6));
        }

        // ---------------- products card ----------------
        private void BuildProductsCard(Color page)
        {
            const int px = 16;
            pnlProductList.Dock = DockStyle.Fill;
            pnlProductList.Padding = new Padding(0, 0, 0, S(12));
            pnlProductList.BackColor = page;
            pnlProductList.Controls.Clear();

            var card = NewCard(); card.Dock = DockStyle.Fill; card.Padding = new Padding(1);
            pnlProductList.Controls.Add(card);

            // title row
            var title = new Panel { Dock = DockStyle.Top, Height = S(42), BackColor = Color.White };
            Cap(lblProducts, "Products", 10F, Ink, true);
            lblProducts.Location = new Point(S(px), S(12));
            var hint = new Label(); Cap(hint, "Select a row to see its details", 8F, Muted);
            title.Controls.AddRange(new Control[] { lblProducts, hint });
            title.SizeChanged += (s, e) => hint.Location = new Point(title.Width - hint.Width - S(px), S(15));

            // pagination row (inside the card)
            pnlPagination.Dock = DockStyle.Bottom; pnlPagination.Height = S(52); pnlPagination.BackColor = Color.White;
            pnlPagination.Padding = Padding.Empty;
            TopRule(pnlPagination);
            foreach (var c in new Control[] { lblPageSize, numPageSize, btnPrevPage, btnNextPage }) c.Visible = false;
            pnlPagination.Height = S(38);
            Cap(lblPageInfo, lblPageInfo.Text, 8F, Muted); lblPageInfo.Location = new Point(S(px), S(11));

            card.Controls.Add(dgvProducts);
            card.Controls.Add(pnlPagination);
            card.Controls.Add(title);
            StyleProductsGrid();
        }

        private void StyleProductsGrid()
        {
            var g = dgvProducts;
            g.BorderStyle = BorderStyle.None; g.BackgroundColor = Color.White;
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.White;
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.ColumnHeadersHeight = S(34);
            g.RowTemplate.Height = S(34);
            g.ColumnHeadersDefaultCellStyle.BackColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Muted;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 7.5F);
            g.ColumnHeadersDefaultCellStyle.Padding = new Padding(S(16), 0, S(8), 0);
            g.DefaultCellStyle.Font = new Font("Segoe UI", 8.5F);
            g.DefaultCellStyle.ForeColor = Ink;
            g.DefaultCellStyle.Padding = new Padding(S(16), 0, S(8), 0);
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.AllowUserToResizeRows = false;
            g.RowHeadersVisible = false;

            foreach (var (name, text) in new[] { ("ProductCode", "CODE"), ("ProductName", "NAME"), ("Category", "CATEGORY"),
                                                 ("CurrentStock", "STOCK"), ("SellingPrice", "PRICE"), ("Status", "STATUS") })
                g.Columns[name].HeaderText = text;
            g.Columns["ProductCode"].DefaultCellStyle.ForeColor = Teal;
            g.Columns["ProductName"].DefaultCellStyle.Font = new Font("Segoe UI Semibold", 8.5F);
            g.Columns["Category"].DefaultCellStyle.ForeColor = Muted;
            foreach (var n in new[] { "CurrentStock", "SellingPrice" })
            {
                g.Columns[n].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                g.Columns[n].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            g.Columns["Status"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            g.Columns["CurrentStock"].DefaultCellStyle.Padding = new Padding(S(8), 0, S(24), 0);
            g.Columns["CurrentStock"].HeaderCell.Style.Padding = new Padding(S(8), 0, S(24), 0);
            g.Columns["SellingPrice"].DefaultCellStyle.Padding = new Padding(S(8), 0, S(24), 0);
            g.Columns["SellingPrice"].HeaderCell.Style.Padding = new Padding(S(8), 0, S(24), 0);
            g.CellPainting += ProductsGrid_CellPainting;
        }

        // Stock and Status are drawn as rounded pill badges.
        private void ProductsGrid_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.Value == null) return;
            string col = dgvProducts.Columns[e.ColumnIndex].Name;
            if (col != "CurrentStock" && col != "Status") return;

            Color back, fore; string text = e.Value.ToString() ?? "";
            if (col == "Status")
            {
                bool active = text == "Active";
                back = active ? Color.FromArgb(220, 252, 231) : Color.FromArgb(243, 244, 246);
                fore = active ? Color.FromArgb(22, 101, 52) : Muted;
            }
            else
            {
                var p = dgvProducts.Rows[e.RowIndex].Tag is int id ? _currentProducts.FirstOrDefault(x => x.ProductID == id) : null;
                if (p != null && p.CurrentStock <= 0) { back = Color.FromArgb(254, 226, 226); fore = Color.FromArgb(185, 28, 28); }
                else if (p != null && p.CurrentStock <= p.ReorderLevel) { back = Color.FromArgb(254, 243, 199); fore = Color.FromArgb(180, 83, 9); }
                else return; // healthy stock: plain number, default painting
            }

            e.Paint(e.CellBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.Border | DataGridViewPaintParts.SelectionBackground);
            using var f = new Font("Segoe UI Semibold", col == "Status" ? 7.5F : 8F);
            var size = TextRenderer.MeasureText(e.Graphics!, text, f, Size.Empty, TextFormatFlags.NoPadding);
            int w = size.Width + S(16), h = S(20);
            int x = col == "Status" ? e.CellBounds.Left + S(16) : e.CellBounds.Right - S(24) - w;
            var r = new Rectangle(x, e.CellBounds.Top + (e.CellBounds.Height - h) / 2, w, h);
            e.Graphics!.SmoothingMode = SmoothingMode.AntiAlias;
            using (var path = ModernTheme.GetRoundedRectanglePath(r, h / 2))
            using (var br = new SolidBrush(back)) e.Graphics.FillPath(br, path);
            TextRenderer.DrawText(e.Graphics, text, f, r, fore,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            e.Handled = true;
        }

        // ---------------- actions row ----------------
        private void StyleActionsRow(Color page)
        {
            pnlActions.Dock = DockStyle.Bottom; pnlActions.Height = S(52);
            pnlActions.BackColor = page; pnlActions.Padding = Padding.Empty;
            btnAddProduct.Text = "+  Add"; btnEditProduct.Text = "✎  Edit"; btnDeleteProduct.Text = "Deactivate";
            btnPrintBarcodes.Visible = false; // barcode label printing isn't built
            var row = new[] { btnAddProduct, btnEditProduct, btnDeleteProduct, btnBulkImport, btnExport };
            btnBulkImport.Text = "Import"; btnExport.Text = "Export";
            int x = 0;
            foreach (var b in row)
            {
                b.Font = new Font("Segoe UI Semibold", 8.5F);
                b.SetBounds(S(x), S(8), S(b == btnDeleteProduct ? 96 : 84), S(34));
                x += (b == btnDeleteProduct ? 96 : 84) + 8;
            }
            btnRefresh.Font = new Font("Segoe UI Semibold", 8.5F);
            btnRefresh.Size = new Size(S(84), S(34));
            btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            void PlaceRefresh() => btnRefresh.Location = new Point(pnlActions.Width - btnRefresh.Width, S(8));
            pnlActions.SizeChanged += (s, e) => PlaceRefresh(); PlaceRefresh();
        }

        // ---------------- details card ----------------
        private void StyleDetailsCard(Color page)
        {
            pnlProductDetails.Dock = DockStyle.Bottom; pnlProductDetails.Height = S(118);
            pnlProductDetails.BackColor = page; pnlProductDetails.Padding = Padding.Empty;
            var card = pnlProductDetails.Controls.OfType<Panel>().FirstOrDefault();
            if (card == null) return;
            card.BorderStyle = BorderStyle.None;
            card.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using var pen = new Pen(Line);
                using var path = ModernTheme.GetRoundedRectanglePath(new Rectangle(0, 0, card.Width - 1, card.Height - 1), 8);
                e.Graphics.DrawPath(pen, path);
            };
            foreach (var l in card.Controls.OfType<Label>())
            {
                if (l.Text == "Product Details") { l.Font = new Font("Segoe UI Semibold", 9F); l.ForeColor = Ink; l.Location = new Point(S(16), S(12)); }
                else { l.Font = new Font("Segoe UI", 8F); l.ForeColor = Muted; l.Location = new Point(S(17), S(36)); }
            }
            _detailValuesPanel.Location = new Point(S(16), S(36));
            _detailValuesPanel.Size = new Size(S(1170), S(72));
            _detailValuesPanel.BackColor = Color.White;
        }

        // ---------------- footer ----------------
        // The old bottom strip is folded into the toolbar and header so the table gets the height.
        private void StyleFooter()
        {
            pnlFooter.Visible = false;

            btnDuplicate.Text = "Duplicate"; btnDuplicate.Font = new Font("Segoe UI Semibold", 8.5F);
            btnDuplicate.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _btnStock.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _btnStock.Font = new Font("Segoe UI Semibold", 8.5F);
            ModernTheme.MakePrimary(_btnStock);
            pnlActions.Controls.Add(btnDuplicate);
            pnlActions.Controls.Add(_btnStock);
            btnDuplicate.SetBounds(btnExport.Right + S(8), S(8), S(90), S(34));
            _btnStock.SetBounds(btnDuplicate.Right + S(8), S(8), S(146), S(34));

            btnCancel.Text = Application.OpenForms.OfType<frmAdminDashboard>().Any() ? "Back" : "Logout";
            if (btnCancel.Text == "Back") ModernTheme.MakeSecondary(btnCancel);
            btnCancel.Font = new Font("Segoe UI Semibold", 8.5F);
            btnCancel.Size = new Size(S(84), S(34));
            btnCancel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pnlHeader.Controls.Add(btnCancel);
            btnCancel.BringToFront();
            void PlaceClose() => btnCancel.Location = new Point(pnlHeader.Width - btnCancel.Width - S(20), (pnlHeader.Height - btnCancel.Height) / 2);
            pnlHeader.SizeChanged += (s, e) => PlaceClose(); PlaceClose();
        }
    }
}
