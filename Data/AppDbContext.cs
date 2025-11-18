using Microsoft.EntityFrameworkCore;
using RafineryQualityManamentSystemAPI.Models;

namespace RafineryQualityManamentSystemAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Area> Areas { get; set; }
        public DbSet<Equipment> Equipments { get; set; }
        public DbSet<QualityReport> QualityReports { get; set; }
    }
}
