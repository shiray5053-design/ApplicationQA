using Microsoft.EntityFrameworkCore;
using DAL.Models;

namespace DAL.Data
{
    public class Context : DbContext
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // שינוי 3 (Fluent API): הגדרת Status כשדה חובה ב-TestRun
            modelBuilder.Entity<TestRun>()
                .Property(tr => tr.Status)
                .IsRequired();
            modelBuilder.Entity<TestRun>()
        .HasOne(tr => tr.TestSuite)
        .WithMany()
        .HasForeignKey(tr => tr.TestSuiteId)
        .OnDelete(DeleteBehavior.Restrict);
            // Seed Data מובנה שנכנס אוטומטית בהרצת המיגרציה
            modelBuilder.Entity<Users>().HasData(
                new Users { Id = 10, UserName = "Admin QA", Email = "admin@qa.com", Role = "admin" },
                new Users { Id = 11, UserName = "Tester Lead", Email = "lead@qa.com", Role = "qa lead" }
            );
        }
        public DbSet<Users> Users { get; set; }
        public DbSet<Projects> Projects { get; set; }
        public DbSet<TestSuites> TestSuites { get; set; }
        public DbSet<TestCases> TestCases { get; set; }
        public DbSet<TestRun> TestRuns { get; set; }
        public DbSet<TestCaseResults> TestCaseResults { get; set; }
        public DbSet<Bugs> Bugs { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=TestFlowDb;Trusted_Connection=True;");
        }
    }
}