using Microsoft.EntityFrameworkCore;
using System;

namespace Tanulo2.Dal.Model
{
    public class TanuloDBContext : DbContext
    {
        public TanuloDBContext(DbContextOptions<TanuloDBContext> options)
            : base(options)
        {
        }

        public DbSet<Student> Students { get; set; } = null!;
        public DbSet<Relative> Relatives { get; set; } = null!;
        public DbSet<Group> Groups { get; set; } = null!;
        public DbSet<Lesson> Lessons { get; set; } = null!;
        public DbSet<Attendance> Attendances { get; set; } = null!;
        public DbSet<BillingAccount> BillingAccounts { get; set; } = null!;
        public DbSet<Payment> Payments { get; set; } = null!;
        public DbSet<LessonSeries> LessonSeries { get; set; } = null!;
        public DbSet<SystemSettings> SystemSettings { get; set; } = null!;
        public DbSet<CalendarLink> CalendarLinks { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            // 1. Student konfigurációja
            modelBuilder.Entity<Student>(entity =>
            {
                // Teljesen különálló OwnsOne hívások, nincsenek egymásba ágyazva!
                entity.OwnsOne(s => s.PersonInfo);
                entity.OwnsOne(s => s.LessonInfo);
            });

            // 2. Relative konfigurációja
            modelBuilder.Entity<Relative>(entity =>
            {
                entity.OwnsOne(r => r.PersonInfo);
            });

            modelBuilder.Entity<BillingAccount>(entity =>
            {
                entity.OwnsOne(b => b.Address); // A számlázási fiók birtokolja az értékobjektumot
            });

            modelBuilder.Entity<Lesson>(entity =>
            {
                entity.OwnsOne(l => l.LessonInfo);
            });

            modelBuilder.Entity<Group>(entity =>
            {
                entity.OwnsOne(g => g.LessonInfo);
            });


            // Student - Relative: Opcionális kapcsolat. Ha a hozzátartozót töröljük, 
            // a diák maradjon meg, csak a RelativeId-ja legyen NULL.
            modelBuilder.Entity<Student>()
                .HasOne(s => s.Relative)
                .WithMany(r => r.Students)
                .HasForeignKey(s => s.RelativeId)
                .OnDelete(DeleteBehavior.SetNull);

            // Student - BillingAccount: Egy fióknak több "gazdája" is lehet.
            // Ne engedjük a fiók véletlen törlését a diákon keresztül.
            modelBuilder.Entity<Student>()
                .HasOne(s => s.BillingAccount)
                .WithMany() // A BillingAccount nem tárol listát a diákokról közvetlenül
                .HasForeignKey(s => s.BillingAccountId)
                .OnDelete(DeleteBehavior.Restrict);

            // Relative - BillingAccount: Ugyanaz a szabály, mint a diáknál.
            modelBuilder.Entity<Relative>()
                .HasOne(r => r.BillingAccount)
                .WithMany()
                .HasForeignKey(r => r.BillingAccountId)
                .OnDelete(DeleteBehavior.Restrict);

            // Attendance (Jelenlét) - Lesson: Ha egy naptári eseményt (Lesson) törlünk,
            // az ahhoz tartozó jelenléti ívek (Attendances) is törlődjenek nyugodtan.
            modelBuilder.Entity<Attendance>()
                .HasOne(a => a.Lesson)
                .WithMany(l => l.Attendances)
                .HasForeignKey(a => a.LessonId)
                .OnDelete(DeleteBehavior.Cascade);

            // Attendance - Student: Ha egy diákot törlünk, az archív (múltbéli) 
            // órák adatbázis-integritása ne omoljon össze.
            modelBuilder.Entity<Attendance>()
                .HasOne(a => a.Student)
                .WithMany(s => s.Attendances)
                .HasForeignKey(a => a.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            // Group - Student Many-to-Many (Több-a-többhöz kapcsolat)
            // Az EF Core 5.0+ automatikusan létrehoz egy háttér-kapcsolótáblát (pl. GroupStudent).
            modelBuilder.Entity<Group>()
                .HasMany(g => g.Students)
                .WithMany();

            modelBuilder.Entity<LessonSeries>(entity =>
            {
                entity.HasMany(ls => ls.Lessons)
                      .WithOne(l => l.LessonSeries)
                      .HasForeignKey(l => l.LessonSeriesId)
                      .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<SystemSettings>(entity =>
            {
                entity.HasMany(s => s.CalendarLinks)
                      .WithOne()
                      .HasForeignKey(c => c.SystemSettingsId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Az archivált rekordok alapértelmezésben nem látszanak lekérdezésekben.
            // IgnoreQueryFilters() hívással felülbírálható, ha mégis kell az archivált adat.
            modelBuilder.Entity<Student>().HasQueryFilter(e => !e.IsArchived);
            modelBuilder.Entity<Relative>().HasQueryFilter(e => !e.IsArchived);
            modelBuilder.Entity<Group>().HasQueryFilter(e => !e.IsArchived);
            modelBuilder.Entity<Lesson>().HasQueryFilter(e => !e.IsArchived);
        }
    }
}