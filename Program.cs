using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using InventoryAndSalesManagementSystem.Presenters;
using InventoryAndSalesManagementSystem.Presenters.Interfaces;
using InventoryAndSalesManagementSystem.Services;
using InventoryAndSalesManagementSystem.Services.Interfaces;
using InventoryAndSalesManagementSystem.Views;
using Serilog;
using Serilog.Events;
using System;

namespace InventoryAndSalesManagementSystem
{
    internal static class Program
    {
        public static IServiceProvider? ServiceProvider { get; private set; }

        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // An unexpected error in any screen is logged and reported; the till keeps running.
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (s, e) =>
            {
                Log.Error(e.Exception, "Unhandled error.");
                MessageBox.Show($"Something went wrong: {e.Exception.Message}\n\nThe details were written to the log.",
                    "Unexpected Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            };

            // Build configuration
            var configuration = new ConfigurationBuilder()
                // Next to the program, so a shortcut with a different working folder still starts.
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            // Configure Serilog (file sink; path/interval come from appsettings.json)
            var logPath = configuration["Logging:File:Path"] ?? "Logs/app-.log";
            var rollingInterval = Enum.TryParse<RollingInterval>(
                configuration["Logging:File:RollingInterval"], out var ri) ? ri : RollingInterval.Day;

            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Information()
                .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
                .Enrich.FromLogContext()
                .WriteTo.File(Path.Combine(AppContext.BaseDirectory, logPath), rollingInterval: rollingInterval)
                .CreateLogger();

            try
            {
                Log.Information("Application starting - Sales Management System v{Version}",
                    configuration["AppSettings:Version"] ?? "1.0.0");

                // Setup DI Container
                var services = new ServiceCollection();
                ConfigureServices(services, configuration);
                ServiceProvider = services.BuildServiceProvider();

                // Test database connection
                var dataAccess = Microsoft.Extensions.DependencyInjection.ServiceProviderServiceExtensions.GetRequiredService<IDataAccessService>(ServiceProvider);
                var connectionResult = dataAccess.TestConnectionAsync().Result;

                if (!connectionResult)
                {
                    Log.Error("Database connection failed at startup. Check DefaultConnection in appsettings.json");
                    MessageBox.Show(
                        "Failed to connect to the database. Please check your connection string in appsettings.json",
                        "Database Connection Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                // Bring older databases up to the current schema (roles, discounts, stock history).
                DatabaseUpgrader.EnsureAsync(configuration.GetConnectionString("DefaultConnection")!).GetAwaiter().GetResult();

                Log.Information("Database connection OK. Launching login form.");

                // Run login form
                var loginForm = Microsoft.Extensions.DependencyInjection.ServiceProviderServiceExtensions.GetRequiredService<frmLogin>(ServiceProvider);
                Application.Run(loginForm);

                Log.Information("Application closed normally.");
            }
            catch (Exception ex)
            {
                Log.Fatal(ex, "Application terminated unexpectedly.");
                throw;
            }
            finally
            {
                Log.CloseAndFlush();
            }
        }

        private static void ConfigureServices(IServiceCollection services, IConfiguration configuration)
        {
            // Register Configuration
            services.AddSingleton<IConfiguration>(configuration);

            // Register Services
            services.AddSingleton<IDataAccessService, DataAccessService>();
            services.AddSingleton<ICurrentUserSession, CurrentUserSession>();
            services.AddSingleton<IAuditService, AuditService>();
            services.AddSingleton<IAuthenticationService, AuthenticationService>();
            services.AddSingleton<IFinanceRealtimeService, FinanceRealtimeService>();
            services.AddSingleton<IInventoryService, InventoryService>();
            services.AddSingleton<IPOSService, POSService>();
            services.AddSingleton<IBulkOperationsService, BulkOperationsService>();
            services.AddSingleton<IExpenseService, ExpenseService>();
            services.AddSingleton<ISettingsService, SettingsService>();
            services.AddSingleton<IAuditReportService, AuditReportService>();
            services.AddSingleton<IUserAdminService, UserAdminService>();

            // Register Presenters
            services.AddTransient<ILoginPresenter, LoginPresenter>();
            services.AddTransient<IAdminDashboardPresenter, AdminDashboardPresenter>();
            services.AddTransient<IInventoryPresenter, InventoryPresenter>();
            services.AddTransient<IPOSPresenter, POSPresenter>();

            // Register Views (Forms)
            services.AddTransient<frmLogin>();
            services.AddTransient<frmAdminDashboard>();
            services.AddTransient<frmInventory>();
            services.AddTransient<frmPOS>();
            services.AddTransient<frmSuppliers>();
            services.AddTransient<frmCategories>();
            services.AddTransient<frmExpenses>();
            services.AddTransient<frmUsers>();
            services.AddTransient<frmReports>();
            services.AddTransient<frmSettings>();
            services.AddTransient<frmAuditReport>();
        }
    }

   
}
