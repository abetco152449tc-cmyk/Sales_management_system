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

        private void InitializeComponent()
        {
            this.dgvSales = new DataGridView();
            this.pnlTop = new Panel();
            this.lblFrom = new Label();
            this.lblTo = new Label();
            this.dtpFrom = new DateTimePicker();
            this.dtpTo = new DateTimePicker();
            this.btnRun = new Button();
            this.btnExport = new Button();
            this.lblSummary = new Label();
            this.pnlDetail = new Panel();
            this.dgvItems = new DataGridView();
            this.lblDetailHeader = new Label();
            ((System.ComponentModel.ISupportInitialize)this.dgvSales).BeginInit();
            ((System.ComponentModel.ISupportInitialize)this.dgvItems).BeginInit();
            this.SuspendLayout();

            //
            // dgvSales (master: completed sales)
            //
            this.dgvSales.Dock = DockStyle.Fill;
            this.dgvSales.AllowUserToAddRows = false;
            this.dgvSales.AllowUserToDeleteRows = false;
            this.dgvSales.ReadOnly = true;
            this.dgvSales.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvSales.MultiSelect = false;
            this.dgvSales.BackgroundColor = Color.White;
            this.dgvSales.BorderStyle = BorderStyle.None;
            this.dgvSales.RowHeadersVisible = false;
            this.dgvSales.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.dgvSales.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSales.Columns.Add("Date", "Date");
            this.dgvSales.Columns.Add("Code", "Transaction");
            this.dgvSales.Columns.Add("Cashier", "Cashier");
            this.dgvSales.Columns.Add("Total", "Total");
            this.dgvSales.Columns.Add("Payment", "Payment");
            this.dgvSales.Columns.Add("Status", "Status");
            this.dgvSales.Columns["Date"].FillWeight = 110;
            this.dgvSales.Columns["Code"].FillWeight = 140;
            this.dgvSales.Columns["Cashier"].FillWeight = 150;
            this.dgvSales.Columns["Total"].FillWeight = 90;
            this.dgvSales.Columns["Payment"].FillWeight = 100;
            this.dgvSales.Columns["Status"].FillWeight = 90;
            this.dgvSales.Columns["Total"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            //
            // pnlTop (filter bar)
            //
            this.pnlTop.Dock = DockStyle.Top;
            this.pnlTop.Height = 54;
            this.pnlTop.BackColor = Color.FromArgb(245, 245, 245);
            this.pnlTop.Controls.Add(this.lblSummary);
            this.pnlTop.Controls.Add(this.btnExport);
            this.pnlTop.Controls.Add(this.btnRun);
            this.pnlTop.Controls.Add(this.dtpTo);
            this.pnlTop.Controls.Add(this.lblTo);
            this.pnlTop.Controls.Add(this.dtpFrom);
            this.pnlTop.Controls.Add(this.lblFrom);

            this.lblFrom.AutoSize = true;
            this.lblFrom.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblFrom.Location = new Point(14, 18);
            this.lblFrom.Text = "From:";

            this.dtpFrom.Location = new Point(60, 14);
            this.dtpFrom.Size = new Size(120, 27);
            this.dtpFrom.Format = DateTimePickerFormat.Short;
            this.dtpFrom.Font = new Font("Segoe UI", 10F);

            this.lblTo.AutoSize = true;
            this.lblTo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblTo.Location = new Point(192, 18);
            this.lblTo.Text = "To:";

            this.dtpTo.Location = new Point(222, 14);
            this.dtpTo.Size = new Size(120, 27);
            this.dtpTo.Format = DateTimePickerFormat.Short;
            this.dtpTo.Font = new Font("Segoe UI", 10F);

            this.btnRun.Location = new Point(356, 12);
            this.btnRun.Size = new Size(104, 30);
            this.btnRun.Text = "Run Report";
            this.btnRun.FlatStyle = FlatStyle.Flat;
            this.btnRun.BackColor = Color.FromArgb(0, 120, 212);
            this.btnRun.ForeColor = Color.White;
            this.btnRun.UseVisualStyleBackColor = false;

            this.btnExport.Location = new Point(468, 12);
            this.btnExport.Size = new Size(104, 30);
            this.btnExport.Text = "Export CSV";
            this.btnExport.FlatStyle = FlatStyle.Flat;
            this.btnExport.BackColor = Color.FromArgb(40, 167, 69);
            this.btnExport.ForeColor = Color.White;
            this.btnExport.UseVisualStyleBackColor = false;

            this.lblSummary.AutoSize = true;
            this.lblSummary.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.lblSummary.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblSummary.ForeColor = Color.FromArgb(33, 33, 33);
            this.lblSummary.Location = new Point(620, 18);
            this.lblSummary.Text = "";

            //
            // pnlDetail (selected sale's line items)
            //
            this.pnlDetail.Dock = DockStyle.Bottom;
            this.pnlDetail.Height = 210;
            this.pnlDetail.BackColor = Color.FromArgb(250, 250, 250);
            this.pnlDetail.Controls.Add(this.dgvItems);
            this.pnlDetail.Controls.Add(this.lblDetailHeader);

            this.lblDetailHeader.Dock = DockStyle.Top;
            this.lblDetailHeader.Height = 28;
            this.lblDetailHeader.Padding = new Padding(6, 6, 0, 0);
            this.lblDetailHeader.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblDetailHeader.Text = "Line items — select a sale above to view its items";

            this.dgvItems.Dock = DockStyle.Fill;
            this.dgvItems.AllowUserToAddRows = false;
            this.dgvItems.AllowUserToDeleteRows = false;
            this.dgvItems.ReadOnly = true;
            this.dgvItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvItems.MultiSelect = false;
            this.dgvItems.BackgroundColor = Color.White;
            this.dgvItems.BorderStyle = BorderStyle.None;
            this.dgvItems.RowHeadersVisible = false;
            this.dgvItems.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.dgvItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvItems.Columns.Add("Product", "Product");
            this.dgvItems.Columns.Add("Qty", "Qty");
            this.dgvItems.Columns.Add("UnitPrice", "Unit Price");
            this.dgvItems.Columns.Add("LineTotal", "Line Total");
            this.dgvItems.Columns["Product"].FillWeight = 240;
            this.dgvItems.Columns["Qty"].FillWeight = 60;
            this.dgvItems.Columns["UnitPrice"].FillWeight = 90;
            this.dgvItems.Columns["LineTotal"].FillWeight = 90;
            this.dgvItems.Columns["Qty"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            this.dgvItems.Columns["UnitPrice"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            this.dgvItems.Columns["LineTotal"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            //
            // frmReports
            //
            this.AutoScaleDimensions = new SizeF(8F, 20F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(940, 620);
            this.Controls.Add(this.dgvSales);
            this.Controls.Add(this.pnlDetail);
            this.Controls.Add(this.pnlTop);
            this.Name = "frmReports";
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimizeBox = false;
            this.MinimumSize = new Size(720, 480);
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Sales Report";

            ((System.ComponentModel.ISupportInitialize)this.dgvSales).EndInit();
            ((System.ComponentModel.ISupportInitialize)this.dgvItems).EndInit();
            this.ResumeLayout(false);
        }

        private DataGridView dgvSales;
        private Panel pnlTop;
        private Label lblFrom;
        private Label lblTo;
        private DateTimePicker dtpFrom;
        private DateTimePicker dtpTo;
        private Button btnRun;
        private Button btnExport;
        private Label lblSummary;
        private Panel pnlDetail;
        private DataGridView dgvItems;
        private Label lblDetailHeader;
    }
}
