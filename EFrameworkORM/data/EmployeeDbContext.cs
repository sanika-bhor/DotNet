using EFrameWorkORM.Entity;
using Microsoft.EntityFrameworkCore;

namespace EFrameWorkORM.Data
{
    public class EmployeeDbContext:DbContext
    {
        public DbSet<Employee> Employees{get;set; }
        public DbSet<Department> Departments{get;set;}

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // base.OnConfiguring(optionsBuilder);
            if(!optionsBuilder.IsConfigured)
            {
                string connString="server=localhost;port=3306;Database=employeedb;User ID=root;Password=password;";
                optionsBuilder.UseMySQL(connString);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Employee>().HasOne(e => e.Department).WithMany().HasForeignKey(e => e.DeptId);
        }
    }
}