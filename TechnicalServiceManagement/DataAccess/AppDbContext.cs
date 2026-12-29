using System;
using System.IO;
using System.Text.Json;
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
                string connectionString = Environment.GetEnvironmentVariable("TSM_CONNECTION_STRING");

                if (string.IsNullOrWhiteSpace(connectionString))
                {
                    string localConfigPath = Path.Combine(AppContext.BaseDirectory, "appsettings.local.json");
                    if (File.Exists(localConfigPath))
                    {
                        using var doc = JsonDocument.Parse(File.ReadAllText(localConfigPath));
                        if (doc.RootElement.TryGetProperty("ConnectionStrings", out var cs) &&
                            cs.TryGetProperty("DefaultConnection", out var defConn))
                        {
                            connectionString = defConn.GetString();
                        }
                    }
                }

                if (string.IsNullOrWhiteSpace(connectionString))
                {
                    throw new InvalidOperationException(
                        "Veritabanı bağlantı dizesi bulunamadı. 'TSM_CONNECTION_STRING' ortam değişkenini veya 'appsettings.local.json' dosyasını yapılandırın.");
                }

                optionsBuilder.UseSqlServer(connectionString);
            }
        }
    }
}