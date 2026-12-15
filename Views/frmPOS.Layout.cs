using System.Drawing.Drawing2D;
using InventoryAndSalesManagementSystem.Common;

namespace InventoryAndSalesManagementSystem
{
    // Point-of-Sale layout: white cards on a pale page, teal accents. All sizes are 96-dpi design
    // units run through S() so the layout holds at any display scaling. Only positions/styling
    // live here; behaviour stays in frmPOS.cs.
    public partial class frmPOS
    {
        private static readonly Color Teal = Color.FromArgb(15, 118, 110);
        private static readonly Color Ink = Color.FromArgb(17, 24, 39);
        private static readonly Color Muted = Color.FromArgb(107, 114, 128);
        private static readonly Color Line = Color.FromArgb(229, 231, 235);
        private static readonly Color Fog = Color.FromArgb(243, 244, 246);

        private readonly Panel _avatar = new() { BackColor = Color.White };
        private string _avatarInitials = "";
        private readonly Panel pnlCartEmpty = new() { BackColor = Color.White, Visible = true };
        private readonly Label _emptyIcon = new() { AutoSize = false, TextAlign = ContentAlignment.MiddleCenter };
        private readonly Label _emptyText = new() { AutoSize = false, TextAlign = ContentAlignment.MiddleCenter };

        private void ApplyReferenceLayout()
        {
            const int pageGap = 16;
            var page = ModernTheme.PageBackground;

            // ---------- Header ----------
            pnlPosHeader.Height = S(56);
            pnlPosHeader.Padding = new Padding(0, 0, 0, 1); // keep the docked name label off the bottom rule
            pnlPosHeader.SizeChanged += (s, e) => pnlPosHeader.Invalidate();
            var logo = new PictureBox { Size = new Size(S(34), S(34)), Location = new Point(S(20), S(11)), BackColor = Color.White };
            logo.Paint += (s, e) => Branding.DrawFit(e.Graphics, Branding.Mark, logo.ClientRectangle);
            pnlPosHeader.Controls.Add(logo);
            lblPosHeading.Location = new Point(S(64), (pnlPosHeader.Height - lblPosHeading.Height) / 2);
            lblPosHeading.Font = new Font("Segoe UI Semibold", 13F);
            lblCashierIdentity.Font = new Font("Segoe UI Semibold", 9F);
            lblCashierIdentity.Padding = new Padding(0, 0, S(24) + S(92), 0);

            // Opened from the dashboard this button goes back there; for a cashier it signs out.
            bool nested = Application.OpenForms.OfType<frmAdminDashboard>().Any();
            var btnLogout = new Button { Text = nested ? "Back" : "Logout", Name = "btnLogout", Size = new Size(S(80), S(32)), Font = new Font("Segoe UI Semibold", 9F), Anchor = AnchorStyles.Top | AnchorStyles.Right };
            if (nested) ModernTheme.MakeSecondary(btnLogout); else ModernTheme.MakeDanger(btnLogout);
            btnLogout.Location = new Point(pnlPosHeader.Width - S(20) - btnLogout.Width, (pnlPosHeader.Height - btnLogout.Height) / 2);
            btnLogout.Click += (s, e) => ConfirmLogout();
            pnlPosHeader.Controls.Add(btnLogout);
            btnLogout.BringToFront();

            _avatar.Size = new Size(S(30), S(30));
            _avatar.Paint += (s, e) =>
            {
                var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
                using var br = new SolidBrush(ModernTheme.PrimaryLight); g.FillEllipse(br, 0, 0, _avatar.Width - 1, _avatar.Height - 1);
                using var f = new Font("Segoe UI Semibold", 8F);
                TextRenderer.DrawText(g, _avatarInitials, f, new Rectangle(0, 0, _avatar.Width, _avatar.Height), Teal,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            };
            pnlPosHeader.Controls.Add(_avatar);
            _avatar.BringToFront();
            pnlPosHeader.SizeChanged += (s, e) => PositionAvatar();
            lblCashierIdentity.TextChanged += (s, e) => PositionAvatar();

            // ---------- Page / split ----------
            BackColor = page;
            splitContainerMain.BackColor = page;
            splitContainerMain.IsSplitterFixed = true;
            splitContainerMain.SplitterWidth = 1;
            pnlLeft.Padding = new Padding(S(pageGap), S(pageGap), S(8), S(pageGap));
            pnlRight.Padding = new Padding(S(8), S(pageGap), S(pageGap), S(pageGap));
            lblStockAlert.Font = new Font("Segoe UI Semibold", 9F);

            BuildLeftPane(page);
            BuildRightPane(page);
        }

        private void ConfirmLogout()
        {
            // With items in the cart, FrmPOS_FormClosing asks instead - never prompt twice.
            if (Application.OpenForms.OfType<frmAdminDashboard>().Any() || _cart.Count > 0 || Confirm("Are you sure you want to logout?"))
                Close();
        }

        private void PositionAvatar()
        {
            if (_avatar.Parent == null) return;
            var textW = TextRenderer.MeasureText(lblCashierIdentity.Text, lblCashierIdentity.Font).Width;
            _avatar.Visible = !string.IsNullOrEmpty(lblCashierIdentity.Text);
            int right = lblCashierIdentity.Right - lblCashierIdentity.Padding.Right;
            _avatar.Location = new Point(right - textW - S(10) - _avatar.Width, (pnlPosHeader.Height - _avatar.Height) / 2);
        }

        private void UpdateAvatar(string? fullName)
        {
            var parts = (fullName ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries);
            _avatarInitials = parts.Length == 0 ? "" :
                parts.Length == 1 ? parts[0][..1].ToUpper() : (parts[0][..1] + parts[^1][..1]).ToUpper();
            _avatar.Invalidate();
            PositionAvatar();
        }

        // White rounded card with a hairline border.
        private static Panel NewCard()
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

        // Thin separator drawn across the top of a panel.
        private static void TopRule(Panel p, int inset = 0)
        {
            p.Paint += (s, e) => { using var pen = new Pen(Line); e.Graphics.DrawLine(pen, inset, 0, p.Width - inset, 0); };
        }

        private static void Label_(Label l, string text, float size, Color color, FontStyle style = FontStyle.Regular, bool semibold = false)
        {
            l.Text = text;
            l.Font = new Font(semibold ? "Segoe UI Semibold" : "Segoe UI", size, style);
            l.ForeColor = color;
            l.BackColor = Color.Transparent;
        }

        private void StyleInput(Control c)
        {
            c.Font = new Font("Segoe UI", 9F);
        }

        // ================= LEFT: filters/search card, products card, recently sold card =================
        private void BuildLeftPane(Color page)
        {
            // ----- filter + search card -----
            pnlSearch.Visible = false;
            pnlFilters.Dock = DockStyle.Top;
            pnlFilters.Height = S(128) + S(12);
            pnlFilters.BackColor = page;
            pnlFilters.Controls.Clear();

            var card = NewCard();
            card.SetBounds(0, 0, 10, S(128));
            card.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlFilters.Controls.Add(card);
            pnlFilters.SizeChanged += (s, e) => card.Width = pnlFilters.Width;
            const int px = 16;

            Label_(lblCategory, "Category", 8F, Muted, semibold: true);
            lblCategory.AutoSize = true; lblCategory.Location = new Point(S(px), S(12));
            Label_(lblSupplier, "Supplier", 8F, Muted, semibold: true);
            lblSupplier.AutoSize = true; lblSupplier.Location = new Point(S(px + 182), S(12));
            foreach (var cb in new[] { cmbCategory, cmbSupplier }) { StyleInput(cb); cb.FlatStyle = FlatStyle.Standard; }
            cmbCategory.SetBounds(S(px), S(30), S(170), S(28));
            cmbSupplier.SetBounds(S(px + 182), S(30), S(200), S(28));
            btnApplyFilters.Text = "Apply"; btnApplyFilters.SetBounds(S(px + 396), S(29), S(66), S(32));
            btnResetFilters.Text = "Reset"; btnResetFilters.SetBounds(S(px + 396 + 74), S(29), S(66), S(32));

            txtBarcodeSearch.Font = new Font("Segoe UI", 9.5F);
            txtBarcodeSearch.PlaceholderText = "Search products...";
            txtBarcodeSearch.SetBounds(S(px), S(82), S(260), S(30));
            btnSearch.SetBounds(S(px + 268), S(81), S(66), S(32));
            btnClearSearch.SetBounds(S(px + 268 + 74), S(81), S(66), S(32));

            // segmented Name / Barcode / Code
            grpSearchMode.Visible = false;
            var seg = new Panel { BackColor = Fog };
            seg.SetBounds(S(px + 424), S(81), S(3 * 64 + 8), S(32));
            StyleSegmented(seg, new[] { rbName, rbBarcode, rbCode }, new[] { "Name", "Barcode", "Code" }, 64);
            foreach (var c in new Control[] { lblCategory, cmbCategory, lblSupplier, cmbSupplier, btnApplyFilters, btnResetFilters,
                                              txtBarcodeSearch, btnSearch, btnClearSearch, seg })
                card.Controls.Add(c);
            ModernTheme.MakePrimary(btnApplyFilters); ModernTheme.MakePrimary(btnSearch);
            foreach (var b in new[] { btnApplyFilters, btnResetFilters, btnSearch, btnClearSearch })
                b.Font = new Font("Segoe UI Semibold", 8.5F);

            // ----- products card -----
            pnlProducts.Padding = Padding.Empty;
            pnlProducts.BackColor = page;
            pnlProducts.Controls.Clear();
            var prodCard = NewCard();
            prodCard.Dock = DockStyle.Fill;
            prodCard.Padding = new Padding(1, 0, 1, 1);
            pnlProducts.Controls.Add(prodCard);

            var title = new Panel { Dock = DockStyle.Top, Height = S(44), BackColor = Color.White };
            Label_(lblProducts, "Products", 10F, Ink, semibold: true);
            lblProducts.Dock = DockStyle.None; lblProducts.AutoSize = true; lblProducts.Padding = Padding.Empty;
            lblProducts.Location = new Point(S(px), S(13));
            var hint = new Label { AutoSize = true };
            Label_(hint, "Click a product to add it  •  F2 search  •  F9 process sale", 8F, Muted);
            title.Controls.AddRange(new Control[] { lblProducts, hint });
            title.SizeChanged += (s, e) => hint.Location = new Point(title.Width - hint.Width - S(px), S(16));
            prodCard.Controls.Add(dgvProductTiles);
            prodCard.Controls.Add(title);
            StyleProductsGrid();

            // ----- recently sold card -----
            pnlRecentlySold.Padding = new Padding(0, S(12), 0, 0);
            pnlRecentlySold.BackColor = page;
            pnlRecentlySold.Height = S(152);
            pnlRecentlySold.Controls.Clear();
            var recent = NewCard(); recent.Dock = DockStyle.Fill; recent.Padding = new Padding(1);
            pnlRecentlySold.Controls.Add(recent);
            Label_(lblRecentlySold, "Recently Sold", 9F, Ink, semibold: true);
            lblRecentlySold.Dock = DockStyle.Top; lblRecentlySold.Height = S(34); lblRecentlySold.Padding = new Padding(S(px), S(10), 0, 0);
            lblRecentlySold.BackColor = Color.White;
            lstRecentlySold.BorderStyle = BorderStyle.None;
            lstRecentlySold.BackColor = Color.White;
            lstRecentlySold.ItemHeight = S(26);
            lstRecentlySold.Font = new Font("Segoe UI", 8.5F);
            lstRecentlySold.Dock = DockStyle.Fill;
            lstRecentlySold.IntegralHeight = false;
            recent.Controls.Add(lstRecentlySold);
            recent.Controls.Add(lblRecentlySold);

            // The products card sits between the filter card and recently-sold card; z-order for docking.
            pnlLeft.Controls.SetChildIndex(pnlProducts, 0);
        }

        private void StyleSegmented(Panel seg, RadioButton[] buttons, string[] labels, int unitWidth)
        {
            int pad = S(4);
            seg.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using var pen = new Pen(Line);
                using var path = ModernTheme.GetRoundedRectanglePath(new Rectangle(0, 0, seg.Width - 1, seg.Height - 1), 6);
                e.Graphics.DrawPath(pen, path);
            };
            for (int i = 0; i < buttons.Length; i++)
            {
                var rb = buttons[i];
                rb.Parent?.Controls.Remove(rb);
                rb.Appearance = Appearance.Button;
                rb.FlatStyle = FlatStyle.Flat;
                rb.FlatAppearance.BorderSize = 1;
                rb.FlatAppearance.BorderColor = Fog;
                rb.FlatAppearance.CheckedBackColor = Color.White;
                rb.FlatAppearance.MouseOverBackColor = Color.FromArgb(235, 237, 240);
                rb.BackColor = Fog;
                rb.ForeColor = Ink;
                rb.Font = new Font("Segoe UI Semibold", 8F);
                rb.TextAlign = ContentAlignment.MiddleCenter;
                rb.Text = labels[i];
                rb.Cursor = Cursors.Hand;
                rb.UseVisualStyleBackColor = false;
                rb.CheckedChanged += (s, e) =>
                {
                    var r = (RadioButton)s!;
                    r.FlatAppearance.BorderColor = r.Checked ? Teal : Fog;
                };
                rb.FlatAppearance.BorderColor = rb.Checked ? Teal : Fog;
                seg.Controls.Add(rb);
            }
            void Place()
            {
                int w = (seg.Width - 2 * pad) / buttons.Length;
                for (int i = 0; i < buttons.Length; i++)
                    buttons[i].SetBounds(pad + i * w, pad, w, seg.Height - 2 * pad);
            }
            seg.SizeChanged += (s, e) => Place();
            Place();
        }

        private void StyleProductsGrid()
        {
            var g = dgvProductTiles;
            g.BackgroundColor = Color.White;
            g.BorderStyle = BorderStyle.None;
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.White;
            g.ColumnHeadersHeight = S(34);
            g.RowTemplate.Height = S(32);
            g.ColumnHeadersDefaultCellStyle.BackColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Muted;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 7.5F);
            g.ColumnHeadersDefaultCellStyle.Padding = new Padding(S(16), 0, S(8), 0);
            g.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            g.DefaultCellStyle.Padding = new Padding(S(16), 0, S(8), 0);
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.AllowUserToResizeRows = false;

            colProductName.HeaderText = "PRODUCT NAME";
            colPrice.HeaderText = "PRICE"; colStock.HeaderText = "STOCK"; colCategory.HeaderText = "CATEGORY";
            colProductName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colPrice.AutoSizeMode = DataGridViewAutoSizeColumnMode.None; colPrice.Width = S(120);
            colStock.AutoSizeMode = DataGridViewAutoSizeColumnMode.None; colStock.Width = S(130);
            colCategory.AutoSizeMode = DataGridViewAutoSizeColumnMode.None; colCategory.Width = S(180);
            colPrice.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colPrice.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            colPrice.DefaultCellStyle.Padding = new Padding(S(8), 0, S(24), 0);
            colPrice.HeaderCell.Style.Padding = new Padding(S(8), 0, S(24), 0);
        }

        // ================= RIGHT: one cart + checkout card =================
        private void BuildRightPane(Color page)
        {
            pnlRight.BackColor = page; pnlRightScroll.BackColor = page;
            pnlRightScroll.Dock = DockStyle.Fill;
            pnlRightContent.BackColor = Color.White;
            pnlRightContent.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using var pen = new Pen(Line);
                using var path = ModernTheme.GetRoundedRectanglePath(new Rectangle(0, 0, pnlRightContent.Width - 1, pnlRightContent.Height - 1), 8);
                e.Graphics.DrawPath(pen, path);
            };
            pnlRightContent.Padding = new Padding(1);
            const int px = 16;

            // ----- header: Shopping | n items | Clear Cart -----
            pnlCartHeader.BackColor = Color.White; pnlCartHeader.Height = S(48);
            lblCartTitle.AutoSize = true; Label_(lblCartTitle, "Current Sale", 10.5F, Ink, semibold: true);
            lblCartTitle.Location = new Point(S(px), S(13));
            lblItemCount.AutoSize = true; Label_(lblItemCount, lblItemCount.Text, 8F, Muted);
            lblItemCount.Location = new Point(lblCartTitle.Right + S(8), S(17));
            lblCartTitle.SizeChanged += (s, e) => lblItemCount.Left = lblCartTitle.Right + S(8);
            btnClearCart.Font = new Font("Segoe UI Semibold", 8F);
            btnClearCart.Size = new Size(S(84), S(28));
            pnlCartHeader.SizeChanged += (s, e) => btnClearCart.Location = new Point(pnlCartHeader.Width - btnClearCart.Width - S(px), (pnlCartHeader.Height - btnClearCart.Height) / 2);
            btnClearCart.Location = new Point(S(300), S(10));

            // ----- cart grid + empty state -----
            var cg = dgvCart;
            cg.BackgroundColor = Color.White; cg.BorderStyle = BorderStyle.None;
            cg.AlternatingRowsDefaultCellStyle.BackColor = Color.White;
            cg.ColumnHeadersHeight = S(36); cg.RowTemplate.Height = S(34);
            cg.ColumnHeadersDefaultCellStyle.BackColor = Color.White;
            cg.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.White;
            cg.ColumnHeadersDefaultCellStyle.ForeColor = Muted;
            cg.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 7.5F);
            cg.ColumnHeadersDefaultCellStyle.Padding = new Padding(S(8), 0, S(4), 0);
            cg.DefaultCellStyle.Font = new Font("Segoe UI", 8.5F);
            cg.DefaultCellStyle.Padding = new Padding(S(8), 0, S(4), 0);
            cg.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            cg.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            cg.GridColor = Line;
            colCartProduct.HeaderText = "PRODUCT"; colCartPrice.HeaderText = "PRICE";
            colCartQty.HeaderText = "QTY"; colCartSubtotal.HeaderText = "SUBTOTAL";
            colCartProduct.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            foreach (var (col, w) in new (DataGridViewColumn, int)[] { (colCartPrice, 84), (colCartQty, 44), (colCartSubtotal, 88), (colCartRemove, 38) })
            {
                col.AutoSizeMode = DataGridViewAutoSizeColumnMode.None; col.Width = S(w);
            }
            colCartPrice.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colCartPrice.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            colCartSubtotal.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colCartSubtotal.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            colCartQty.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colCartQty.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colCartRemove.FlatStyle = FlatStyle.Flat;
            colCartRemove.DefaultCellStyle.ForeColor = ModernTheme.DangerText;
            colCartRemove.DefaultCellStyle.BackColor = Color.White;
            colCartRemove.DefaultCellStyle.Padding = Padding.Empty;

            pnlCartEmpty.Dock = DockStyle.Fill;
            pnlCartEmpty.Padding = new Padding(0, S(36), 0, 0);
            _emptyIcon.Font = ModernTheme.IconFont(22F); _emptyIcon.Text = ""; _emptyIcon.ForeColor = Color.FromArgb(209, 213, 219);
            Label_(_emptyText, "The cart is empty", 8.5F, Muted);
            _emptyIcon.BackColor = Color.White; _emptyText.BackColor = Color.White;
            pnlCartEmpty.Controls.AddRange(new Control[] { _emptyIcon, _emptyText });
            void CenterEmpty()
            {
                int mid = S(36) + (pnlCartEmpty.Height - S(36)) / 2;
                _emptyIcon.SetBounds(0, mid - S(34), pnlCartEmpty.Width, S(34));
                _emptyText.SetBounds(0, mid + S(4), pnlCartEmpty.Width, S(22));
            }
            pnlCartEmpty.SizeChanged += (s, e) => CenterEmpty();
            pnlRightContent.Controls.Add(pnlCartEmpty);
            pnlRightContent.Controls.SetChildIndex(pnlCartEmpty, 0);

            // ----- summary (discount + totals) -----
            pnlCartSummary.BackColor = Color.White; pnlCartSummary.Height = S(196);
            TopRule(pnlCartSummary);
            Label_(_lblDiscount, "Discount", 8.5F, Ink, semibold: true);
            _lblDiscount.Location = new Point(S(px), S(12));
            _cmbDiscountType.Font = new Font("Segoe UI", 9F);
            _cmbDiscountType.SetBounds(S(px), S(32), 10, S(28));
            _txtDiscountId.Font = new Font("Segoe UI", 9F);
            _txtDiscountId.SetBounds(S(px), S(64), 10, S(26));
            Label_(_lblDiscountHint, _lblDiscountHint.Text, 7.5F, Muted);
            _lblDiscountHint.Location = new Point(S(px), S(64));

            var rows = new (string cap, Label val, int y, Color capColor)[]
            {
                ("Subtotal", lblSubtotal, 94, Muted),
                ("Discount (-)", lblDiscountAmount, 112, ModernTheme.DangerText),
                ("VAT (15%)", lblTax, 130, Muted)
            };
            var captions = new List<Label>();
            foreach (var (cap, val, y, color) in rows)
            {
                var c = new Label { AutoSize = true, BackColor = Color.Transparent };
                Label_(c, cap, 8F, color); c.Location = new Point(S(px), S(y));
                pnlCartSummary.Controls.Add(c);
                val.AutoSize = false; val.TextAlign = ContentAlignment.MiddleRight; val.BackColor = Color.Transparent;
                val.Font = new Font("Segoe UI", 8F); val.ForeColor = color == Muted ? Ink : color;
                val.Height = S(18); val.Top = S(y);
            }
            var totalCap = new Label { AutoSize = true, BackColor = Color.Transparent };
            Label_(totalCap, "TOTAL", 9F, Ink, semibold: true); totalCap.Location = new Point(S(px), S(160));
            pnlCartSummary.Controls.Add(totalCap);
            lblTotal.AutoSize = false; lblTotal.TextAlign = ContentAlignment.MiddleRight; lblTotal.BackColor = Color.Transparent;
            lblTotal.Font = new Font("Segoe UI Semibold", 16F); lblTotal.ForeColor = Teal;
            lblTotal.Height = S(34); lblTotal.Top = S(152);
            lblSubtotal.Text = lblDiscountAmount.Text = lblTax.Text = lblTotal.Text = CurrencyFormatter.Format(0m);
            foreach (var l in new[] { lblSubtotal, lblDiscountAmount, lblTax, lblTotal }) l.BringToFront();
            pnlCartSummary.Paint += (s, e) =>
            {
                using var pen = new Pen(Line);
                e.Graphics.DrawLine(pen, S(px), S(150), pnlCartSummary.Width - S(px), S(150));
            };
            void LaySummary()
            {
                int w = pnlCartSummary.Width - 2 * S(px);
                _cmbDiscountType.Width = w; _txtDiscountId.Width = w;
                foreach (var l in new[] { lblSubtotal, lblDiscountAmount, lblTax, lblTotal })
                { l.Left = S(px) + S(110); l.Width = w - S(110); }
            }
            pnlCartSummary.SizeChanged += (s, e) => LaySummary();

            // ----- payment -----
            pnlPayment.BackColor = Color.White; pnlPayment.Height = S(160);
            TopRule(pnlPayment);
            Label_(lblPaymentMethod, "Payment Method", 8.5F, Ink, semibold: true);
            lblPaymentMethod.AutoSize = true; lblPaymentMethod.Location = new Point(S(px), S(12));
            grpPaymentMethod.Visible = false;
            var payseg = new Panel { BackColor = Fog };
            payseg.SetBounds(S(px), S(34), 10, S(34));
            rbMobileMoney.Text = "Mobile";
            StyleSegmented(payseg, new[] { rbCash, rbMobileMoney, rbCard }, new[] { "Cash", "Mobile", "Card" }, 100);
            pnlPayment.Controls.Add(payseg);
            foreach (var p in new[] { pnlCashPayment, pnlMoMoPayment, pnlCardPayment })
            { p.BackColor = Color.White; p.SetBounds(S(px), S(78), 10, S(72)); }
            foreach (var l in new Control[] { lblAmountReceived, lblChange, lblMoMoReference, lblMoMoProvider, lblCardReference, lblCardLastFour })
            { l.Font = new Font("Segoe UI", 8.5F); l.BackColor = Color.White; }
            lblAmountReceived.AutoSize = true; lblAmountReceived.Font = new Font("Segoe UI", 8F);
            lblAmountReceived.Location = new Point(0, S(8));
            numAmountReceived.Font = new Font("Segoe UI", 9F);
            numAmountReceived.SetBounds(S(104), S(4), S(80), S(28));
            numAmountReceived.TextAlign = HorizontalAlignment.Left;
            lblChange.AutoSize = false; lblChange.TextAlign = ContentAlignment.MiddleRight;
            lblChange.ForeColor = Teal; lblChange.Font = new Font("Segoe UI Semibold", 8.5F);
            lblChange.Height = S(24); lblChange.Top = S(6);
            int bx = 0;
            foreach (var b in new[] { btnQuick20, btnQuick50, btnQuick100 })
            {
                b.Font = new Font("Segoe UI Semibold", 8F); b.SetBounds(S(bx), S(42), S(44), S(28)); bx += 52;
            }
            // other payment panels: simple two-row forms
            lblMoMoReference.SetBounds(0, S(8), S(110), S(20)); txtMoMoReference.SetBounds(S(114), S(4), S(10), S(26));
            lblMoMoProvider.SetBounds(0, S(42), S(110), S(20)); cmbMoMoProvider.SetBounds(S(114), S(38), S(150), S(28));
            lblCardReference.SetBounds(0, S(8), S(110), S(20)); txtCardReference.SetBounds(S(114), S(4), S(10), S(26));
            lblCardLastFour.SetBounds(0, S(42), S(110), S(20)); txtCardLastFour.SetBounds(S(114), S(38), S(100), S(26));
            foreach (var t in new Control[] { txtMoMoReference, txtCardReference, txtCardLastFour, cmbMoMoProvider }) t.Font = new Font("Segoe UI", 9F);
            void LayPayment()
            {
                int w = pnlPayment.Width - 2 * S(px);
                payseg.Width = w;
                foreach (var p in new[] { pnlCashPayment, pnlMoMoPayment, pnlCardPayment }) p.Width = w;
                lblChange.Width = S(150); lblChange.Left = w - lblChange.Width;
                txtMoMoReference.Width = w - S(114); txtCardReference.Width = w - S(114);
            }
            pnlPayment.SizeChanged += (s, e) => LayPayment();

            // ----- actions -----
            pnlActions.BackColor = Color.White; pnlActions.Height = S(102);
            TopRule(pnlActions);
            var small = new[] { btnSuspendSale, btnQuickAdd, btnSuspendedSales, btnRefund };
            foreach (var b in small) b.Font = new Font("Segoe UI Semibold", 8F);
            btnProcessSale.Text = "✓  Process Sale";
            btnProcessSale.Font = new Font("Segoe UI Semibold", 11F);
            void LayActions()
            {
                int w = pnlActions.Width - 2 * S(px), gap = S(8), bw = (w - 3 * gap) / 4;
                for (int i = 0; i < small.Length; i++) small[i].SetBounds(S(px) + i * (bw + gap), S(14), bw, S(32));
                btnProcessSale.SetBounds(S(px), S(54), w, S(40));
            }
            pnlActions.SizeChanged += (s, e) => LayActions();

            // run once now and after the first real layout
            void All() { LaySummary(); LayPayment(); LayActions(); CenterEmpty(); }
            All();
            Shown += (s, e) => { All(); PositionAvatar(); };
        }
    }
}
