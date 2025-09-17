using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TestTask2.Models;


namespace TestTask2.Controllers
{
    public class ApplicationDbContext : DbContext
    {

        // Объекты соответствующие таблица в бд
        public DbSet<Account> Account { get; set; }
        public DbSet<OpeningBalance> OpeningBalance { get; set; }
        public DbSet<TurnOver> TurnOver { get; set; }
        public DbSet<ClosingBalance> ClosingBalance { get; set; }
        public DbSet<Classes> Classes { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // Cтрокf подключения для SQL Server
                optionsBuilder.UseSqlServer("Server=localhost;Database=TestTaskDb;Trusted_Connection=True;TrustServerCertificate=True");
            }
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Account
            modelBuilder.Entity<Account>(entity =>
            {
                entity.HasKey(e => e.NumAccount);
                entity.Property(e => e.NameClass).HasMaxLength(150);
                entity.HasOne(e => e.Classes)
                      .WithMany(e => e.Accounts)
                      .HasForeignKey(e => e.NameClass);
            });

            // OpeningBalance
            modelBuilder.Entity<OpeningBalance>(entity =>
            {
                entity.HasKey(e => e.NumAccount);
                entity.Property(e => e.NumAccount).ValueGeneratedNever();
                entity.Property(e => e.Active).HasColumnType("float");
                entity.Property(e => e.Passive).HasColumnType("float");

                entity.HasOne(d => d.Account)
                    .WithMany()
                    .HasForeignKey(d => d.NumAccount)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // TurnOver
            modelBuilder.Entity<TurnOver>(entity =>
            {
                entity.HasKey(e => e.NumAccount);
                entity.Property(e => e.NumAccount).ValueGeneratedNever();
                entity.Property(e => e.Debit).HasColumnType("float");
                entity.Property(e => e.Credit).HasColumnType("float");

                entity.HasOne(d => d.Account)
                    .WithMany()
                    .HasForeignKey(d => d.NumAccount)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // ClosingBalance
            modelBuilder.Entity<ClosingBalance>(entity =>
            {
                entity.HasKey(e => e.NumAccount);
                entity.Property(e => e.NumAccount).ValueGeneratedNever();
                entity.Property(e => e.Active).HasColumnType("float");
                entity.Property(e => e.Passive).HasColumnType("float");

                entity.HasOne(d => d.Account)
                    .WithMany()
                    .HasForeignKey(d => d.NumAccount)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Classes
            modelBuilder.Entity<Classes>(entity =>
            {
                entity.HasKey(e => e.NameClass);
                entity.Property(e => e.NameClass).HasMaxLength(150);
            });
        }
    }
}
