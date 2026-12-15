using InventoryAndSalesManagementSystem.Common;

namespace InventoryAndSalesManagementSystem
{
    partial class frmReports
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            DataGridViewCellStyle rightAligned = new DataGridViewCellStyle();
            rightAligned.Alignment = DataGridViewContentAlignment.MiddleRight;
            pnlHeader = new Panel();
            lblTitle = new Label();
            lblSubtitle = new Label();
            pnlFilter = new Panel();
            _btnExport = new Button();
            _range = new DateRangeFilter(ReportPeriod.ThisMonth);
            pnlSummary = new Panel();
            _lblSummary = new Label();
            _tabs = new TabControl();
            tabSales = new TabPage();
            dgvSales = new DataGridView();
            pnlDetail = new Panel();
            dgvItems = new DataGridView();
            pnlDetailHeader = new Panel();
            lblDetailHeader = new Label();
            _btnReceipt = new Button();
            tabTop = new TabPage();
            dgvTop = new DataGridView();
            pnlTopBar = new Panel();
            _lblBasisNote = new Label();
            flowBasis = new FlowLayoutPanel();
            lblRankBy = new Label();
            _cmbBasis = new ComboBox();
            colSaleDate = new DataGridViewTextBoxColumn();
            colSaleCode = new DataGridViewTextBoxColumn();
            colSaleCashier = new DataGridViewTextBoxColumn();
            colSaleTotal = new DataGridViewTextBoxColumn();
            colSalePayment = new DataGridViewTextBoxColumn();
            colSaleStatus = new DataGridViewTextBoxColumn();
            colItemProduct = new DataGridViewTextBoxColumn();
            colItemQty = new DataGridViewTextBoxColumn();
            colItemPrice = new DataGridViewTextBoxColumn();
            colItemTotal = new DataGridViewTextBoxColumn();
            colTopRank = new DataGridViewTextBoxColumn();
            colTopProduct = new DataGridViewTextBoxColumn();
            colTopQty = new DataGridViewTextBoxColumn();
            colTopAmount = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvSales).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvItems).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvTop).BeginInit();
            pnlHeader.SuspendLayout();
            pnlFilter.SuspendLayout();
            pnlSummary.SuspendLayout();
            _tabs.SuspendLayout();
            tabSales.SuspendLayout();
            pnlDetail.SuspendLayout();
            pnlDetailHeader.SuspendLayout();
            tabTop.SuspendLayout();
            pnlTopBar.SuspendLayout();
            flowBasis.SuspendLayout();
            SuspendLayout();
            //
            // pnlHeader
            //
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1000, 70);
            pnlHeader.TabIndex = 3;
            //
            // lblTitle
            //
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI Semibold", 15F);
            lblTitle.Location = new Point(20, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "Reports";
            //
            // lblSubtitle
            //
            lblSubtitle.AutoSize = true;
            lblSubtitle.Location = new Point(22, 40);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Text = "Sales history and top-selling products";
            //
            // pnlFilter
            //
            pnlFilter.BackColor = Color.White;
            pnlFilter.Controls.Add(_btnExport);
            pnlFilter.Controls.Add(_range);
            pnlFilter.Dock = DockStyle.Top;
            pnlFilter.Name = "pnlFilter";
            pnlFilter.Padding = new Padding(14, 8, 14, 4);
            pnlFilter.Size = new Size(1000, 50);
            pnlFilter.TabIndex = 2;
            //
            // _btnExport
            //
            _btnExport.Dock = DockStyle.Right;
            _btnExport.Name = "_btnExport";
            _btnExport.Size = new Size(110, 38);
            _btnExport.TabIndex = 1;
            _btnExport.Text = "Export CSV";
            //
            // _range
            //
            _range.Dock = DockStyle.Left;
            _range.Name = "_range";
            _range.TabIndex = 0;
            //
            // pnlSummary
            //
            pnlSummary.Controls.Add(_lblSummary);
            pnlSummary.Dock = DockStyle.Top;
            pnlSummary.Name = "pnlSummary";
            pnlSummary.Padding = new Padding(14, 0, 14, 0);
            pnlSummary.Size = new Size(1000, 34);
            pnlSummary.TabIndex = 1;
            //
            // _lblSummary
            //
            _lblSummary.Dock = DockStyle.Fill;
            _lblSummary.Font = new Font("Segoe UI Semibold", 10F);
            _lblSummary.Name = "_lblSummary";
            _lblSummary.TextAlign = ContentAlignment.MiddleLeft;
            //
            // _tabs
            //
            _tabs.Controls.Add(tabSales);
            _tabs.Controls.Add(tabTop);
            _tabs.Dock = DockStyle.Fill;
            _tabs.Name = "_tabs";
            _tabs.SelectedIndex = 0;
            _tabs.TabIndex = 0;
            //
            // tabSales
            //
            tabSales.Controls.Add(dgvSales);
            tabSales.Controls.Add(pnlDetail);
            tabSales.Name = "tabSales";
            tabSales.Text = "Sales";
            //
            // dgvSales
            //
            dgvSales.AllowUserToAddRows = false;
            dgvSales.AllowUserToDeleteRows = false;
            dgvSales.AllowUserToResizeRows = false;
            dgvSales.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSales.Dock = DockStyle.Fill;
            dgvSales.MultiSelect = false;
            dgvSales.Name = "dgvSales";
            dgvSales.ReadOnly = true;
            dgvSales.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSales.TabIndex = 0;
            dgvSales.Columns.AddRange(new DataGridViewColumn[] { colSaleDate, colSaleCode, colSaleCashier, colSaleTotal, colSalePayment, colSaleStatus });
            //
            // pnlDetail
            //
            pnlDetail.Controls.Add(dgvItems);
            pnlDetail.Controls.Add(pnlDetailHeader);
            pnlDetail.Dock = DockStyle.Bottom;
            pnlDetail.Name = "pnlDetail";
            pnlDetail.Size = new Size(992, 230);
            pnlDetail.TabIndex = 1;
            //
            // dgvItems
            //
            dgvItems.AllowUserToAddRows = false;
            dgvItems.AllowUserToDeleteRows = false;
            dgvItems.AllowUserToResizeRows = false;
            dgvItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvItems.Dock = DockStyle.Fill;
            dgvItems.MultiSelect = false;
            dgvItems.Name = "dgvItems";
            dgvItems.ReadOnly = true;
            dgvItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvItems.TabIndex = 0;
            dgvItems.Columns.AddRange(new DataGridViewColumn[] { colItemProduct, colItemQty, colItemPrice, colItemTotal });
            //
            // pnlDetailHeader
            //
            pnlDetailHeader.BackColor = Color.FromArgb(249, 250, 251);
            pnlDetailHeader.Controls.Add(lblDetailHeader);
            pnlDetailHeader.Controls.Add(_btnReceipt);
            pnlDetailHeader.Dock = DockStyle.Top;
            pnlDetailHeader.Name = "pnlDetailHeader";
            pnlDetailHeader.Padding = new Padding(8, 4, 8, 4);
            pnlDetailHeader.Size = new Size(992, 38);
            pnlDetailHeader.TabIndex = 1;
            //
            // lblDetailHeader
            //
            lblDetailHeader.Dock = DockStyle.Fill;
            lblDetailHeader.Font = new Font("Segoe UI Semibold", 9.5F);
            lblDetailHeader.Name = "lblDetailHeader";
            lblDetailHeader.Text = "Line items — select a sale above to view its items";
            lblDetailHeader.TextAlign = ContentAlignment.MiddleLeft;
            //
            // _btnReceipt
            //
            _btnReceipt.Dock = DockStyle.Right;
            _btnReceipt.Enabled = false;
            _btnReceipt.Name = "_btnReceipt";
            _btnReceipt.Size = new Size(170, 30);
            _btnReceipt.TabIndex = 0;
            _btnReceipt.Text = "View / Print Receipt";
            //
            // tabTop
            //
            tabTop.Controls.Add(dgvTop);
            tabTop.Controls.Add(pnlTopBar);
            tabTop.Name = "tabTop";
            tabTop.Text = "Top Products";
            //
            // dgvTop
            //
            dgvTop.AllowUserToAddRows = false;
            dgvTop.AllowUserToDeleteRows = false;
            dgvTop.AllowUserToResizeRows = false;
            dgvTop.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTop.Dock = DockStyle.Fill;
            dgvTop.MultiSelect = false;
            dgvTop.Name = "dgvTop";
            dgvTop.ReadOnly = true;
            dgvTop.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTop.TabIndex = 0;
            dgvTop.Columns.AddRange(new DataGridViewColumn[] { colTopRank, colTopProduct, colTopQty, colTopAmount });
            //
            // pnlTopBar
            //
            pnlTopBar.BackColor = Color.White;
            pnlTopBar.Controls.Add(_lblBasisNote);
            pnlTopBar.Controls.Add(flowBasis);
            pnlTopBar.Dock = DockStyle.Top;
            pnlTopBar.Name = "pnlTopBar";
            pnlTopBar.Padding = new Padding(12, 8, 12, 4);
            pnlTopBar.Size = new Size(992, 84);
            pnlTopBar.TabIndex = 1;
            //
            // _lblBasisNote
            //
            _lblBasisNote.Dock = DockStyle.Fill;
            _lblBasisNote.Name = "_lblBasisNote";
            _lblBasisNote.TextAlign = ContentAlignment.MiddleLeft;
            //
            // flowBasis
            //
            flowBasis.Controls.Add(lblRankBy);
            flowBasis.Controls.Add(_cmbBasis);
            flowBasis.Dock = DockStyle.Top;
            flowBasis.Name = "flowBasis";
            flowBasis.Size = new Size(968, 32);
            flowBasis.TabIndex = 0;
            flowBasis.WrapContents = false;
            //
            // lblRankBy
            //
            lblRankBy.AutoSize = true;
            lblRankBy.Margin = new Padding(0, 7, 8, 0);
            lblRankBy.Name = "lblRankBy";
            lblRankBy.Text = "Rank products by:";
            //
            // _cmbBasis
            //
            _cmbBasis.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbBasis.Margin = new Padding(0, 3, 0, 0);
            _cmbBasis.Name = "_cmbBasis";
            _cmbBasis.Size = new Size(210, 28);
            _cmbBasis.TabIndex = 0;
            //
            // columns
            //
            colSaleDate.HeaderText = "Date";
            colSaleDate.Name = "Date";
            colSaleDate.FillWeight = 110F;
            colSaleDate.MinimumWidth = 138;
            colSaleCode.HeaderText = "Transaction";
            colSaleCode.Name = "Code";
            colSaleCode.FillWeight = 140F;
            colSaleCode.MinimumWidth = 190;
            colSaleCashier.HeaderText = "Cashier";
            colSaleCashier.Name = "Cashier";
            colSaleCashier.FillWeight = 150F;
            colSaleTotal.HeaderText = "Total";
            colSaleTotal.Name = "Total";
            colSaleTotal.FillWeight = 90F;
            colSaleTotal.DefaultCellStyle = rightAligned;
            colSalePayment.HeaderText = "Payment";
            colSalePayment.Name = "Payment";
            colSaleStatus.HeaderText = "Status";
            colSaleStatus.Name = "Status";
            colItemProduct.HeaderText = "Product";
            colItemProduct.Name = "Product";
            colItemProduct.FillWeight = 240F;
            colItemQty.HeaderText = "Qty";
            colItemQty.Name = "Qty";
            colItemQty.FillWeight = 60F;
            colItemQty.DefaultCellStyle = rightAligned;
            colItemPrice.HeaderText = "Unit Price";
            colItemPrice.Name = "UnitPrice";
            colItemPrice.DefaultCellStyle = rightAligned;
            colItemTotal.HeaderText = "Line Total";
            colItemTotal.Name = "LineTotal";
            colItemTotal.DefaultCellStyle = rightAligned;
            colTopRank.HeaderText = "#";
            colTopRank.Name = "Rank";
            colTopRank.FillWeight = 30F;
            colTopProduct.HeaderText = "Product";
            colTopProduct.Name = "Product";
            colTopProduct.FillWeight = 260F;
            colTopQty.HeaderText = "Quantity sold (units)";
            colTopQty.Name = "Qty";
            colTopQty.DefaultCellStyle = rightAligned;
            colTopAmount.HeaderText = "Sales amount";
            colTopAmount.Name = "Amount";
            colTopAmount.DefaultCellStyle = rightAligned;
            //
            // frmReports
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(1000, 660);
            Controls.Add(_tabs);
            Controls.Add(pnlSummary);
            Controls.Add(pnlFilter);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 9.5F);
            MinimumSize = new Size(820, 520);
            Name = "frmReports";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Reports";
            ((System.ComponentModel.ISupportInitialize)dgvSales).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvItems).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvTop).EndInit();
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlFilter.ResumeLayout(false);
            pnlSummary.ResumeLayout(false);
            _tabs.ResumeLayout(false);
            tabSales.ResumeLayout(false);
            pnlDetail.ResumeLayout(false);
            pnlDetailHeader.ResumeLayout(false);
            tabTop.ResumeLayout(false);
            pnlTopBar.ResumeLayout(false);
            flowBasis.ResumeLayout(false);
            flowBasis.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblTitle;
        private Label lblSubtitle;
        private Panel pnlFilter;
        private Button _btnExport;
        private DateRangeFilter _range;
        private Panel pnlSummary;
        private Label _lblSummary;
        private TabControl _tabs;
        private TabPage tabSales;
        private DataGridView dgvSales;
        private Panel pnlDetail;
        private DataGridView dgvItems;
        private Panel pnlDetailHeader;
        private Label lblDetailHeader;
        private Button _btnReceipt;
        private TabPage tabTop;
        private DataGridView dgvTop;
        private Panel pnlTopBar;
        private Label _lblBasisNote;
        private FlowLayoutPanel flowBasis;
        private Label lblRankBy;
        private ComboBox _cmbBasis;
        private DataGridViewTextBoxColumn colSaleDate;
        private DataGridViewTextBoxColumn colSaleCode;
        private DataGridViewTextBoxColumn colSaleCashier;
        private DataGridViewTextBoxColumn colSaleTotal;
        private DataGridViewTextBoxColumn colSalePayment;
        private DataGridViewTextBoxColumn colSaleStatus;
        private DataGridViewTextBoxColumn colItemProduct;
        private DataGridViewTextBoxColumn colItemQty;
        private DataGridViewTextBoxColumn colItemPrice;
        private DataGridViewTextBoxColumn colItemTotal;
        private DataGridViewTextBoxColumn colTopRank;
        private DataGridViewTextBoxColumn colTopProduct;
        private DataGridViewTextBoxColumn colTopQty;
        private DataGridViewTextBoxColumn colTopAmount;
    }
}
