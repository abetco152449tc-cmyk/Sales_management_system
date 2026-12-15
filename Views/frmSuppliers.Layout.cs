using InventoryAndSalesManagementSystem.Common;

namespace InventoryAndSalesManagementSystem
{
    public partial class frmSuppliers
    {
        private void ApplyReferenceLayout()
        {
            int S(int v) => DialogTheme.Scale(this, v);
            ClientSize = new Size(S(520), S(440));
            BackColor = Color.White;
            Padding = new Padding(S(20), 0, S(20), S(20));

            pnlTop.BackColor = Color.White; pnlTop.Padding = Padding.Empty; pnlTop.Height = S(120);
            DialogTheme.Caption(lblSupplierName, "Supplier Name", 0, 18, this);
            DialogTheme.Input(txtSupplierName, 0, 40, 480, this);
            DialogTheme.ActionButton(btnAdd, 0, 78, this);
            DialogTheme.ActionButton(btnEdit, 76, 78, this);
            DialogTheme.ActionButton(btnDelete, 152, 78, this);
            ModernTheme.MakePrimary(btnAdd); ModernTheme.MakeSecondary(btnEdit); ModernTheme.MakeDanger(btnDelete);

            var card = DialogTheme.GridCard(dgvSuppliers, this);
            Controls.Add(card);
            Controls.SetChildIndex(card, 0);
        }
    }
}
