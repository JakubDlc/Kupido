using Kupido.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace Kupido.Api.Data;

public sealed class KupidoDbContext(DbContextOptions<KupidoDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Listing> Listings => Set<Listing>();
    public DbSet<Favorite> Favorites => Set<Favorite>();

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
        // Verkauft-Markierung (REQ-INS-03); neue Inserate sind nicht verkauft.
        listing.Property(entity => entity.IsSold).IsRequired().HasDefaultValue(false);
        // Verkäufer ist Pflicht (REQ-INS-01); Restrict, damit Inserate nicht still mit dem Konto verschwinden.
        listing.HasOne(entity => entity.Seller)
            .WithMany()
            .HasForeignKey(entity => entity.SellerId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Favorite>(favorite =>
        {
            favorite.ToTable("Favorites");
            // Ein Favorit pro Benutzer und Inserat (REQ-FAV-01).
            favorite.HasKey(entity => new { entity.UserId, entity.ListingId });
            favorite.Property(entity => entity.CreatedAt).IsRequired();
            favorite.HasOne(entity => entity.User)
                .WithMany()
                .HasForeignKey(entity => entity.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            favorite.HasOne(entity => entity.Listing)
                .WithMany()
                .HasForeignKey(entity => entity.ListingId)
                .OnDelete(DeleteBehavior.Cascade);
            favorite.HasIndex(entity => new { entity.UserId, entity.CreatedAt });
        });
    }
}
