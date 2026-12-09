using Microsoft.EntityFrameworkCore;
using EmployeeManagement.Models;


namespace EmployeeManagement.Data
{
    public class EmployeeDbContext:DbContext
    {
        public EmployeeDbContext(DbContextOptions<EmployeeDbContext> options) : base(options)
        {

        }

    public DbSet<Employee> Employees{ get; set; }
    }
}

