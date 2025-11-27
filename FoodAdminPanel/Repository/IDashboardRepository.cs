using System.Collections.Generic;
using FoodAdminPanel.Models.ViewModels;

namespace FoodAdminPanel.Repository
{
    public interface IDashboardRepository
    {
        int GetTotalOrders();
        decimal GetMonthlyRevenue();
        int GetMonthlyOrders();

        IEnumerable<RecentTransactionViewModel> GetRecentOrders(int count = 5);
        IEnumerable<ProductDistributionViewModel> GetProductDistribution();
        IEnumerable<MonthlyTransactionViewModel> GetMonthlyTransactions();
    }
}
