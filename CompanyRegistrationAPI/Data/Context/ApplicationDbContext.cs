using Microsoft.EntityFrameworkCore;
using CompanyRegistrationAPI.Data.Entities;

namespace CompanyRegistrationAPI.Data.Context
{

    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // DbSets
        public DbSet<Company> Companies { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<OTP> OTPs { get; set; }
        public DbSet<CompanyLogo> CompanyLogos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Company Configuration
            modelBuilder.Entity<Company>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(255);
                entity.HasIndex(e => e.Email).IsUnique();
                entity.Property(e => e.ArabicName).IsRequired().HasMaxLength(200);
                entity.Property(e => e.EnglishName).IsRequired().HasMaxLength(200);
                entity.Property(e => e.PhoneNumber).HasMaxLength(20);
                entity.Property(e => e.WebsiteUrl).HasMaxLength(500);
                entity.Property(e => e.LogoPath).HasMaxLength(500);
                entity.Property(e => e.IsEmailVerified).IsRequired().HasDefaultValue(false);
                entity.Property(e => e.CreatedAt).IsRequired().HasDefaultValueSql("CURRENT_TIMESTAMP");
            });

            // User Configuration
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(255);
                entity.HasIndex(e => e.Email).IsUnique();
                entity.Property(e => e.PasswordHash).IsRequired().HasMaxLength(255);
                entity.Property(e => e.IsActive).IsRequired().HasDefaultValue(true);
                entity.Property(e => e.CreatedAt).IsRequired().HasDefaultValueSql("CURRENT_TIMESTAMP");
                
                // Relationship with Company
                entity.HasOne(e => e.Company)
                      .WithOne(e => e.User)
                      .HasForeignKey<User>(e => e.CompanyId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // OTP Configuration
            modelBuilder.Entity<OTP>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(255);
                entity.Property(e => e.OTPCode).IsRequired().HasMaxLength(10);
                entity.Property(e => e.IsUsed).IsRequired().HasDefaultValue(false);
                entity.Property(e => e.ExpiresAt).IsRequired();
                entity.Property(e => e.CreatedAt).IsRequired().HasDefaultValueSql("CURRENT_TIMESTAMP");
                
                // Relationship with Company
                entity.HasOne(e => e.Company)
                      .WithMany(e => e.OTPs)
                      .HasForeignKey(e => e.CompanyId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // CompanyLogo Configuration
            modelBuilder.Entity<CompanyLogo>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.FileName).IsRequired().HasMaxLength(255);
                entity.Property(e => e.FilePath).IsRequired().HasMaxLength(500);
                entity.Property(e => e.FileSize).IsRequired();
                entity.Property(e => e.ContentType).IsRequired().HasMaxLength(100);
                entity.Property(e => e.UploadedAt).IsRequired().HasDefaultValueSql("CURRENT_TIMESTAMP");
                
                // Relationship with Company
                entity.HasOne(e => e.Company)
                      .WithOne(e => e.CompanyLogo)
                      .HasForeignKey<CompanyLogo>(e => e.CompanyId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
} 