using FoodAdminPanel.Models.ViewModels;
using FoodAdminPanel.Repository;
using Microsoft.AspNetCore.Mvc;

namespace FoodAdminPanel.Controllers
{
    public class DashboardController : Controller
    {
        private readonly IDashboardRepository _dashboardRepo;

        public DashboardController(IDashboardRepository dashboardRepo)
        {
            _dashboardRepo = dashboardRepo;
        }

        public IActionResult Dashboard()
        {
            var model = new DashboardViewModel
            {
                TotalOrders = _dashboardRepo.GetTotalOrders(),
                MonthlyRevenue = _dashboardRepo.GetMonthlyRevenue(),
                MonthlyOrders = _dashboardRepo.GetMonthlyOrders(),
                RecentOrders = _dashboardRepo.GetRecentOrders(),
                ProductDistribution = _dashboardRepo.GetProductDistribution(),
                MonthlyTransactions = _dashboardRepo.GetMonthlyTransactions()
            };

            return View(model);
        }
    }
}
