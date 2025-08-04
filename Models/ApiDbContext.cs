using Microsoft.EntityFrameworkCore;

namespace TASK_UPSK.Models
{
    public class ApiDbContext:DbContext
    {
        public ApiDbContext(DbContextOptions options) : base(options) { }
        

        
        public DbSet<Order> Orders { get; set; }

        public DbSet<Product> Products { get; set; }
    }
}
