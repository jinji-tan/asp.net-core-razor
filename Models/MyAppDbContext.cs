using Microsoft.EntityFrameworkCore;

namespace MyCrud.Models
{
    public class MyAppDbContext : DbContext
    {
        public MyAppDbContext(DbContextOptions options) : base(options)
        {
        }

        protected MyAppDbContext()
        {
        }

        public DbSet<Books> Books { get; set; }
    }
}
