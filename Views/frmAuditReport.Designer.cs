using InventoryAndSalesManagementSystem.Common;

namespace InventoryAndSalesManagementSystem
{
    partial class frmAuditReport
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
            pnlFilters = new Panel();
            flowFilters = new FlowLayoutPanel();
            _range = new DateRangeFilter(ReportPeriod.ThisMonth);
            _cmbType = new ComboBox();
            _txtSearch = new TextBox();
            _btnRun = new Button();
            _btnExport = new Button();
            _lblSummary = new Label();
            _tabs = new TabControl();
            tabStock = new TabPage();
            _gridStock = new DataGridView();
            tabLog = new TabPage();
            _gridLog = new DataGridView();
            colStockDate = new DataGridViewTextBoxColumn();
            colStockProduct = new DataGridViewTextBoxColumn();
            colStockType = new DataGridViewTextBoxColumn();
            colStockQty = new DataGridViewTextBoxColumn();
            colStockBalance = new DataGridViewTextBoxColumn();
            colStockReason = new DataGridViewTextBoxColumn();
            colStockRef = new DataGridViewTextBoxColumn();
            colStockUser = new DataGridViewTextBoxColumn();
            colLogTime = new DataGridViewTextBoxColumn();
            colLogUser = new DataGridViewTextBoxColumn();
            colLogAction = new DataGridViewTextBoxColumn();
            colLogTable = new DataGridViewTextBoxColumn();
            colLogDetails = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)_gridStock).BeginInit();
            ((System.ComponentModel.ISupportInitialize)_gridLog).BeginInit();
            pnlHeader.SuspendLayout();
            pnlFilters.SuspendLayout();
            flowFilters.SuspendLayout();
            _tabs.SuspendLayout();
            tabStock.SuspendLayout();
            tabLog.SuspendLayout();
            SuspendLayout();
            //
            // pnlHeader
            //
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1180, 70);
            pnlHeader.TabIndex = 3;
            //
            // lblTitle
            //
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI Semibold", 15F);
            lblTitle.Location = new Point(20, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "Audit Report";
            //
            // lblSubtitle
            //
            lblSubtitle.AutoSize = true;
            lblSubtitle.Location = new Point(22, 40);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Text = "Stock history and system activity log";
            //
            // pnlFilters
            //
            pnlFilters.BackColor = Color.White;
            pnlFilters.Controls.Add(flowFilters);
            pnlFilters.Dock = DockStyle.Top;
            pnlFilters.Name = "pnlFilters";
            pnlFilters.Padding = new Padding(14, 8, 14, 0);
            pnlFilters.Size = new Size(1180, 52);
            pnlFilters.TabIndex = 2;
            //
            // flowFilters
            //
            flowFilters.Controls.Add(_range);
            flowFilters.Controls.Add(_cmbType);
            flowFilters.Controls.Add(_txtSearch);
            flowFilters.Controls.Add(_btnRun);
            flowFilters.Controls.Add(_btnExport);
            flowFilters.Dock = DockStyle.Fill;
            flowFilters.Name = "flowFilters";
            flowFilters.Size = new Size(1152, 44);
            flowFilters.TabIndex = 0;
            flowFilters.WrapContents = false;
            //
            // _range
            //
            _range.Margin = new Padding(0, 0, 14, 0);
            _range.Name = "_range";
            _range.TabIndex = 0;
            //
            // _cmbType
            //
            _cmbType.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbType.Items.AddRange(new object[] { "All movements", "Stock In", "Sale", "Refund Restock", "Damaged", "Expired", "Adjustment" });
            _cmbType.Margin = new Padding(0, 3, 10, 0);
            _cmbType.Name = "_cmbType";
            _cmbType.Size = new Size(150, 28);
            _cmbType.TabIndex = 1;
            //
            // _txtSearch
            //
            _txtSearch.Margin = new Padding(0, 3, 10, 0);
            _txtSearch.Name = "_txtSearch";
            _txtSearch.PlaceholderText = "Search product / reference";
            _txtSearch.Size = new Size(200, 27);
            _txtSearch.TabIndex = 2;
            //
            // _btnRun
            //
            _btnRun.Margin = new Padding(0, 1, 8, 0);
            _btnRun.Name = "_btnRun";
            _btnRun.Size = new Size(80, 30);
            _btnRun.TabIndex = 3;
            _btnRun.Text = "Apply";
            //
            // _btnExport
            //
            _btnExport.Margin = new Padding(0, 1, 0, 0);
            _btnExport.Name = "_btnExport";
            _btnExport.Size = new Size(100, 30);
            _btnExport.TabIndex = 4;
            _btnExport.Text = "Export CSV";
            //
            // _lblSummary
            //
            _lblSummary.Dock = DockStyle.Bottom;
            _lblSummary.Name = "_lblSummary";
            _lblSummary.Padding = new Padding(12, 0, 0, 0);
            _lblSummary.Size = new Size(1180, 30);
            _lblSummary.TabIndex = 1;
            _lblSummary.TextAlign = ContentAlignment.MiddleLeft;
            //
            // _tabs
            //
            _tabs.Controls.Add(tabStock);
            _tabs.Controls.Add(tabLog);
            _tabs.Dock = DockStyle.Fill;
            _tabs.Name = "_tabs";
            _tabs.SelectedIndex = 0;
            _tabs.TabIndex = 0;
            //
            // tabStock
            //
            tabStock.Controls.Add(_gridStock);
            tabStock.Name = "tabStock";
            tabStock.Text = "Stock History";
            //
            // _gridStock
            //
            _gridStock.AllowUserToAddRows = false;
            _gridStock.AllowUserToDeleteRows = false;
            _gridStock.AllowUserToResizeRows = false;
            _gridStock.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _gridStock.Dock = DockStyle.Fill;
            _gridStock.MultiSelect = false;
            _gridStock.Name = "_gridStock";
            _gridStock.ReadOnly = true;
            _gridStock.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _gridStock.TabIndex = 0;
            _gridStock.Columns.AddRange(new DataGridViewColumn[] { colStockDate, colStockProduct, colStockType, colStockQty, colStockBalance, colStockReason, colStockRef, colStockUser });
            //
            // tabLog
            //
            tabLog.Controls.Add(_gridLog);
            tabLog.Name = "tabLog";
            tabLog.Text = "Activity Log";
            //
            // _gridLog
            //
            _gridLog.AllowUserToAddRows = false;
            _gridLog.AllowUserToDeleteRows = false;
            _gridLog.AllowUserToResizeRows = false;
            _gridLog.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _gridLog.Dock = DockStyle.Fill;
            _gridLog.MultiSelect = false;
            _gridLog.Name = "_gridLog";
            _gridLog.ReadOnly = true;
            _gridLog.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _gridLog.TabIndex = 0;
            _gridLog.Columns.AddRange(new DataGridViewColumn[] { colLogTime, colLogUser, colLogAction, colLogTable, colLogDetails });
            //
            // columns
            //
            colStockDate.HeaderText = "Date / time";
            colStockDate.Name = "Date";
            colStockDate.FillWeight = 80F;
            colStockDate.MinimumWidth = 138;
            colStockProduct.HeaderText = "Product";
            colStockProduct.Name = "Product";
            colStockProduct.FillWeight = 150F;
            colStockType.HeaderText = "Movement";
            colStockType.Name = "Type";
            colStockType.FillWeight = 90F;
            colStockQty.HeaderText = "Qty change";
            colStockQty.Name = "Qty";
            colStockQty.FillWeight = 65F;
            colStockQty.DefaultCellStyle = rightAligned;
            colStockBalance.HeaderText = "Balance after";
            colStockBalance.Name = "Balance";
            colStockBalance.FillWeight = 70F;
            colStockBalance.DefaultCellStyle = rightAligned;
            colStockReason.HeaderText = "Reason";
            colStockReason.Name = "Reason";
            colStockReason.FillWeight = 200F;
            colStockRef.HeaderText = "Reference";
            colStockRef.Name = "Ref";
            colStockRef.FillWeight = 180F;
            colStockUser.HeaderText = "By";
            colStockUser.Name = "User";
            colStockUser.FillWeight = 130F;
            colLogTime.HeaderText = "Date / time";
            colLogTime.Name = "Time";
            colLogTime.MinimumWidth = 138;
            colLogUser.HeaderText = "User";
            colLogUser.Name = "User";
            colLogAction.HeaderText = "Action";
            colLogAction.Name = "Action";
            colLogTable.HeaderText = "Area";
            colLogTable.Name = "Table";
            colLogDetails.HeaderText = "Details";
            colLogDetails.Name = "Details";
            colLogDetails.FillWeight = 320F;
            //
            // frmAuditReport
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(1180, 660);
            Controls.Add(_tabs);
            Controls.Add(_lblSummary);
            Controls.Add(pnlFilters);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 9.5F);
            MinimumSize = new Size(900, 520);
            Name = "frmAuditReport";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Audit Report";
            ((System.ComponentModel.ISupportInitialize)_gridStock).EndInit();
            ((System.ComponentModel.ISupportInitialize)_gridLog).EndInit();
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlFilters.ResumeLayout(false);
            flowFilters.ResumeLayout(false);
            _tabs.ResumeLayout(false);
            tabStock.ResumeLayout(false);
            tabLog.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblTitle;
        private Label lblSubtitle;
        private Panel pnlFilters;
        private FlowLayoutPanel flowFilters;
        private DateRangeFilter _range;
        private ComboBox _cmbType;
        private TextBox _txtSearch;
        private Button _btnRun;
        private Button _btnExport;
        private Label _lblSummary;
        private TabControl _tabs;
        private TabPage tabStock;
        private DataGridView _gridStock;
        private TabPage tabLog;
        private DataGridView _gridLog;
        private DataGridViewTextBoxColumn colStockDate;
        private DataGridViewTextBoxColumn colStockProduct;
        private DataGridViewTextBoxColumn colStockType;
        private DataGridViewTextBoxColumn colStockQty;
        private DataGridViewTextBoxColumn colStockBalance;
        private DataGridViewTextBoxColumn colStockReason;
        private DataGridViewTextBoxColumn colStockRef;
        private DataGridViewTextBoxColumn colStockUser;
        private DataGridViewTextBoxColumn colLogTime;
        private DataGridViewTextBoxColumn colLogUser;
        private DataGridViewTextBoxColumn colLogAction;
        private DataGridViewTextBoxColumn colLogTable;
        private DataGridViewTextBoxColumn colLogDetails;
    }
}
