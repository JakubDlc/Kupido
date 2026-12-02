using Kupido.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace Kupido.Api.Data;

public sealed class KupidoDbContext(DbContextOptions<KupidoDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Listing> Listings => Set<Listing>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(user => user.Id);
            entity.Property(user => user.Email).HasMaxLength(320).IsRequired();
            entity.Property(user => user.NormalizedEmail).HasMaxLength(320).IsRequired();
            entity.Property(user => user.PasswordHash).HasMaxLength(100).IsRequired();
            entity.HasIndex(user => user.NormalizedEmail).IsUnique();
        });
        var listing = modelBuilder.Entity<Listing>();

        listing.ToTable("Listings");
        listing.HasKey(entity => entity.Id);
        listing.Property(entity => entity.Title).IsRequired().HasMaxLength(100);
        listing.Property(entity => entity.Description).IsRequired().HasMaxLength(4000);
        listing.Property(entity => entity.Price).HasPrecision(10, 2);
        listing.Property(entity => entity.Category).IsRequired().HasMaxLength(50);
        listing.Property(entity => entity.Location).IsRequired().HasMaxLength(100);
        listing.Property(entity => entity.Condition).IsRequired().HasMaxLength(50);
        listing.Property(entity => entity.ImageUrls).HasColumnType("jsonb");
        listing.Property(entity => entity.CreatedAt).IsRequired();
    }
}
