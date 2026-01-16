using Healthcare.Claims.Processor.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Healthcare.Claims.Processor.Data.Context
{
    /// <summary>
    /// EF Core DbContext using the in-memory provider.
    /// This simulates a persistence layer without any external infrastructure.
    /// </summary>
    public sealed class ClaimsDbContext : DbContext
    {
        public ClaimsDbContext(DbContextOptions<ClaimsDbContext> options) : base(options)
        {
        }

        public DbSet<ClaimEntity> Claims => Set<ClaimEntity>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ClaimEntity>(entity =>
            {
                entity.HasKey(x => x.Id);
                entity.Property(x => x.Provider).IsRequired();
                entity.Property(x => x.DiagnosisCode).IsRequired();
                entity.Property(x => x.Status).IsRequired();
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}
