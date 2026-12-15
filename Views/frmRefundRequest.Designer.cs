namespace InventoryAndSalesManagementSystem
{
    partial class frmRefundRequest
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
            this.lblTitle = new Label();
            this.lblTransactionID = new Label();
            this.txtTransactionID = new TextBox();
            this.btnLoadTransaction = new Button();
            this.lblTransactionDate = new Label();
            this.lblTransactionCashier = new Label();
            this.lblTransactionTotal = new Label();
            this.dgvTransactionItems = new DataGridView();
            this.colProduct = new DataGridViewTextBoxColumn();
            this.colQty = new DataGridViewTextBoxColumn();
            this.colPrice = new DataGridViewTextBoxColumn();
            this.colSubtotal = new DataGridViewTextBoxColumn();
            this.colReturned = new DataGridViewTextBoxColumn();
            this.colRefund = new DataGridViewCheckBoxColumn();
            this.lblRefundReason = new Label();
            this._cmbReason = new ComboBox();
            this.txtRefundReason = new TextBox();
            this.lblCustomerName = new Label();
            this.txtCustomerName = new TextBox();
            this.lblCustomerContact = new Label();
            this.txtCustomerContact = new TextBox();
            this.lblRefundAmount = new Label();
            this.numRefundAmount = new NumericUpDown();
            this._lblApproval = new Label();
            this.btnSubmitRequest = new Button();
            this.btnCancel = new Button();

            this.SuspendLayout();

            // Coordinates below are for 96 DPI; WinForms scales them to the actual display.
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.ClientSize = new Size(760, 604);
            this.Text = "Refund Request";
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.AcceptButton = this.btnLoadTransaction;
            this.CancelButton = this.btnCancel;

            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new Point(20, 14);
            this.lblTitle.Text = "Return / Refund";
            this.lblTitle.Font = new Font("Segoe UI Semibold", 15F);

            this.lblTransactionID.AutoSize = true;
            this.lblTransactionID.Location = new Point(21, 54);
            this.lblTransactionID.Text = "Sale code (from the receipt)";

            this.txtTransactionID.Location = new Point(24, 77);
            this.txtTransactionID.Size = new Size(320, 25);
            this.txtTransactionID.PlaceholderText = "e.g. TRX-20260131-101500123";

            this.btnLoadTransaction.Location = new Point(356, 74);
            this.btnLoadTransaction.Size = new Size(110, 31);
            this.btnLoadTransaction.Text = "Load sale";

            this.lblTransactionDate.Location = new Point(21, 116);
            this.lblTransactionDate.Size = new Size(240, 20);
            this.lblTransactionDate.Text = "Date: -";

            this.lblTransactionCashier.Location = new Point(270, 116);
            this.lblTransactionCashier.Size = new Size(260, 20);
            this.lblTransactionCashier.Text = "Cashier: -";

            this.lblTransactionTotal.Location = new Point(536, 116);
            this.lblTransactionTotal.Size = new Size(200, 20);
            this.lblTransactionTotal.TextAlign = ContentAlignment.TopRight;
            this.lblTransactionTotal.Font = new Font("Segoe UI Semibold", 9F);
            this.lblTransactionTotal.Text = "Total paid: -";

            this.dgvTransactionItems.Location = new Point(24, 142);
            this.dgvTransactionItems.Size = new Size(712, 212);
            this.dgvTransactionItems.AllowUserToAddRows = false;
            this.dgvTransactionItems.AllowUserToDeleteRows = false;
            this.dgvTransactionItems.AllowUserToResizeRows = false;
            this.dgvTransactionItems.RowHeadersVisible = false;
            this.dgvTransactionItems.MultiSelect = false;
            this.dgvTransactionItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvTransactionItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTransactionItems.Columns.AddRange(new DataGridViewColumn[] {
                this.colProduct, this.colQty, this.colPrice, this.colSubtotal, this.colReturned, this.colRefund
            });

            this.colProduct.HeaderText = "Product";
            this.colProduct.Name = "colProduct";
            this.colProduct.FillWeight = 250;
            this.colProduct.ReadOnly = true;

            this.colQty.HeaderText = "Qty";
            this.colQty.Name = "colQty";
            this.colQty.FillWeight = 60;
            this.colQty.ReadOnly = true;

            this.colPrice.HeaderText = "Price";
            this.colPrice.Name = "colPrice";
            this.colPrice.FillWeight = 100;
            this.colPrice.ReadOnly = true;

            this.colSubtotal.HeaderText = "Subtotal";
            this.colSubtotal.Name = "colSubtotal";
            this.colSubtotal.FillWeight = 100;
            this.colSubtotal.ReadOnly = true;

            this.colReturned.HeaderText = "Returned";
            this.colReturned.Name = "colReturned";
            this.colReturned.FillWeight = 90;
            this.colReturned.ReadOnly = true;

            this.colRefund.HeaderText = "Refund";
            this.colRefund.Name = "colRefund";
            this.colRefund.FillWeight = 70;

            this.lblRefundReason.AutoSize = true;
            this.lblRefundReason.Location = new Point(21, 368);
            this.lblRefundReason.Text = "Refund reason *";

            this._cmbReason.Location = new Point(24, 390);
            this._cmbReason.Size = new Size(220, 25);
            this._cmbReason.DropDownStyle = ComboBoxStyle.DropDownList;

            this.txtRefundReason.Location = new Point(256, 390);
            this.txtRefundReason.Size = new Size(480, 25);
            this.txtRefundReason.PlaceholderText = "Notes (optional)";
            this.txtRefundReason.MaxLength = 200;

            this.lblCustomerName.AutoSize = true;
            this.lblCustomerName.Location = new Point(21, 428);
            this.lblCustomerName.Text = "Customer name (optional)";

            this.txtCustomerName.Location = new Point(24, 450);
            this.txtCustomerName.Size = new Size(350, 25);
            this.txtCustomerName.MaxLength = 100;

            this.lblCustomerContact.AutoSize = true;
            this.lblCustomerContact.Location = new Point(383, 428);
            this.lblCustomerContact.Text = "Customer phone (optional)";

            this.txtCustomerContact.Location = new Point(386, 450);
            this.txtCustomerContact.Size = new Size(350, 25);
            this.txtCustomerContact.MaxLength = 30;

            this.lblRefundAmount.AutoSize = true;
            this.lblRefundAmount.Location = new Point(21, 490);
            this.lblRefundAmount.Text = "Amount to return";

            // Read-only: the amount is computed from the ticked line items, so it can't be mistyped.
            this.numRefundAmount.Location = new Point(24, 511);
            this.numRefundAmount.Size = new Size(160, 29);
            this.numRefundAmount.Font = new Font("Segoe UI Semibold", 11F);
            this.numRefundAmount.DecimalPlaces = 2;
            this.numRefundAmount.ThousandsSeparator = true;
            this.numRefundAmount.Maximum = 10000000;
            this.numRefundAmount.ReadOnly = true;
            this.numRefundAmount.InterceptArrowKeys = false;
            this.numRefundAmount.Increment = 0;

            this._lblApproval.Location = new Point(200, 502);
            this._lblApproval.Size = new Size(536, 40);
            this._lblApproval.TextAlign = ContentAlignment.MiddleLeft;
            this._lblApproval.ForeColor = Color.FromArgb(120, 53, 15);
            this._lblApproval.BackColor = Color.FromArgb(254, 243, 199);

            this.btnCancel.Location = new Point(494, 554);
            this.btnCancel.Size = new Size(100, 34);
            this.btnCancel.Text = "Cancel";
            this.btnCancel.DialogResult = DialogResult.Cancel;

            this.btnSubmitRequest.Location = new Point(604, 554);
            this.btnSubmitRequest.Size = new Size(132, 34);
            this.btnSubmitRequest.Text = "Submit Refund";

            this.Controls.AddRange(new Control[] {
                this.lblTitle, this.lblTransactionID, this.txtTransactionID, this.btnLoadTransaction,
                this.lblTransactionDate, this.lblTransactionCashier, this.lblTransactionTotal,
                this.dgvTransactionItems, this.lblRefundReason, this._cmbReason, this.txtRefundReason,
                this.lblCustomerName, this.txtCustomerName, this.lblCustomerContact, this.txtCustomerContact,
                this.lblRefundAmount, this.numRefundAmount, this._lblApproval,
                this.btnCancel, this.btnSubmitRequest
            });

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        // Controls
        private Label lblTitle;
        private Label lblTransactionID;
        private TextBox txtTransactionID;
        private Button btnLoadTransaction;
        private Label lblTransactionDate;
        private Label lblTransactionCashier;
        private Label lblTransactionTotal;
        private DataGridView dgvTransactionItems;
        private DataGridViewTextBoxColumn colProduct;
        private DataGridViewTextBoxColumn colQty;
        private DataGridViewTextBoxColumn colPrice;
        private DataGridViewTextBoxColumn colSubtotal;
        private DataGridViewTextBoxColumn colReturned;
        private DataGridViewCheckBoxColumn colRefund;
        private Label lblRefundReason;
        private ComboBox _cmbReason;
        private TextBox txtRefundReason;
        private Label lblCustomerName;
        private TextBox txtCustomerName;
        private Label lblCustomerContact;
        private TextBox txtCustomerContact;
        private Label lblRefundAmount;
        private NumericUpDown numRefundAmount;
        private Label _lblApproval;
        private Button btnSubmitRequest;
        private Button btnCancel;
    }
}
