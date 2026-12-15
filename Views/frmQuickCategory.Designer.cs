namespace InventoryAndSalesManagementSystem
{
    partial class frmQuickCategory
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
            lblName = new Label();
            _txtName = new TextBox();
            lblDescription = new Label();
            _txtDescription = new TextBox();
            _lblError = new Label();
            _btnSave = new Button();
            _btnCancel = new Button();
            SuspendLayout();
            //
            // lblName
            //
            lblName.AutoSize = true;
            lblName.Location = new Point(20, 16);
            lblName.Name = "lblName";
            lblName.Text = "Category name *";
            //
            // _txtName
            //
            _txtName.Location = new Point(20, 36);
            _txtName.Name = "_txtName";
            _txtName.Size = new Size(360, 27);
            _txtName.TabIndex = 0;
            //
            // lblDescription
            //
            lblDescription.AutoSize = true;
            lblDescription.Location = new Point(20, 76);
            lblDescription.Name = "lblDescription";
            lblDescription.Text = "Description (optional)";
            //
            // _txtDescription
            //
            _txtDescription.Location = new Point(20, 96);
            _txtDescription.Name = "_txtDescription";
            _txtDescription.Size = new Size(360, 27);
            _txtDescription.TabIndex = 1;
            //
            // _lblError
            //
            _lblError.ForeColor = Color.FromArgb(185, 28, 28);
            _lblError.Location = new Point(20, 134);
            _lblError.Name = "_lblError";
            _lblError.Size = new Size(360, 22);
            //
            // _btnSave
            //
            _btnSave.Location = new Point(160, 180);
            _btnSave.Name = "_btnSave";
            _btnSave.Size = new Size(120, 36);
            _btnSave.TabIndex = 2;
            _btnSave.Text = "Add category";
            //
            // _btnCancel
            //
            _btnCancel.DialogResult = DialogResult.Cancel;
            _btnCancel.Location = new Point(290, 180);
            _btnCancel.Name = "_btnCancel";
            _btnCancel.Size = new Size(90, 36);
            _btnCancel.TabIndex = 3;
            _btnCancel.Text = "Cancel";
            //
            // frmQuickCategory
            //
            AcceptButton = _btnSave;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            CancelButton = _btnCancel;
            ClientSize = new Size(400, 236);
            Controls.Add(lblName);
            Controls.Add(_txtName);
            Controls.Add(lblDescription);
            Controls.Add(_txtDescription);
            Controls.Add(_lblError);
            Controls.Add(_btnSave);
            Controls.Add(_btnCancel);
            Font = new Font("Segoe UI", 9.5F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmQuickCategory";
            StartPosition = FormStartPosition.CenterParent;
            Text = "New Category";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblName;
        private TextBox _txtName;
        private Label lblDescription;
        private TextBox _txtDescription;
        private Label _lblError;
        private Button _btnSave;
        private Button _btnCancel;
    }
}
