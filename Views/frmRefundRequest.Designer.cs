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
            this.btnSearchByReceipt = new Button();
            this.lblTransactionInfo = new Label();
            this.lblTransactionDate = new Label();
            this.lblTransactionCashier = new Label();
            this.lblTransactionTotal = new Label();
            this.dgvTransactionItems = new DataGridView();
            this.colProduct = new DataGridViewTextBoxColumn();
            this.colQty = new DataGridViewTextBoxColumn();
            this.colPrice = new DataGridViewTextBoxColumn();
            this.colSubtotal = new DataGridViewTextBoxColumn();
            this.colRefund = new DataGridViewCheckBoxColumn();
            this.lblRefundInfo = new Label();
            this.lblRefundAmount = new Label();
            this.numRefundAmount = new NumericUpDown();
            this.lblRefundReason = new Label();
            this.txtRefundReason = new TextBox();
            this.lblCustomerName = new Label();
            this.txtCustomerName = new TextBox();
            this.lblCustomerContact = new Label();
            this.txtCustomerContact = new TextBox();
            this.btnSubmitRequest = new Button();
            this.btnCancel = new Button();

            this.SuspendLayout();

            // Form setup
            this.AutoScaleDimensions = new SizeF(8F, 20F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(800, 700);
            this.Text = "Refund Request";
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            // Title
            this.lblTitle.Location = new Point(20, 20);
            this.lblTitle.Size = new Size(760, 30);
            this.lblTitle.Text = "Initiate Return/Refund";
            this.lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblTitle.TextAlign = ContentAlignment.MiddleCenter;

            // Transaction Search
            this.lblTransactionID.Location = new Point(20, 70);
            this.lblTransactionID.Size = new Size(100, 20);
            this.lblTransactionID.Text = "Transaction ID:";
            this.lblTransactionID.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            this.txtTransactionID.Location = new Point(130, 67);
            this.txtTransactionID.Size = new Size(200, 25);
            this.txtTransactionID.PlaceholderText = "Transaction code or ID";

            this.btnLoadTransaction.Location = new Point(340, 65);
            this.btnLoadTransaction.Size = new Size(100, 30);
            this.btnLoadTransaction.Text = "Load Transaction";

            this.btnSearchByReceipt.Location = new Point(450, 65);
            this.btnSearchByReceipt.Size = new Size(120, 30);
            this.btnSearchByReceipt.Text = "Search by Receipt";

            // Transaction Info
            this.lblTransactionInfo.Location = new Point(20, 110);
            this.lblTransactionInfo.Size = new Size(100, 20);
            this.lblTransactionInfo.Text = "Transaction Details:";
            this.lblTransactionInfo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            this.lblTransactionDate.Location = new Point(20, 135);
            this.lblTransactionDate.Size = new Size(200, 20);
            this.lblTransactionDate.Text = "Date: -";

            this.lblTransactionCashier.Location = new Point(20, 155);
            this.lblTransactionCashier.Size = new Size(200, 20);
            this.lblTransactionCashier.Text = "Cashier: -";

            this.lblTransactionTotal.Location = new Point(20, 175);
            this.lblTransactionTotal.Size = new Size(200, 20);
            this.lblTransactionTotal.Text = "Total: -";

            // Transaction Items Grid
            this.dgvTransactionItems.Location = new Point(20, 210);
            this.dgvTransactionItems.Size = new Size(750, 200);
            this.dgvTransactionItems.AllowUserToAddRows = false;
            this.dgvTransactionItems.AllowUserToDeleteRows = false;
            this.dgvTransactionItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvTransactionItems.Columns.AddRange(new DataGridViewColumn[] {
                this.colProduct, this.colQty, this.colPrice, this.colSubtotal, this.colRefund
            });

            this.colProduct.HeaderText = "Product";
            this.colProduct.Name = "colProduct";
            this.colProduct.Width = 200;
            this.colProduct.ReadOnly = true;

            this.colQty.HeaderText = "Qty";
            this.colQty.Name = "colQty";
            this.colQty.Width = 60;
            this.colQty.ReadOnly = true;

            this.colPrice.HeaderText = "Price";
            this.colPrice.Name = "colPrice";
            this.colPrice.Width = 80;
            this.colPrice.ReadOnly = true;

            this.colSubtotal.HeaderText = "Subtotal";
            this.colSubtotal.Name = "colSubtotal";
            this.colSubtotal.Width = 80;
            this.colSubtotal.ReadOnly = true;

            this.colRefund.HeaderText = "Refund";
            this.colRefund.Name = "colRefund";
            this.colRefund.Width = 60;

            // Refund Info
            this.lblRefundInfo.Location = new Point(20, 430);
            this.lblRefundInfo.Size = new Size(200, 20);
            this.lblRefundInfo.Text = "Refund Information:";
            this.lblRefundInfo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            this.lblRefundAmount.Location = new Point(20, 460);
            this.lblRefundAmount.Size = new Size(130, 20);
            this.lblRefundAmount.Text = "Refund Amount:";

            // Read-only: the amount is computed from the ticked line items, so it can't be mistyped.
            this.numRefundAmount.Location = new Point(155, 457);
            this.numRefundAmount.Size = new Size(130, 25);
            this.numRefundAmount.DecimalPlaces = 2;
            this.numRefundAmount.Maximum = 100000;
            this.numRefundAmount.ReadOnly = true;

            this.lblRefundReason.Location = new Point(20, 495);
            this.lblRefundReason.Size = new Size(130, 20);
            this.lblRefundReason.Text = "Refund Reason*:";
            this.lblRefundReason.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            this.txtRefundReason.Location = new Point(155, 492);
            this.txtRefundReason.Size = new Size(400, 25);

            this.lblCustomerName.Location = new Point(20, 530);
            this.lblCustomerName.Size = new Size(130, 20);
            this.lblCustomerName.Text = "Customer Name:";

            this.txtCustomerName.Location = new Point(155, 527);
            this.txtCustomerName.Size = new Size(180, 25);

            this.lblCustomerContact.Location = new Point(350, 530);
            this.lblCustomerContact.Size = new Size(120, 20);
            this.lblCustomerContact.Text = "Customer Phone:";

            this.txtCustomerContact.Location = new Point(475, 527);
            this.txtCustomerContact.Size = new Size(200, 25);

            // Buttons
            this.btnSubmitRequest.Location = new Point(500, 570);
            this.btnSubmitRequest.Size = new Size(120, 35);
            this.btnSubmitRequest.Text = "Submit Request";
            this.btnSubmitRequest.BackColor = Color.Blue;
            this.btnSubmitRequest.ForeColor = Color.White;
            this.btnSubmitRequest.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            this.btnCancel.Location = new Point(630, 570);
            this.btnCancel.Size = new Size(100, 35);
            this.btnCancel.Text = "Cancel";
            this.btnCancel.DialogResult = DialogResult.Cancel;

            // Add controls to form
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblTransactionID);
            this.Controls.Add(this.txtTransactionID);
            this.Controls.Add(this.btnLoadTransaction);
            this.Controls.Add(this.btnSearchByReceipt);
            this.Controls.Add(this.lblTransactionInfo);
            this.Controls.Add(this.lblTransactionDate);
            this.Controls.Add(this.lblTransactionCashier);
            this.Controls.Add(this.lblTransactionTotal);
            this.Controls.Add(this.dgvTransactionItems);
            this.Controls.Add(this.lblRefundInfo);
            this.Controls.Add(this.lblRefundAmount);
            this.Controls.Add(this.numRefundAmount);
            this.Controls.Add(this.lblRefundReason);
            this.Controls.Add(this.txtRefundReason);
            this.Controls.Add(this.lblCustomerName);
            this.Controls.Add(this.txtCustomerName);
            this.Controls.Add(this.lblCustomerContact);
            this.Controls.Add(this.txtCustomerContact);
            this.Controls.Add(this.btnSubmitRequest);
            this.Controls.Add(this.btnCancel);

            this.ResumeLayout(false);
        }

        // Controls
        private Label lblTitle;
        private Label lblTransactionID;
        private TextBox txtTransactionID;
        private Button btnLoadTransaction;
        private Button btnSearchByReceipt;
        private Label lblTransactionInfo;
        private Label lblTransactionDate;
        private Label lblTransactionCashier;
        private Label lblTransactionTotal;
        private DataGridView dgvTransactionItems;
        private DataGridViewTextBoxColumn colProduct;
        private DataGridViewTextBoxColumn colQty;
        private DataGridViewTextBoxColumn colPrice;
        private DataGridViewTextBoxColumn colSubtotal;
        private DataGridViewCheckBoxColumn colRefund;
        private Label lblRefundInfo;
        private Label lblRefundAmount;
        private NumericUpDown numRefundAmount;
        private Label lblRefundReason;
        private TextBox txtRefundReason;
        private Label lblCustomerName;
        private TextBox txtCustomerName;
        private Label lblCustomerContact;
        private TextBox txtCustomerContact;
        private Button btnSubmitRequest;
        private Button btnCancel;
    }
}
