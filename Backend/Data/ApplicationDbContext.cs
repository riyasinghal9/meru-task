using Microsoft.EntityFrameworkCore;
using FileIngestionSystem.API.Models;

namespace FileIngestionSystem.API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Schema> Schemas { get; set; }
        public DbSet<SchemaField> SchemaFields { get; set; }
        public DbSet<FileMetadata> FileMetadata { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Schema entity
            modelBuilder.Entity<Schema>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Description).HasMaxLength(500);
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.UpdatedAt).HasDefaultValueSql("GETUTCDATE()");
                
                entity.HasIndex(e => e.Name).IsUnique();
            });

            // Configure SchemaField entity
            modelBuilder.Entity<SchemaField>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Description).HasMaxLength(500);
                entity.Property(e => e.Type).HasConversion<string>();
                
                entity.HasOne(e => e.Schema)
                    .WithMany(s => s.Fields)
                    .HasForeignKey(e => e.SchemaId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Configure FileMetadata entity
            modelBuilder.Entity<FileMetadata>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.OriginalFileName).IsRequired().HasMaxLength(255);
                entity.Property(e => e.StoredFileName).IsRequired().HasMaxLength(500);
                entity.Property(e => e.ContentType).IsRequired().HasMaxLength(50);
                entity.Property(e => e.ErrorMessage).HasMaxLength(1000);
                entity.Property(e => e.FieldMappings).HasMaxLength(2000);
                entity.Property(e => e.Status).HasConversion<string>();
                entity.Property(e => e.UploadedAt).HasDefaultValueSql("GETUTCDATE()");
                
                entity.HasOne(e => e.Schema)
                    .WithMany(s => s.Files)
                    .HasForeignKey(e => e.SchemaId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
