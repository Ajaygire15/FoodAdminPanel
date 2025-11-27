// Models/ViewModels/TransactionReportViewModel.cs
using System;
using System.Collections.Generic;

namespace FoodAdminPanel.Models.ViewModels
{
    public class TransactionReportViewModel
    {
        public List<TransactionReport> Transactions { get; set; } = new();

        // Filters
        public string? SearchTerm { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        // Server-side paging
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int TotalRecords { get; set; }
        public int TotalPages => PageSize <= 0 ? 0 : (int)Math.Ceiling((double)TotalRecords / PageSize);
    }
}
