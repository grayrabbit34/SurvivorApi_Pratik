using System;
using Microsoft.EntityFrameworkCore;
using SurvivorApi.Entities;

namespace SurvivorApi.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<CategoryEntity> Categories { get; set; }
        public DbSet<CompetitorEntity> Competitors { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<CategoryEntity>()
                .HasMany(c => c.Competitors)
                .WithOne(cmp => cmp.Category)
                .HasForeignKey(cmp => cmp.CategoryId);

            base.OnModelCreating(modelBuilder);
        }
    }
}
