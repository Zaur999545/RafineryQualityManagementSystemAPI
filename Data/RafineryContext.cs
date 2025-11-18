using Microsoft.EntityFrameworkCore;
using RafineryQualityManamentSystemAPI.Models;

namespace RafineryQualityManamentSystemAPI.Data
{
    public class RafineryContext : DbContext
    {
        public RafineryContext(DbContextOptions<RafineryContext> options) : base(options) { }

        //  Cədvəllər
        public DbSet<Area> Areas { get; set; }
        public DbSet<Equipment> Equipments { get; set; }
        public DbSet<QualityReport> QualityReports { get; set; }
        public DbSet<ControlForm> ControlForms { get; set; }
        public DbSet<Question> Questions { get; set; }
        public DbSet<Answer> Answers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // --- Area ilə Equipment (1-to-many) ---
            modelBuilder.Entity<Equipment>()
                .HasOne(e => e.Area)
                .WithMany(a => a.Equipments)
                .HasForeignKey(e => e.AreaId)
                .OnDelete(DeleteBehavior.Cascade);

            // --- Area ilə QualityReport (1-to-many) ---
            modelBuilder.Entity<QualityReport>()
                .HasOne(q => q.Area)
                .WithMany(a => a.QualityReports)
                .HasForeignKey(q => q.AreaId)
                .OnDelete(DeleteBehavior.Restrict);

            // --- Equipment ilə QualityReport (1-to-many) ---
            modelBuilder.Entity<QualityReport>()
                .HasOne(q => q.Equipment)
                .WithMany(e => e.QualityReports)
                .HasForeignKey(q => q.EquipmentId)
                .OnDelete(DeleteBehavior.Restrict);

            // --- ControlForm ilə Question (1-to-many) ---
            modelBuilder.Entity<Question>()
                .HasOne(q => q.ControlForm)
                .WithMany(cf => cf.Questions)
                .HasForeignKey(q => q.ControlFormId)
                .OnDelete(DeleteBehavior.Cascade);

            // --- Equipment ilə EquipmentDetail (1-to-1) ---
            modelBuilder.Entity<Equipment>()
                .HasOne(e => e.EquipmentDetail)
                .WithOne(d => d.Equipment)
                .HasForeignKey<EquipmentDetail>(d => d.EquipmentId)
                .OnDelete(DeleteBehavior.Cascade);

            // --- Equipment ilə ControlForm (many-to-many) ---
            modelBuilder.Entity<Equipment>()
                .HasMany(e => e.ControlForms)
                .WithMany(c => c.Equipments)
                .UsingEntity(j => j.ToTable("EquipmentControlForms"));

            //  Əsas baza çağırışı
            base.OnModelCreating(modelBuilder);
        }
    }
}
