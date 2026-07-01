namespace InventoryAndSalesManagementSystem.Models
{
    public class Product
    {
        public int ProductID { get; set; }
        public string ProductCode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public int? CategoryID { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public int? SupplierID { get; set; }
        public string SupplierName { get; set; } = string.Empty;
        public decimal CostPrice { get; set; }
        public decimal SellingPrice { get; set; }
        public int CurrentStock { get; set; }
        public int ReorderLevel { get; set; }
        public int? MaxStockLevel { get; set; }
        public string UnitOfMeasure { get; set; } = string.Empty;
        public string Barcode { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public bool IsFlaggedForReview { get; set; }
        public DateTime CreatedDate { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? ModifiedBy { get; set; }
        
        public decimal GrossMargin => SellingPrice > 0 ? ((SellingPrice - CostPrice) / SellingPrice) * 100 : 0;
        public string StockStatus
        {
            get
            {
                if (CurrentStock <= 0) return "Out of Stock";
                if (CurrentStock <= ReorderLevel) return "Critical";
                if (CurrentStock <= ReorderLevel * 2) return "Low";
                return "Healthy";
            }
        }
    }
}
