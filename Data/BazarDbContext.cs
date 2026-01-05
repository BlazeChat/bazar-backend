using BazarAPI.Model;
using Microsoft.EntityFrameworkCore;

namespace BazarAPI.Data
{
    public class BazarDbContext : DbContext
    {
        public BazarDbContext(DbContextOptions options) : base(options)
        {
        }
       // public DbSet<Customer> Customers { get; set; }
        public DbSet<NewUserRegistration> NewUserRegistrations { get; set; }
        
    }
}
