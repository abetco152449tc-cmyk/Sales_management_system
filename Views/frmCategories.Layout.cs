using InventoryAndSalesManagementSystem.Common;

namespace InventoryAndSalesManagementSystem
{
    public partial class frmCategories
    {
        private void ApplyReferenceLayout()
        {
            int S(int v) => DialogTheme.Scale(this, v);
            ClientSize = new Size(S(540), S(470));
            BackColor = Color.White;
            Padding = new Padding(S(20), 0, S(20), S(20));

            pnlTop.BackColor = Color.White; pnlTop.Padding = Padding.Empty; pnlTop.Height = S(158);
            // controls were laid out inside the form's padding, so offsets here are relative to pnlTop
            DialogTheme.Caption(lblCategoryName, "Category Name", 0, 18, this);
            DialogTheme.Caption(lblDescription, "Description", 236, 18, this);
            DialogTheme.Input(txtCategoryName, 0, 40, 224, this);
            DialogTheme.Input(txtDescription, 236, 40, 262, this);
            txtCategoryName.PlaceholderText = "e.g. Antibiotics";
            chkActive.Location = new Point(0, S(80)); chkActive.Font = new Font("Segoe UI", 8.5F); chkActive.BackColor = Color.White;
            DialogTheme.ActionButton(btnAdd, 0, 112, this);
            DialogTheme.ActionButton(btnEdit, 76, 112, this);
            DialogTheme.ActionButton(btnDelete, 152, 112, this);
            ModernTheme.MakePrimary(btnAdd); ModernTheme.MakeSecondary(btnEdit); ModernTheme.MakeDanger(btnDelete);

            var card = DialogTheme.GridCard(dgvCategories, this);
            Controls.Add(card);
            Controls.SetChildIndex(card, 0);
            dgvCategories.Columns["CategoryID"].FillWeight = 40;
            dgvCategories.Columns[1].MinimumWidth = S(150);
        }
    }
}
