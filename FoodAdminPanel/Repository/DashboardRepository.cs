using FoodAdminPanel.Data;
using FoodAdminPanel.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace FoodAdminPanel.Repository
{
    public class DashboardRepository : IDashboardRepository
    {
        private readonly ApplicationDbContext _context;

        public DashboardRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public int GetTotalOrders()
        {
            try
            {
                var result = _context.Database
                    .SqlQueryRaw<int>("EXEC GetMonthlyOrderCount")
                    .AsEnumerable()
                    .FirstOrDefault();

                return result;
            }
            catch (Exception ex)
            {
                // log ex if needed
                return 0;
            }
        }

        public decimal GetMonthlyRevenue()
        {
            try
            {
                var result = _context.Database
                    .SqlQueryRaw<decimal>("EXEC GetKioskTransactionSummary")
                    .AsEnumerable()
                    .FirstOrDefault();

                return result;
            }
            catch (Exception ex)
            {
                return 0m;
            }
        }

        public int GetMonthlyOrders()
        {
            try
            {
                var result = _context.Database
                    .SqlQueryRaw<int>("EXEC GetMonthlyOrders")
                    .AsEnumerable()
                    .FirstOrDefault();

                return result;
            }
            catch (Exception)
            {
                return 0;
            }
        }


        public IEnumerable<RecentTransactionViewModel> GetRecentOrders(int count = 5)
        {
            try
            {
                return _context.RecentTransactions
                    .FromSqlRaw("EXEC GetRecentTransactions")
                    .ToList();
            }
            catch (Exception ex)
            {
                return Enumerable.Empty<RecentTransactionViewModel>();
            }
        }

        public IEnumerable<ProductDistributionViewModel> GetProductDistribution()
        {
            try
            {
                return _context.ProductDistribution
                    .FromSqlRaw("EXEC GetOrderTypeDistribution")
                    .ToList();
            }
            catch (Exception)
            {
                return Enumerable.Empty<ProductDistributionViewModel>();
            }
        }

        public IEnumerable<MonthlyTransactionViewModel> GetMonthlyTransactions()
        {
            try
            {
                return _context.MonthlyTransactions
                    .FromSqlRaw("EXEC GetKioskTransactionSummary")
                    .ToList();
            }
            catch (Exception ex)
            {
                return Enumerable.Empty<MonthlyTransactionViewModel>();
            }
        }
    }
}
