using System.Data.SqlClient;
using InventoryAndSalesManagementSystem.Common;
using InventoryAndSalesManagementSystem.Models;
using InventoryAndSalesManagementSystem.Services.Interfaces;

namespace InventoryAndSalesManagementSystem
{
    /// <summary>
    /// Phase 7 product editor. A single modal dialog that handles creating a product (Add),
    /// updating an existing one (Edit, pre-populated), and cloning one as a brand-new record
    /// (Duplicate). It follows the app's established sibling-dialog pattern (frmCategories,
    /// frmSuppliers, frmQuickAdd): it takes its services in the constructor and talks to
    /// <see cref="IInventoryService"/> directly rather than going through a full MVP triad.
    ///
    /// The caller sets the mode with one of <see cref="PrepareForAdd"/>,
    /// <see cref="PrepareForEdit"/> or <see cref="PrepareForDuplicate"/> before calling
    /// <see cref="Form.ShowDialog()"/>, then refreshes its grid when the result is
    /// <see cref="DialogResult.OK"/>.
    /// </summary>
    public partial class frmProductEditor : Form
    {
        private enum EditorMode { Add, Edit, Duplicate }

        private readonly IInventoryService _inventoryService;
        private readonly ICurrentUserSession _session;

        private EditorMode _mode = EditorMode.Add;
        private Product? _source;
        private int _editingProductId;

        // Set once anything is persisted so the dialog returns OK (and the grid refreshes) even
        // when the last thing the user does is Save & New then Cancel.
        private bool _anySaved;

        public frmProductEditor(IInventoryService inventoryService, ICurrentUserSession session)
        {
            InitializeComponent();
            _inventoryService = inventoryService;
            _session = session;
            WireUpEventHandlers();
            AddNewCategoryButton();
            ModernTheme.MakePrimary(btnSave);
            ModernTheme.MakeSecondary(btnSaveAndNew);
            ModernTheme.MakeSecondary(btnReset);
            ModernTheme.Apply(this);
        }

        private readonly Button _btnNewCategory = new() { Text = "+ New", Size = new Size(60, 27) };

        // "+ New" next to the category dropdown: add a category without leaving the editor.
        private void AddNewCategoryButton()
        {
            _btnNewCategory.SetBounds(cmbCategory.Right + DialogTheme.Scale(this, 6), cmbCategory.Top - 1,
                DialogTheme.Scale(this, 66), cmbCategory.Height + 2);
            _btnNewCategory.Click += async (s, e) =>
            {
                using var dlg = new frmQuickCategory(_inventoryService);
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                await LoadLookupsAsync();
                TrySelectValue(cmbCategory, dlg.CreatedCategoryId);
            };
            cmbCategory.Parent!.Controls.Add(_btnNewCategory);
            _btnNewCategory.BringToFront();
        }

        #region Public mode setup

        /// <summary>Configure the dialog to create a new product.</summary>
        public void PrepareForAdd()
        {
            _mode = EditorMode.Add;
            _source = null;
            _editingProductId = 0;
        }

        /// <summary>Configure the dialog to edit an existing product, pre-populated from it.</summary>
        public void PrepareForEdit(Product source)
        {
            _mode = EditorMode.Edit;
            _source = source;
            _editingProductId = source.ProductID;
        }

        /// <summary>Configure the dialog to create a new product pre-filled from an existing one.</summary>
        public void PrepareForDuplicate(Product source)
        {
            _mode = EditorMode.Duplicate;
            _source = source;
            _editingProductId = 0;
        }

        #endregion

        private void WireUpEventHandlers()
        {
            this.Load += FrmProductEditor_Load;
            this.AcceptButton = btnSave;

            btnSave.Click += BtnSave_Click;
            btnSaveAndNew.Click += BtnSaveAndNew_Click;
            btnReset.Click += BtnReset_Click;
            btnCancel.Click += BtnCancel_Click;
            this.FormClosing += FrmProductEditor_FormClosing;

            // Live gross-margin readout mirrors Product.GrossMargin.
            numCost.ValueChanged += (s, e) => UpdateMargin();
            numSelling.ValueChanged += (s, e) => UpdateMargin();
        }

        private async void FrmProductEditor_Load(object? sender, EventArgs e)
        {
            await LoadLookupsAsync();
            ApplyMode();
            txtName.Focus();
        }

        private async Task LoadLookupsAsync()
        {
            try
            {
                // A product already in a deactivated category must keep showing it.
                var categories = (await _inventoryService.GetAllCategoriesAsync(includeInactive: true))
                    .Where(c => c.IsActive || c.CategoryID == _source?.CategoryID).ToList();
                // Placeholder first so the combo can represent "nothing chosen" (CategoryID 0),
                // which the validator rejects as a required field.
                categories.Insert(0, new Category { CategoryID = 0, CategoryName = "-- Select category --" });
                cmbCategory.DataSource = categories;
                cmbCategory.DisplayMember = "CategoryName";
                cmbCategory.ValueMember = "CategoryID";

                var suppliers = await _inventoryService.GetAllSuppliersAsync();
                // Supplier is optional, so its placeholder means "no supplier" (SupplierID -> null).
                suppliers.Insert(0, new Supplier { SupplierID = 0, SupplierName = "(None)" });
                cmbSupplier.DataSource = suppliers;
                cmbSupplier.DisplayMember = "SupplierName";
                cmbSupplier.ValueMember = "SupplierID";
            }
            catch (Exception ex)
            {
                ShowInline($"Could not load categories/suppliers: {ex.Message}", isError: true);
            }
        }

        private void ApplyMode()
        {
            switch (_mode)
            {
                case EditorMode.Add:
                    this.Text = "Add Product";
                    lblTitle.Text = "Add New Product";
                    txtCode.ReadOnly = false;
                    txtCode.BackColor = SystemColors.Window;
                    lblCodeHint.Visible = true;
                    numCurrentStock.Enabled = true;
                    lblStockHint.Visible = false;
                    btnSaveAndNew.Visible = true;
                    break;

                case EditorMode.Edit:
                    this.Text = "Edit Product";
                    lblTitle.Text = "Edit Product";
                    // Product code is the immutable business key; UpdateProductAsync never changes it,
                    // so it is shown read-only rather than as an editable field that silently does nothing.
                    txtCode.ReadOnly = true;
                    txtCode.BackColor = SystemColors.Control;
                    lblCodeHint.Visible = false;
                    // Stock moves through Stock-In, and UpdateProductAsync deliberately leaves CurrentStock
                    // untouched, so the field is read-only here with an explanatory hint.
                    numCurrentStock.Enabled = false;
                    lblStockHint.Visible = true;
                    btnSaveAndNew.Visible = false;
                    break;

                case EditorMode.Duplicate:
                    this.Text = "Duplicate Product";
                    lblTitle.Text = "Duplicate Product (saves as new)";
                    txtCode.ReadOnly = false;
                    txtCode.BackColor = SystemColors.Window;
                    lblCodeHint.Visible = true;
                    numCurrentStock.Enabled = true;
                    lblStockHint.Visible = false;
                    btnSaveAndNew.Visible = true;
                    break;
            }

            PopulateFields();
        }

        private void PopulateFields()
        {
            HideInline();

            if (_source == null)
            {
                // Blank Add form.
                txtCode.Text = string.Empty;
                txtName.Text = string.Empty;
                TrySelectValue(cmbCategory, 0);
                TrySelectValue(cmbSupplier, 0);
                SelectUnit("Bottle");
                txtBarcode.Text = string.Empty;
                chkActive.Checked = true;
                numCost.Value = 0;
                numSelling.Value = 0;
                numCurrentStock.Value = 0;
                numReorderLevel.Value = 0;
                numMaxStock.Value = 0;
            }
            else
            {
                bool duplicate = _mode == EditorMode.Duplicate;

                // A duplicate must not reuse the unique code; blank it so a fresh one is generated.
                txtCode.Text = duplicate ? string.Empty : _source.ProductCode;
                // Nudge the name so the clone is clearly distinct from its original.
                txtName.Text = duplicate ? _source.ProductName + " (Copy)" : _source.ProductName;
                TrySelectValue(cmbCategory, _source.CategoryID ?? 0);
                TrySelectValue(cmbSupplier, _source.SupplierID ?? 0);
                SelectUnit(string.IsNullOrWhiteSpace(_source.UnitOfMeasure) ? "Bottle" : _source.UnitOfMeasure);
                txtBarcode.Text = duplicate ? string.Empty : _source.Barcode; // barcodes identify one product
                chkActive.Checked = _source.IsActive;
                numCost.Value = ClampMoney(_source.CostPrice);
                numSelling.Value = ClampMoney(_source.SellingPrice);
                // A clone starts empty; its stock is built up through Stock-In afterwards.
                numCurrentStock.Value = duplicate ? 0 : ClampCount(_source.CurrentStock);
                numReorderLevel.Value = ClampCount(_source.ReorderLevel);
                numMaxStock.Value = _source.MaxStockLevel.HasValue ? ClampCount(_source.MaxStockLevel.Value) : 0;
            }

            UpdateMargin();
        }

        #region Buttons

        private async void BtnSave_Click(object? sender, EventArgs e)
        {
            if (await TrySaveAsync())
            {
                DialogResult = DialogResult.OK;
                Close();
            }
        }

        private async void BtnSaveAndNew_Click(object? sender, EventArgs e)
        {
            if (await TrySaveAsync())
            {
                // Stay open for rapid data entry: switch to a blank Add form and confirm inline.
                _mode = EditorMode.Add;
                _source = null;
                _editingProductId = 0;
                ApplyMode();
                ShowInline("Product saved. Enter the next one.", isError: false);
                txtName.Focus();
            }
        }

        private void BtnReset_Click(object? sender, EventArgs e)
        {
            // Restore the fields to their original state for the current mode.
            PopulateFields();
        }

        private void BtnCancel_Click(object? sender, EventArgs e)
        {
            Close();
        }

        private void FrmProductEditor_FormClosing(object? sender, FormClosingEventArgs e)
        {
            // If the user saved at least once (e.g. via Save & New) but is now cancelling/closing,
            // still report OK so the inventory grid refreshes to show what was persisted.
            if (_anySaved && DialogResult != DialogResult.OK)
            {
                DialogResult = DialogResult.OK;
            }
        }

        #endregion

        #region Save

        private async Task<bool> TrySaveAsync()
        {
            int categoryId = cmbCategory.SelectedValue is int cid ? cid : 0;
            int supplierId = cmbSupplier.SelectedValue is int sid ? sid : 0;
            int reorderLevel = (int)numReorderLevel.Value;
            int maxStock = (int)numMaxStock.Value;

            var error = ProductValidator.Validate(
                txtName.Text,
                categoryId,
                numSelling.Value,
                numCost.Value,
                reorderLevel,
                maxStock == 0 ? (int?)null : maxStock,
                cmbUnit.Text,
                requireUnit: true);

            if (error != null)
            {
                ShowInline(error, isError: true);
                return false;
            }

            bool creating = _mode != EditorMode.Edit;

            var product = new Product
            {
                ProductID = _editingProductId,
                ProductName = txtName.Text.Trim(),
                CategoryID = categoryId,
                SupplierID = supplierId > 0 ? supplierId : (int?)null,
                CostPrice = numCost.Value,
                SellingPrice = numSelling.Value,
                ReorderLevel = reorderLevel,
                MaxStockLevel = maxStock > 0 ? maxStock : (int?)null,
                UnitOfMeasure = cmbUnit.Text.Trim(),
                Barcode = txtBarcode.Text.Trim(),
                IsActive = chkActive.Checked,
                // Only the POS quick-add flags products for review; a full editor entry is complete.
                IsFlaggedForReview = false,
                CurrentStock = (int)numCurrentStock.Value,
                // UpdateProductAsync leaves the code alone; for a new record generate one if the
                // user left the field blank.
                ProductCode = creating
                    ? (string.IsNullOrWhiteSpace(txtCode.Text) ? GenerateProductCode() : txtCode.Text.Trim())
                    : (_source?.ProductCode ?? txtCode.Text.Trim())
            };

            try
            {
                // Two products with the same barcode would make scanning at the till ambiguous.
                if (product.Barcode.Length > 0)
                {
                    var other = (await _inventoryService.GetAllProductsAsync()).FirstOrDefault(p =>
                        p.ProductID != (creating ? 0 : product.ProductID) &&
                        string.Equals(p.Barcode, product.Barcode, StringComparison.OrdinalIgnoreCase));
                    if (other != null)
                    {
                        ShowInline($"Barcode already belongs to \"{other.ProductName}\".", isError: true);
                        txtBarcode.Focus();
                        return false;
                    }
                }

                bool ok = creating
                    ? await _inventoryService.CreateProductAsync(product, _session.UserId)
                    : await _inventoryService.UpdateProductAsync(product, _session.UserId);

                if (!ok)
                {
                    ShowInline("The product could not be saved. Please try again.", isError: true);
                    return false;
                }

                _anySaved = true;
                return true;
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                // Unique-constraint violation on ProductCode.
                ShowInline($"A product with code \"{product.ProductCode}\" already exists. Use a different code.", isError: true);
                txtCode.Focus();
                return false;
            }
            catch (Exception ex)
            {
                ShowInline($"Error saving product: {ex.Message}", isError: true);
                return false;
            }
        }

        // Millisecond precision plus a small random suffix so back-to-back creates (Duplicate right
        // after Add, or rapid Save & New) can't generate the same code and trip the UNIQUE
        // constraint on Products.ProductCode. A same-second generator did exactly that.
        private static string GenerateProductCode() =>
            $"PRD-{DateTime.Now:yyyyMMddHHmmssfff}{Random.Shared.Next(100, 1000)}";

        #endregion

        #region Helpers

        private void UpdateMargin()
        {
            decimal selling = numSelling.Value;
            decimal cost = numCost.Value;
            decimal margin = selling > 0 ? ((selling - cost) / selling) * 100 : 0;
            lblMargin.Text = $"{margin:N1}%";
            lblMargin.ForeColor = margin < 0
                ? Color.FromArgb(185, 28, 28)      // selling below cost -> loss
                : Color.FromArgb(15, 118, 110);
        }

        // The unit is a fixed dropdown (Bottle, Sachet, ...). A product saved earlier with another
        // unit keeps it: that value is added to the list instead of being silently changed.
        private void SelectUnit(string unit)
        {
            unit = unit.Trim();
            int idx = cmbUnit.FindStringExact(unit);
            if (idx < 0 && unit.Length > 0) idx = cmbUnit.Items.Add(unit);
            cmbUnit.SelectedIndex = idx >= 0 ? idx : 0;
        }

        private static void TrySelectValue(ComboBox combo, int value)
        {
            // Falls back to the placeholder when the product's stored id isn't in the list
            // (e.g. its category was since deactivated and filtered out of the lookup).
            combo.SelectedValue = value;
            if (combo.SelectedValue is int sv && sv == value) return;
            if (combo.Items.Count > 0) combo.SelectedIndex = 0;
        }

        private static decimal ClampMoney(decimal value) =>
            value < 0 ? 0 : (value > 1000000 ? 1000000 : value);

        private static decimal ClampCount(int value) =>
            value < 0 ? 0 : (value > 1000000 ? 1000000 : value);

        private void ShowInline(string message, bool isError)
        {
            lblMessage.Text = message;
            lblMessage.ForeColor = isError ? AppConstants.Colors.ErrorText : AppConstants.Colors.SuccessText;
            lblMessage.BackColor = isError ? AppConstants.Colors.ErrorBackground : AppConstants.Colors.SuccessBackground;
            lblMessage.Visible = true;
        }

        private void HideInline() => lblMessage.Visible = false;

        #endregion
    }
}
