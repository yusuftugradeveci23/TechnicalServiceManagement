using Microsoft.EntityFrameworkCore;
using TechnicalServiceManagement.Entities.Concrete;

namespace TechnicalServiceManagement.DataAccess
{
    public class AppDbContext : DbContext
    {
        public DbSet<Customer> Customers { get; set; }
        public DbSet<ServiceRecord> ServiceRecords { get; set; }
        public DbSet<ServiceStatusLog> ServiceStatusLogs { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=TechnicalServiceDb;Trusted_Connection=True;TrustServerCertificate=True;");
            }
        }
    }
}