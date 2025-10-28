using Microsoft.EntityFrameworkCore;

namespace Coding_Chalange__1.Repository
{
    public class AppDbContext : DbContext
    {
        public AppDbContext()
        {
            this.Database.EnsureCreated();
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite(@"Data Source=C:\Users\AMC Dev\OneDrive\Desktop\Tanvir\Personal\Demo\Database\Sqlite.db");
        }
        public DbSet<User> Users { get; set; }
    }
}
