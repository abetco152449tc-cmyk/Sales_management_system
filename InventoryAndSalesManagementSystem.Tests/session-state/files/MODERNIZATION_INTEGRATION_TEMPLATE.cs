/*
 * ADMIN DASHBOARD REDESIGN - MODERNIZATION TEMPLATE
 * 
 * This file demonstrates how to integrate ModernTheme styling into frmAdminDashboard.cs
 * Place this code in the InitializeForm() method and other appropriate locations.
 */

using System;
using System.Drawing;
using System.Windows.Forms;
using InventoryAndSalesManagementSystem.Common;

namespace InventoryAndSalesManagementSystem
{
    public partial class frmAdminDashboard
    {
        /// <summary>
        /// Apply modern styling to all dashboard components.
        /// Call this in InitializeForm() after InitializeComponent().
        /// </summary>
        private void ApplyModernStyling()
        {
            // ===== TOP NAVIGATION BAR =====
            // Style the top navigation with modern background
            pnlTopNav.BackColor = ModernTheme.PageBackground;
            lblSystemName.ForeColor = ModernTheme.TextPrimary;
            lblSystemName.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblSystemName.AutoSize = true;

            lblUserInfo.ForeColor = ModernTheme.TextSecondary;
            lblUserInfo.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lblUserInfo.AutoSize = true;

            // ===== SIDEBAR NAVIGATION =====
            pnlSidebar.BackColor = ModernTheme.SidebarBackground;

            // Style all sidebar buttons with modern appearance
            var sidebarButtons = new[] 
            { 
                btnSidebarDashboard, btnSidebarSales, btnSidebarInventory, 
                btnSidebarExpenses, btnSidebarUsers, btnSidebarReports, 
                btnSidebarSettings 
            };

            foreach (var btn in sidebarButtons)
            {
                ModernTheme.StyleSidebarButton(btn, isActive: false);
            }

            // Set dashboard as active by default
            ModernTheme.StyleSidebarButton(btnSidebarDashboard, isActive: true);

            // ===== MAIN CONTENT AREA =====
            ModernTheme.StylePageBackground(pnlMainContent);

            // Page title
            ModernTheme.StyleTitleLabel(lblPageTitle, 32);

            // ===== KPI CARDS ROW 1 =====

            // Today's Sales - Blue Gradient
            ModernTheme.ApplyKpiCardGradient(pnlKPISales, 
                ModernTheme.KpiSalesStart, 
                ModernTheme.KpiSalesEnd);

            StyleKpiCard(pnlKPISales, lblKPISalesTitle, lblKPISalesValue, lblKPISalesTrend);
            lblKPISalesValue.ForeColor = Color.White;
            lblKPISalesTitle.ForeColor = Color.FromArgb(220, 230, 255);
            lblKPISalesTrend.ForeColor = Color.White;
            lblKPISalesBadge.ForeColor = Color.White;
            lblKPISalesBadge.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            // Net Profit - Purple Gradient
            ModernTheme.ApplyKpiCardGradient(pnlKPIProfit, 
                ModernTheme.KpiProfitStart, 
                ModernTheme.KpiProfitEnd);

            StyleKpiCard(pnlKPIProfit, lblKPIProfitTitle, lblKPIProfitValue, lblKPIProfitTrend);
            lblKPIProfitValue.ForeColor = Color.White;
            lblKPIProfitTitle.ForeColor = Color.FromArgb(230, 220, 255);
            lblKPIProfitTrend.ForeColor = Color.White;
            lblKPIProfitBadge.ForeColor = Color.White;
            lblKPIProfitBadge.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            // Transactions - Green/Blue Gradient
            ModernTheme.ApplyModernPanelStyle(pnlKPITransactions, addShadow: true);
            pnlKPITransactions.BackColor = ModernTheme.CardBackground;

            StyleKpiCard(pnlKPITransactions, lblKPITransactionsTitle, lblKPITransactionsValue, null);
            lblKPITransactionsValue.ForeColor = ModernTheme.TextPrimary;
            lblKPITransactionsTitle.ForeColor = ModernTheme.TextSecondary;
            lblKPITransactionsBadge.ForeColor = ModernTheme.TextLight;
            lblKPITransactionsBadge.Font = new Font("Segoe UI", 9F, FontStyle.Regular);

            // ===== KPI CARDS ROW 2 =====

            // Best Seller - Inventory Green Gradient
            ModernTheme.ApplyKpiCardGradient(pnlKPIBestSeller, 
                ModernTheme.KpiInventoryStart, 
                ModernTheme.KpiInventoryEnd);

            StyleKpiCard(pnlKPIBestSeller, lblKPIBestSellerTitle, lblKPIBestSellerValue, null);
            lblKPIBestSellerValue.ForeColor = Color.White;
            lblKPIBestSellerTitle.ForeColor = Color.FromArgb(200, 240, 200);
            lblKPIBestSellerBadge.ForeColor = Color.White;
            lblKPIBestSellerBadge.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            // Active Users - Blue Gradient
            ModernTheme.ApplyKpiCardGradient(pnlKPIUsers, 
                ModernTheme.KpiSalesStart, 
                ModernTheme.KpiSalesEnd);

            StyleKpiCard(pnlKPIUsers, lblKPIUsersTitle, lblKPIUsersValue, null);
            lblKPIUsersValue.ForeColor = Color.White;
            lblKPIUsersTitle.ForeColor = Color.FromArgb(220, 230, 255);
            lblKPIUsersBadge.ForeColor = Color.White;
            lblKPIUsersBadge.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            // Low Stock - Red/Coral Gradient
            ModernTheme.ApplyKpiCardGradient(pnlKPILowStock, 
                ModernTheme.KpiAlertsStart, 
                ModernTheme.KpiAlertsEnd);

            StyleKpiCard(pnlKPILowStock, lblKPILowStockTitle, lblKPILowStockValue, null);
            lblKPILowStockValue.ForeColor = Color.White;
            lblKPILowStockTitle.ForeColor = Color.FromArgb(255, 220, 220);
            lblKPILowStockBadge.ForeColor = Color.White;
            lblKPILowStockBadge.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            // ===== ALERTS AND ACTIVITY CARDS =====
            ModernTheme.ApplyModernPanelStyle(pnlAlertsCard, addShadow: true);
            ModernTheme.ApplyModernPanelStyle(pnlActivityCard, addShadow: true);

            StyleCardHeader(lblAlertsTitle, "⚠️ System Alerts");
            StyleCardHeader(lblActivityTitle, "📋 Recent Activity");

            // ===== QUICK ACTIONS =====
            pnlQuickActions.BackColor = ModernTheme.PageBackground;
            ModernTheme.StyleTitleLabel(lblQuickActionsTitle, 16);
            lblQuickActionsTitle.ForeColor = ModernTheme.TextPrimary;

            var quickActionButtons = new[] 
            { 
                btnActionViewSales, btnActionAddProduct, btnActionViewInventory, 
                btnActionGenerateReport, btnActionManageExpenses, btnActionManageUsers 
            };

            foreach (var btn in quickActionButtons)
            {
                ModernTheme.ApplyModernButtonStyle(btn, ModernTheme.AccentBlue, Color.White);
                btn.Height = 48;
                btn.FlatAppearance.BorderSize = 0;
            }

            // ===== STATUS BAR =====
            statusStrip.BackColor = Color.White;
            statusLabelLive.ForeColor = ModernTheme.TextPrimary;
            statusLabelDateTime.ForeColor = ModernTheme.TextSecondary;
            statusLabelRefresh.ForeColor = ModernTheme.TextSecondary;
        }

        /// <summary>
        /// Helper method to style KPI card components consistently.
        /// </summary>
        private void StyleKpiCard(Panel cardPanel, Label titleLabel, Label valueLabel, Label? trendLabel)
        {
            // Title styling
            if (titleLabel != null)
            {
                ModernTheme.StyleCardTitleLabel(titleLabel);
                titleLabel.Margin = new Padding(20, 15, 20, 5);
                titleLabel.AutoSize = true;
            }

            // Value styling
            if (valueLabel != null)
            {
                ModernTheme.StyleCardValueLabel(valueLabel);
                valueLabel.Margin = new Padding(20, 5, 20, 5);
                valueLabel.AutoSize = true;
            }

            // Trend styling (if present)
            if (trendLabel != null)
            {
                trendLabel.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
                trendLabel.Margin = new Padding(20, 5, 20, 15);
                trendLabel.AutoSize = true;
            }

            // Apply padding
            cardPanel.Padding = new Padding(0, 0, 0, 0);
        }

        /// <summary>
        /// Helper method to style card section headers.
        /// </summary>
        private void StyleCardHeader(Label headerLabel, string title)
        {
            headerLabel.Text = title;
            headerLabel.ForeColor = ModernTheme.TextPrimary;
            headerLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            headerLabel.AutoSize = true;
            headerLabel.Margin = new Padding(20, 15, 20, 10);
        }

        /// <summary>
        /// Updates sidebar button active state with modern styling.
        /// Call this whenever the user clicks a sidebar button.
        /// </summary>
        private void UpdateSidebarSelectionModern(Button selectedButton)
        {
            var allButtons = new[] 
            { 
                btnSidebarDashboard, btnSidebarSales, btnSidebarInventory, 
                btnSidebarExpenses, btnSidebarUsers, btnSidebarReports, 
                btnSidebarSettings 
            };

            foreach (var btn in allButtons)
            {
                ModernTheme.StyleSidebarButton(btn, isActive: false);
            }

            ModernTheme.StyleSidebarButton(selectedButton, isActive: true);
        }
    }
}

/*
 * ============================================================================
 * INTEGRATION CHECKLIST
 * ============================================================================
 * 
 * Step 1: Add "using InventoryAndSalesManagementSystem.Common;" at the top
 * Step 2: Add ApplyModernStyling() call in InitializeForm() method
 * Step 3: Replace UpdateSidebarSelection() with UpdateSidebarSelectionModern()
 * Step 4: Compile and test
 * Step 5: Adjust colors as needed using ModernTheme constants
 * Step 6: Verify all controls display correctly
 * Step 7: Test responsive layout
 * Step 8: Cross-check for any rendering issues
 * 
 * ============================================================================
 * COLOR CUSTOMIZATION GUIDE
 * ============================================================================
 * 
 * To change the sidebar color globally:
 *   ModernTheme.SidebarBackground = Color.FromArgb(26, 46, 74);
 * 
 * To change accent color (active state):
 *   ModernTheme.AccentBlue = Color.FromArgb(0, 120, 212);
 * 
 * To adjust corner radius for all cards:
 *   ModernTheme.CornerRadius = 15; // in ModernTheme.cs
 * 
 * To change specific card gradient:
 *   ModernTheme.ApplyKpiCardGradient(pnlKPISales, 
 *       Color.FromArgb(100, 150, 200),
 *       Color.FromArgb(50, 100, 150));
 * 
 * ============================================================================
 * TROUBLESHOOTING
 * ============================================================================
 * 
 * Issue: Cards don't show gradients
 * Solution: Ensure pnlKPISales.AutoSize = false and size is set
 * 
 * Issue: Text color is wrong on gradient cards
 * Solution: Explicitly set lblKPISalesValue.ForeColor = Color.White
 * 
 * Issue: Sidebar buttons don't respond to hover
 * Solution: Check that ModernTheme.StyleSidebarButton() is called
 * 
 * Issue: Rounded corners not visible
 * Solution: Ensure card panels have Paint event handler attached
 * 
 * ============================================================================
 * PERFORMANCE NOTES
 * ============================================================================
 * 
 * - Gradients are drawn using LinearGradientBrush (efficient)
 * - Shadows are simple polygons (minimal overhead)
 * - No heavy animations or effects
 * - Should have <5ms paint time per card
 * - Responsive layout uses SetBounds (no reflow overhead)
 * 
 * ============================================================================
 */
