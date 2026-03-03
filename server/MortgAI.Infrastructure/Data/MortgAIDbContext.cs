using Microsoft.EntityFrameworkCore;
using MortgAI.Core.Entities;

namespace MortgAI.Infrastructure.Data
{
    public class MortgAIDbContext : DbContext
    {
        public MortgAIDbContext(DbContextOptions<MortgAIDbContext> options) : base(options)
        {
        }

        public DbSet<Document> Documents { get; set; } = null!;
        public DbSet<ExtractedField> ExtractedFields { get; set; } = null!;
        public DbSet<RuleResult> RuleResults { get; set; } = null!;
        public DbSet<ProcessingLog> ProcessingLogs { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Document>()
                .HasMany(d => d.Fields)
                .WithOne(f => f.Document)
                .HasForeignKey(f => f.DocumentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Document>()
                .HasMany(d => d.RuleResults)
                .WithOne(r => r.Document)
                .HasForeignKey(r => r.DocumentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Document>()
                .HasMany(d => d.Logs)
                .WithOne(l => l.Document)
                .HasForeignKey(l => l.DocumentId)
                .OnDelete(DeleteBehavior.Cascade);

            base.OnModelCreating(modelBuilder);
        }
    }
}
