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

        // General
        void ShowMessage(string message, bool isError = false);
        void SetFocusToSearch();

        // Events
        event EventHandler? FormLoaded;
        event EventHandler<string>? SearchRequested;
        event EventHandler<int>? ProductSelected;
        event EventHandler<int>? ProductQuantityChanged;
        event EventHandler<int>? ProductRemoved;
        event EventHandler? ClearCartRequested;
        event EventHandler? ProcessSaleRequested;
        event EventHandler? SuspendSaleRequested;
        event EventHandler? QuickAddRequested;
        event EventHandler? ViewSuspendedSalesRequested;
        event EventHandler? RefundRequested;
    }
}
