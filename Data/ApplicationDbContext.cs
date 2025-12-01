using Microsoft.EntityFrameworkCore;
using PeopleHub.Models.Entities;

namespace PeopleHub.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {
            
        }

        public DbSet<EmployeeStructure> Employees { get; set; }
    }
}
