namespace InventoryAndSalesManagementSystem.Models
{
    public class CartItem
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string ProductCode { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal Subtotal => UnitPrice * Quantity;
        public int AvailableStock { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string Barcode { get; set; } = string.Empty;
    }
}
