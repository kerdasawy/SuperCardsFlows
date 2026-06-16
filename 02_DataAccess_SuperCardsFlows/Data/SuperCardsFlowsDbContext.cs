using _01_Core_SuperCardsFlows.Entities;
using Microsoft.EntityFrameworkCore;

namespace _02_DataAccess_SuperCardsFlows.Data
{
    /// <summary>
    /// EF Core database context for the SuperCardsFlows SQLite database.
    /// </summary>
    public class SuperCardsFlowsDbContext : DbContext
    {
        public SuperCardsFlowsDbContext(DbContextOptions<SuperCardsFlowsDbContext> options)
            : base(options)
        {
        }

        public DbSet<Category> Categories => Set<Category>();
        public DbSet<CardCollection> CardCollections => Set<CardCollection>();
        public DbSet<Cards> Cards => Set<Cards>();
        public DbSet<Question> Questions => Set<Question>();
        public DbSet<Answer> Answers => Set<Answer>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Category>(entity =>
            {
                entity.Property(x => x.Name).HasMaxLength(150).IsRequired();
                entity.Property(x => x.Icon).HasMaxLength(100);
                entity.Property(x => x.Description).HasMaxLength(500);
            });

            modelBuilder.Entity<CardCollection>(entity =>
            {
                entity.Property(x => x.Name).HasMaxLength(150).IsRequired();
                entity.Property(x => x.CoverPic).HasMaxLength(500);
                entity.Property(x => x.Icon).HasMaxLength(100);
                entity.Property(x => x.Description).HasMaxLength(500);

                entity.HasOne(x => x.Category)
                    .WithMany()
                    .HasForeignKey(x => x.CategoryId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(x => x.Parent)
                    .WithMany(x => x.Collections)
                    .HasForeignKey(x => x.ParentCollectionId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Cards>(entity =>
            {
                entity.Property(x => x.Name).HasMaxLength(150).IsRequired();
                entity.Property(x => x.CoverPic).HasMaxLength(500);
                entity.Property(x => x.Description).HasMaxLength(500);

                entity.HasOne(x => x.CardCollection)
                    .WithMany(x => x.Cards)
                    .HasForeignKey(x => x.CardCollectionId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Question>(entity =>
            {
                entity.Property(x => x.Name).HasMaxLength(150).IsRequired();
                entity.Property(x => x.Text).HasMaxLength(1000).IsRequired();
                entity.Property(x => x.Explanation).HasMaxLength(1000);
                entity.Property(x => x.Description).HasMaxLength(500);

                entity.HasOne(x => x.Card)
                    .WithMany(x => x.Questions)
                    .HasForeignKey(x => x.CardId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Answer>(entity =>
            {
                entity.Property(x => x.Name).HasMaxLength(150).IsRequired();
                entity.Property(x => x.Text).HasMaxLength(1000).IsRequired();
                entity.Property(x => x.Description).HasMaxLength(500);

                entity.HasOne(x => x.Question)
                    .WithMany(x => x.Answers)
                    .HasForeignKey(x => x.QuestionId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
