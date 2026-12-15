namespace InventoryAndSalesManagementSystem
{
    partial class frmStockAdjust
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
            lblProductName = new Label();
            lblProductInfo = new Label();
            lblAction = new Label();
            _cmbAction = new ComboBox();
            lblQuantity = new Label();
            _numQty = new NumericUpDown();
            _lblNote = new Label();
            _txtNote = new TextBox();
            _lblResult = new Label();
            _lblError = new Label();
            _btnSave = new Button();
            _btnCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)_numQty).BeginInit();
            SuspendLayout();
            //
            // lblProductName
            //
            lblProductName.Font = new Font("Segoe UI Semibold", 12F);
            lblProductName.Location = new Point(20, 16);
            lblProductName.Name = "lblProductName";
            lblProductName.Size = new Size(400, 26);
            lblProductName.Text = "Product name";
            //
            // lblProductInfo
            //
            lblProductInfo.Location = new Point(20, 44);
            lblProductInfo.Name = "lblProductInfo";
            lblProductInfo.Size = new Size(400, 22);
            lblProductInfo.Text = "Code   ·   Current stock";
            //
            // lblAction
            //
            lblAction.AutoSize = true;
            lblAction.Location = new Point(20, 80);
            lblAction.Name = "lblAction";
            lblAction.Text = "Action";
            //
            // _cmbAction
            //
            _cmbAction.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbAction.Location = new Point(20, 100);
            _cmbAction.Name = "_cmbAction";
            _cmbAction.Size = new Size(400, 28);
            _cmbAction.TabIndex = 0;
            //
            // lblQuantity
            //
            lblQuantity.AutoSize = true;
            lblQuantity.Location = new Point(20, 140);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Text = "Quantity";
            //
            // _numQty
            //
            _numQty.Location = new Point(20, 160);
            _numQty.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            _numQty.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            _numQty.Name = "_numQty";
            _numQty.Size = new Size(140, 27);
            _numQty.TabIndex = 1;
            _numQty.Value = new decimal(new int[] { 1, 0, 0, 0 });
            //
            // _lblNote
            //
            _lblNote.AutoSize = true;
            _lblNote.Location = new Point(20, 200);
            _lblNote.Name = "_lblNote";
            _lblNote.Text = "Note";
            //
            // _txtNote
            //
            _txtNote.Location = new Point(20, 220);
            _txtNote.Name = "_txtNote";
            _txtNote.Size = new Size(400, 27);
            _txtNote.TabIndex = 2;
            //
            // _lblResult
            //
            _lblResult.Font = new Font("Segoe UI Semibold", 10F);
            _lblResult.Location = new Point(20, 258);
            _lblResult.Name = "_lblResult";
            _lblResult.Size = new Size(400, 24);
            _lblResult.Text = "Stock after this change";
            //
            // _lblError
            //
            _lblError.ForeColor = Color.FromArgb(185, 28, 28);
            _lblError.Location = new Point(20, 286);
            _lblError.Name = "_lblError";
            _lblError.Size = new Size(400, 22);
            //
            // _btnSave
            //
            _btnSave.Location = new Point(220, 322);
            _btnSave.Name = "_btnSave";
            _btnSave.Size = new Size(110, 36);
            _btnSave.TabIndex = 3;
            _btnSave.Text = "Save";
            //
            // _btnCancel
            //
            _btnCancel.DialogResult = DialogResult.Cancel;
            _btnCancel.Location = new Point(340, 322);
            _btnCancel.Name = "_btnCancel";
            _btnCancel.Size = new Size(90, 36);
            _btnCancel.TabIndex = 4;
            _btnCancel.Text = "Cancel";
            //
            // frmStockAdjust
            //
            AcceptButton = _btnSave;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            CancelButton = _btnCancel;
            ClientSize = new Size(440, 380);
            Controls.Add(lblProductName);
            Controls.Add(lblProductInfo);
            Controls.Add(lblAction);
            Controls.Add(_cmbAction);
            Controls.Add(lblQuantity);
            Controls.Add(_numQty);
            Controls.Add(_lblNote);
            Controls.Add(_txtNote);
            Controls.Add(_lblResult);
            Controls.Add(_lblError);
            Controls.Add(_btnSave);
            Controls.Add(_btnCancel);
            Font = new Font("Segoe UI", 9.5F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmStockAdjust";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Stock In / Write-off";
            ((System.ComponentModel.ISupportInitialize)_numQty).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblProductName;
        private Label lblProductInfo;
        private Label lblAction;
        private ComboBox _cmbAction;
        private Label lblQuantity;
        private NumericUpDown _numQty;
        private Label _lblNote;
        private TextBox _txtNote;
        private Label _lblResult;
        private Label _lblError;
        private Button _btnSave;
        private Button _btnCancel;
    }
}
