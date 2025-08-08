using Microsoft.EntityFrameworkCore;
using WebAssignmengt2.Models;

namespace WebAssignment2.Data
{
    public class AssignmentDbContext : DbContext
    {

        public AssignmentDbContext(DbContextOptions<AssignmentDbContext> options) : base(options)
        {
        }


        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

    }
}



