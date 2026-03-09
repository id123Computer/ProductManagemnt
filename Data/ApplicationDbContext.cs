//using CodeFirstLogin.Models;
using Microsoft.EntityFrameworkCore;
using ProductManagement.Controllers;
using ProductManagement.Models;

namespace ProductManagement.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Product> Products { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<ProductOrder> ProductOrders { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<CProduct> CProducts { get; set; }
        public DbSet<COrder> COrders { get; set; }


    }
}

