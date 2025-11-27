namespace FoodAdminPanel.Models.ViewModels
{
    // For Recent Transactions (SP: GetRecentTransactions)
    public class RecentTransactionViewModel
    {
        public string Name { get; set; }       // matches SP column
        public decimal Total { get; set; }     // matches SP column
        public DateTime Date { get; set; }     // matches SP column
    }

    // For Product Distribution Pie Chart (SP: GetOrderTypeDistribution)
    public class ProductDistributionViewModel
    {
        public string Name { get; set; }   // product/category name
        public int Count { get; set; }     // quantity
    }

    // For Monthly Transactions Line Chart (SP: GetKioskTransactionSummary)
    public class MonthlyTransactionViewModel
    {
        public string Month { get; set; }   // month label
        public decimal Amount { get; set; } // transaction total
    }

    // Main Dashboard ViewModel
    public class DashboardViewModel
    {
        public int TotalOrders { get; set; }
        public decimal MonthlyRevenue { get; set; }
        public int MonthlyOrders { get; set; }

        public IEnumerable<RecentTransactionViewModel> RecentOrders { get; set; }
        public IEnumerable<ProductDistributionViewModel> ProductDistribution { get; set; }
        public IEnumerable<MonthlyTransactionViewModel> MonthlyTransactions { get; set; }
    }
}
