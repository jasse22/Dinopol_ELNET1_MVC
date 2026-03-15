using Microsoft.EntityFrameworkCore;
using Dinopol_ELNET1_MVC.Models;

namespace Dinopol_ELNET1_MVC.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }
    }
}