namespace InventoryAndSalesManagementSystem
{
    partial class frmExpenses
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
            this.dgvExpenses = new DataGridView();
            this.pnlTop = new Panel();
            this.pnlBottom = new Panel();
            this.lblDate = new Label();
            this.lblCategory = new Label();
            this.lblAmount = new Label();
            this.lblPayment = new Label();
            this.lblDescription = new Label();
            this.dtpDate = new DateTimePicker();
            this.cmbCategory = new ComboBox();
            this.txtAmount = new TextBox();
            this.cmbPayment = new ComboBox();
            this.txtDescription = new TextBox();
            this.btnAdd = new Button();
            this.btnEdit = new Button();
            this.btnDelete = new Button();
            this.btnClear = new Button();
            this.lblTotal = new Label();
            ((System.ComponentModel.ISupportInitialize)this.dgvExpenses).BeginInit();
            this.SuspendLayout();

            //
            // dgvExpenses
            //
            this.dgvExpenses.Dock = DockStyle.Fill;
            this.dgvExpenses.AllowUserToAddRows = false;
            this.dgvExpenses.AllowUserToDeleteRows = false;
            this.dgvExpenses.ReadOnly = true;
            this.dgvExpenses.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvExpenses.MultiSelect = false;
            this.dgvExpenses.BackgroundColor = Color.White;
            this.dgvExpenses.BorderStyle = BorderStyle.None;
            this.dgvExpenses.RowHeadersVisible = false;
            this.dgvExpenses.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.dgvExpenses.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvExpenses.Columns.Add("Date", "Date");
            this.dgvExpenses.Columns.Add("Category", "Category");
            this.dgvExpenses.Columns.Add("Description", "Description");
            this.dgvExpenses.Columns.Add("Amount", "Amount");
            this.dgvExpenses.Columns.Add("Payment", "Payment");
            this.dgvExpenses.Columns.Add("RecordedBy", "Recorded By");
            this.dgvExpenses.Columns["Date"].FillWeight = 70;
            this.dgvExpenses.Columns["Category"].FillWeight = 110;
            this.dgvExpenses.Columns["Description"].FillWeight = 210;
            this.dgvExpenses.Columns["Amount"].FillWeight = 80;
            this.dgvExpenses.Columns["Payment"].FillWeight = 95;
            this.dgvExpenses.Columns["RecordedBy"].FillWeight = 110;
            this.dgvExpenses.Columns["Amount"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            //
            // pnlTop (input toolbar)
            //
            this.pnlTop.Dock = DockStyle.Top;
            this.pnlTop.Height = 108;
            this.pnlTop.BackColor = Color.FromArgb(245, 245, 245);
            this.pnlTop.Padding = new Padding(12, 8, 12, 8);
            this.pnlTop.Controls.Add(this.btnClear);
            this.pnlTop.Controls.Add(this.btnDelete);
            this.pnlTop.Controls.Add(this.btnEdit);
            this.pnlTop.Controls.Add(this.btnAdd);
            this.pnlTop.Controls.Add(this.txtDescription);
            this.pnlTop.Controls.Add(this.cmbPayment);
            this.pnlTop.Controls.Add(this.txtAmount);
            this.pnlTop.Controls.Add(this.cmbCategory);
            this.pnlTop.Controls.Add(this.dtpDate);
            this.pnlTop.Controls.Add(this.lblDescription);
            this.pnlTop.Controls.Add(this.lblPayment);
            this.pnlTop.Controls.Add(this.lblAmount);
            this.pnlTop.Controls.Add(this.lblCategory);
            this.pnlTop.Controls.Add(this.lblDate);

            this.lblDate.AutoSize = true;
            this.lblDate.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblDate.Location = new Point(14, 10);
            this.lblDate.Text = "Date:";

            this.lblCategory.AutoSize = true;
            this.lblCategory.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblCategory.Location = new Point(150, 10);
            this.lblCategory.Text = "Category:";

            this.lblAmount.AutoSize = true;
            this.lblAmount.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblAmount.Location = new Point(316, 10);
            this.lblAmount.Text = "Amount (₵):";

            this.lblPayment.AutoSize = true;
            this.lblPayment.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblPayment.Location = new Point(422, 10);
            this.lblPayment.Text = "Payment:";

            this.lblDescription.AutoSize = true;
            this.lblDescription.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblDescription.Location = new Point(568, 10);
            this.lblDescription.Text = "Description:";

            this.dtpDate.Location = new Point(16, 32);
            this.dtpDate.Size = new Size(120, 27);
            this.dtpDate.Format = DateTimePickerFormat.Short;
            this.dtpDate.Font = new Font("Segoe UI", 10F);

            this.cmbCategory.Location = new Point(152, 32);
            this.cmbCategory.Size = new Size(150, 28);
            this.cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbCategory.Font = new Font("Segoe UI", 10F);

            this.txtAmount.Location = new Point(318, 32);
            this.txtAmount.Size = new Size(90, 27);
            this.txtAmount.Font = new Font("Segoe UI", 10F);
            this.txtAmount.PlaceholderText = "0.00";
            this.txtAmount.TextAlign = HorizontalAlignment.Right;

            this.cmbPayment.Location = new Point(424, 32);
            this.cmbPayment.Size = new Size(130, 28);
            this.cmbPayment.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbPayment.Font = new Font("Segoe UI", 10F);
            this.cmbPayment.Items.AddRange(new object[] { "Cash", "Mobile Money", "Bank Transfer", "Cheque", "Other" });

            this.txtDescription.Location = new Point(570, 32);
            this.txtDescription.Size = new Size(290, 27);
            this.txtDescription.Font = new Font("Segoe UI", 10F);
            this.txtDescription.PlaceholderText = "e.g. October shop rent";

            this.btnAdd.Location = new Point(16, 68);
            this.btnAdd.Size = new Size(80, 28);
            this.btnAdd.Text = "Add";
            this.btnAdd.FlatStyle = FlatStyle.Flat;
            this.btnAdd.BackColor = Color.FromArgb(40, 167, 69);
            this.btnAdd.ForeColor = Color.White;
            this.btnAdd.UseVisualStyleBackColor = false;

            this.btnEdit.Location = new Point(102, 68);
            this.btnEdit.Size = new Size(80, 28);
            this.btnEdit.Text = "Update";
            this.btnEdit.FlatStyle = FlatStyle.Flat;
            this.btnEdit.BackColor = Color.FromArgb(0, 120, 212);
            this.btnEdit.ForeColor = Color.White;
            this.btnEdit.UseVisualStyleBackColor = false;

            this.btnDelete.Location = new Point(188, 68);
            this.btnDelete.Size = new Size(80, 28);
            this.btnDelete.Text = "Delete";
            this.btnDelete.FlatStyle = FlatStyle.Flat;
            this.btnDelete.BackColor = Color.FromArgb(220, 53, 69);
            this.btnDelete.ForeColor = Color.White;
            this.btnDelete.UseVisualStyleBackColor = false;

            this.btnClear.Location = new Point(274, 68);
            this.btnClear.Size = new Size(80, 28);
            this.btnClear.Text = "Clear";
            this.btnClear.FlatStyle = FlatStyle.Flat;
            this.btnClear.BackColor = Color.FromArgb(108, 117, 125);
            this.btnClear.ForeColor = Color.White;
            this.btnClear.UseVisualStyleBackColor = false;

            //
            // pnlBottom (summary strip)
            //
            this.pnlBottom.Dock = DockStyle.Bottom;
            this.pnlBottom.Height = 34;
            this.pnlBottom.BackColor = Color.FromArgb(245, 245, 245);
            this.pnlBottom.Controls.Add(this.lblTotal);

            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblTotal.Location = new Point(14, 8);
            this.lblTotal.Text = "";

            //
            // frmExpenses
            //
            this.AutoScaleDimensions = new SizeF(8F, 20F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(880, 540);
            this.Controls.Add(this.dgvExpenses);
            this.Controls.Add(this.pnlTop);
            this.Controls.Add(this.pnlBottom);
            this.Name = "frmExpenses";
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Expenses";

            ((System.ComponentModel.ISupportInitialize)this.dgvExpenses).EndInit();
            this.ResumeLayout(false);
        }

        private DataGridView dgvExpenses;
        private Panel pnlTop;
        private Panel pnlBottom;
        private Label lblDate;
        private Label lblCategory;
        private Label lblAmount;
        private Label lblPayment;
        private Label lblDescription;
        private DateTimePicker dtpDate;
        private ComboBox cmbCategory;
        private TextBox txtAmount;
        private ComboBox cmbPayment;
        private TextBox txtDescription;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnClear;
        private Label lblTotal;
    }
}
