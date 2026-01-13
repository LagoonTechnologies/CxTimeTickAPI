using Microsoft.EntityFrameworkCore;
using TimeTickSync.API.Models;

namespace TimeTickSync.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Company> Companies { get; set; }
        //public DbSet<SyncRecord> SyncRecords { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Company configuration
            modelBuilder.Entity<Company>(entity =>
            {
                entity.ToTable("tbl_Company_Mst");
                entity.HasKey(e => e.CompanyId);

                entity.HasIndex(e => e.CompanyKey)
                    .IsUnique()
                    .HasDatabaseName("IX_Company_CompanyKey");

                entity.Property(e => e.AreaAlias).IsRequired();
            });
        }
    }
}
