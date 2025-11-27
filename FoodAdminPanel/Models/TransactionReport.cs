// Models/TransactionReport.cs
using System;

namespace FoodAdminPanel.Models
{
    public class TransactionReport
    {
        public int TransactionId { get; set; }
        public int OrderId { get; set; }
        public string? Name { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public DateTime Date { get; set; }
        public string? OrderType { get; set; }
        public string? Description { get; set; }
        public string? PaymentStatus { get; set; }
        public string? PaymentId { get; set; }
        public string? PaymentType { get; set; }
        public string? KioskId { get; set; }
        
    }
}
