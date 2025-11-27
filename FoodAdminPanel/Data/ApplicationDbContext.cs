using Microsoft.EntityFrameworkCore;
using FoodAdminPanel.Models;
using FoodAdminPanel.Models.ViewModels;

namespace FoodAdminPanel.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<UserMaster> UserMasters { get; set; }
        public DbSet<FoodItem> FoodItems { get; set; }

        // SP result sets
        public DbSet<RecentTransactionViewModel> RecentTransactions { get; set; }
        public DbSet<ProductDistributionViewModel> ProductDistribution { get; set; }
        public DbSet<MonthlyTransactionViewModel> MonthlyTransactions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().HasKey(u => u.UserId);
            modelBuilder.Entity<UserMaster>().HasKey(um => um.UserMasterId);

            modelBuilder.Entity<User>()
                .HasOne(u => u.UserMaster)
                .WithOne(um => um.User)
                .HasForeignKey<UserMaster>(um => um.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<User>().ToTable("Users");
            modelBuilder.Entity<UserMaster>().ToTable("UserMaster");

            modelBuilder.Entity<FoodItem>().ToTable("FoodItems");
            modelBuilder.Entity<FoodItem>().HasKey(f => f.FoodId);

            // Keyless entities for SP results
            modelBuilder.Entity<RecentTransactionViewModel>().HasNoKey();
            modelBuilder.Entity<ProductDistributionViewModel>().HasNoKey();
            modelBuilder.Entity<MonthlyTransactionViewModel>().HasNoKey();


            modelBuilder.Entity<Dashboard>().HasKey(d => d.DashboardId);

            // SP result is keyless
            modelBuilder.Entity<RecentTransactionViewModel>().HasNoKey();
            base.OnModelCreating(modelBuilder);
        }
    }
}
