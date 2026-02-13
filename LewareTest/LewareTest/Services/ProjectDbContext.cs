namespace LewareTest.Services;

using Components.Data;
using Data;
using Microsoft.EntityFrameworkCore;

public class ProjectDbContext(DbContextOptions<ProjectDbContext> options) : DbContext(options)
{
    public DbSet<Message> Messages { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<CriticReview> CriticReviews { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Message>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Text)
                .IsRequired();

            entity.Property(e => e.CreatedAt)
                .IsRequired();

            entity.HasOne(m => m.CriticReview)
                .WithOne(cr => cr.Message)
                .HasForeignKey<CriticReview>(cr => cr.MessageId);
        });

        modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired();
                entity.Property(e => e.Price).IsRequired();
                entity.Property(e => e.Description).IsRequired();
            }
        );

        modelBuilder.Entity<CriticReview>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Iteration).IsRequired();
        });
    }
}