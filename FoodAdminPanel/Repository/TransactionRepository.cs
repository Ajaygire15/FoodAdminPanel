// Repository/TransactionRepository.cs
using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using FoodAdminPanel.Models;
using FoodAdminPanel.Models.ViewModels;

namespace FoodAdminPanel.Repository
{
    public class TransactionRepository
    {
        private readonly string _connectionString;

        public TransactionRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public TransactionReportViewModel GetReport(string? searchTerm, DateTime? startDate, DateTime? endDate, int pageIndex, int pageSize)
        {
            var vm = new TransactionReportViewModel
            {
                SearchTerm = searchTerm,
                StartDate = startDate,
                EndDate = endDate,
                PageIndex = pageIndex,
                PageSize = pageSize
            };

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("GetTransactionReport", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@SearchTerm", string.IsNullOrWhiteSpace(searchTerm) ? (object)DBNull.Value : searchTerm);
            cmd.Parameters.AddWithValue("@StartDate", startDate.HasValue ? startDate.Value : (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@EndDate", endDate.HasValue ? endDate.Value : (object)DBNull.Value);
            //cmd.Parameters.AddWithValue("@PageIndex", pageIndex);
            //cmd.Parameters.AddWithValue("@PageSize", pageSize);

            conn.Open();
            using var reader = cmd.ExecuteReader();

            var list = new List<TransactionReport>();

            // Result set 1: paged data
            while (reader.Read())
            {
                list.Add(new TransactionReport
                {
                    TransactionId = reader.GetInt32(reader.GetOrdinal("TransactionId")),
                 
                    OrderId = Convert.ToInt32(reader["OrderId"]),
                    Name = reader["Name"] as string,
                    Quantity = Convert.ToInt32(reader["Quantity"]),
                    Price = Convert.ToDecimal(reader["Price"]),
                    Date = Convert.ToDateTime(reader["Date"]),
                    OrderType = reader["OrderType"] as string,
                    Description = reader["Description"] as string,
                    PaymentStatus = reader["PaymentStatus"] as string,
                    PaymentId = reader["PaymentId"] as string,
                    PaymentType = reader["PaymentType"] as string,
                    KioskId = reader["KioskId"] as string
                });
            }

            vm.Transactions = list;

            // Result set 2: total count
            if (reader.NextResult() && reader.Read())
            {
                vm.TotalRecords = reader.GetInt32(0);
            }

            return vm;
        }
    }
}
