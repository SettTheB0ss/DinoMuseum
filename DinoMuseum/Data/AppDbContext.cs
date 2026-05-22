using Microsoft.EntityFrameworkCore;
using DinoMuseum.Models;

namespace DinoMuseum.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Exhibit> Exhibits { get; set; }
        public DbSet<Tour> Tours { get; set; }
        public DbSet<Staff> Staffs { get; set; }
        public DbSet<Route> Routes { get; set; }
        public DbSet<Attendance> Attendances { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlite("Data Source=dinomuseum.db");
        }
    }
}