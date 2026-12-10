
using System.Windows;
using Microsoft.EntityFrameworkCore;
using PerfintHealthcareApp.Data;

namespace PerfintHealthcareApp
{
    public partial class App : Application
    {
        public static AppDbContext CreateDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlServer(
                    @"Server=localhost;Database=PerfintDB;Trusted_Connection=True;TrustServerCertificate=True;")
                .Options;

            return new AppDbContext(options);
        }
    }
}
