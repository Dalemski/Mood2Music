// filepath: /Users/dalemski/Desktop/Individual_Project/DataAccessLayer/ApplicationDbContextFactory.cs
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace DataAccessLayer
{
    public class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
    {
        public ApplicationDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();

            // Use SQL Server
            optionsBuilder.UseSqlServer(
                "Your DataBase Connection String Here");

            return new ApplicationDbContext(optionsBuilder.Options);
        }
    }
}