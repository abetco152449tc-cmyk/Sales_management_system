using InventoryAndSalesManagementSystem.Models;

namespace InventoryAndSalesManagementSystem.Views.Interfaces
{
    public interface IPOSView
    {
        // Product Search & Display
        void DisplayProducts(List<Product> products);
        void DisplayRecentlySold(List<Product> products);
        void SetLoading(bool isLoading);
        void ShowStockAlert(string message);
        void ClearSearch();

        // Cart Management
        void DisplayCart(List<CartItem> cartItems);
        void UpdateCartSummary(decimal subtotal, decimal discount, decimal tax, decimal total);
        void ClearCart();
        void ShowCartMessage(string message);

        // Payment
        void SetPaymentMethod(string method);
        void ShowChangeAmount(decimal change);
        void ClearPaymentFields();

        // Payment input (read by the presenter at checkout)
        string SelectedPaymentMethod { get; }   // "Cash" | "MobileMoney" | "Card"
        decimal AmountReceived { get; }
        string PaymentReference { get; }         // MoMo / card reference for non-cash tenders
        string DiscountType { get; }             // "None" | "Senior Citizen" | "PWD"
        string DiscountIdNumber { get; }         // customer's Senior/PWD ID (required when a discount applies)
        void ResetDiscount();
        void ShowReceipt(Transaction sale);

        // General
        void ShowMessage(string message, bool isError = false);
        bool Confirm(string question);
        /// <summary>Re-runs the product list with whatever search / filters are currently on screen.</summary>
        void ReapplyFilters();
        /// <summary>Non-blocking, auto-hiding notice (used by the scan box so a cashier is never interrupted by a dialog).</summary>
        void ShowToast(string message, bool isError = false);
        void SetFocusToSearch();

        // Events
        event EventHandler? FormLoaded;
        event EventHandler<string>? SearchRequested;
        event EventHandler<int>? ProductSelected;
        event EventHandler<int>? ProductQuantityChanged;
        event EventHandler<int>? ProductRemoved;
        event EventHandler<string>? ScanSubmitted;                       // text typed/scanned in the search box + Enter ("5*code" = quantity 5)
        event EventHandler<(int ProductId, int Delta)>? ProductQuantityAdjusted; // +/- keys on a cart row
        event EventHandler? ClearCartRequested;
        event EventHandler? ProcessSaleRequested;
        event EventHandler? SuspendSaleRequested;
        event EventHandler? QuickAddRequested;
        event EventHandler? ViewSuspendedSalesRequested;
        event EventHandler? RefundRequested;
        event EventHandler? DiscountChanged;
    }
}
