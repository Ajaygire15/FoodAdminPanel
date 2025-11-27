// Controllers/TransactionController.cs
using System;
using Microsoft.AspNetCore.Mvc;
using FoodAdminPanel.Repository;

namespace FoodAdminPanel.Controllers
{
    public class TransactionController : Controller
    {
        private readonly TransactionRepository _repo;

        public TransactionController(TransactionRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public IActionResult TransactionReport(string? searchTerm, DateTime? startDate, DateTime? endDate, int pageIndex = 1, int pageSize = 10)
        {
            var vm = _repo.GetReport(searchTerm, startDate, endDate, pageIndex, pageSize);
            return View(vm);
        }
    }
}
