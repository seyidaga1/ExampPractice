using ExampPractice.Models;
using Microsoft.EntityFrameworkCore;

namespace ExampPractice.Data
{
    public class AppDbContext : DbContext
    {

        public DbSet<Profession> Professions { get; set; }
        public DbSet<Member> Members { get; set; }
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }
    }
}
