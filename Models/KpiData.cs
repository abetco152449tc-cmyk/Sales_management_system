namespace InventoryAndSalesManagementSystem.Models
{
    public class KpiData
    {
        public decimal TodaysSales { get; set; }
        public string SalesTrend { get; set; } = string.Empty;
        
        public decimal NetProfit { get; set; }
        public string ProfitTrend { get; set; } = string.Empty;
        
        public int TransactionsToday { get; set; }
        public string TransactionsSubtitle { get; set; } = string.Empty;
        
        public string BestSellerProduct { get; set; } = string.Empty;
        public string BestSellerSubtitle { get; set; } = string.Empty;
        
        public string ActiveUsers { get; set; } = string.Empty;
        public string ActiveUsersSubtitle { get; set; } = string.Empty;
        
        public int LowStockCount { get; set; }
        public string LowStockSubtitle { get; set; } = string.Empty;
        
        public DateTime LastUpdate { get; set; }
    }
}