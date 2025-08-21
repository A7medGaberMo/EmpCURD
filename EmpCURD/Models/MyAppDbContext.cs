using Microsoft.EntityFrameworkCore;
using System;

namespace EmpCURD.Models
{
    public class AppDbContext : DbContext
    {
        public DbSet<Employee> Employees { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=AHMED-PC\DEPI;Database=EmpCURDDb;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }
}
