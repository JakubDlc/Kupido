using Kupido.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace Kupido.Api.Data;

public sealed class KupidoDbContext(DbContextOptions<KupidoDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Listing> Listings => Set<Listing>();
    public DbSet<Favorite> Favorites => Set<Favorite>();
    public DbSet<Conversation> Conversations => Set<Conversation>();
    public DbSet<Message> Messages => Set<Message>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(user => user.Id);
            entity.Property(user => user.Email).HasMaxLength(320).IsRequired();
            entity.Property(user => user.NormalizedEmail).HasMaxLength(320).IsRequired();
            entity.Property(user => user.PasswordHash).HasMaxLength(100).IsRequired();
            entity.Property(user => user.Name).HasMaxLength(100).IsRequired();
            entity.Property(user => user.Location).HasMaxLength(100);
            entity.Property(user => user.Phone).HasMaxLength(30);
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

        // Nachrichten (REQ-MSG-01). Restrict: Konversationen bleiben erhalten, bis Löschregeln
        // für Inserate (REQ-INS-03) und Konten festgelegt sind.
        modelBuilder.Entity<Conversation>(conversation =>
        {
            conversation.ToTable("Conversations");
            conversation.HasKey(entity => entity.Id);
            conversation.Property(entity => entity.CreatedAt).IsRequired();
            conversation.HasIndex(entity => new { entity.ListingId, entity.BuyerId }).IsUnique();
            conversation.HasIndex(entity => entity.SellerId);
            conversation.HasOne(entity => entity.Listing)
                .WithMany()
                .HasForeignKey(entity => entity.ListingId)
                .OnDelete(DeleteBehavior.Restrict);
            conversation.HasOne(entity => entity.Buyer)
                .WithMany()
                .HasForeignKey(entity => entity.BuyerId)
                .OnDelete(DeleteBehavior.Restrict);
            conversation.HasOne(entity => entity.Seller)
                .WithMany()
                .HasForeignKey(entity => entity.SellerId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Message>(message =>
        {
            message.ToTable("Messages");
            message.HasKey(entity => entity.Id);
            message.Property(entity => entity.Content).IsRequired().HasMaxLength(Message.MaxContentLength);
            message.Property(entity => entity.SentAt).IsRequired();
            message.HasIndex(entity => new { entity.ConversationId, entity.SentAt });
            // Ungelesene Nachrichten des Gegenübers finden (REQ-MSG-02).
            message.HasIndex(entity => new { entity.ConversationId, entity.SenderId, entity.ReadAt });
            message.HasOne(entity => entity.Conversation)
                .WithMany(conversation => conversation.Messages)
                .HasForeignKey(entity => entity.ConversationId)
                .OnDelete(DeleteBehavior.Cascade);
            message.HasOne(entity => entity.Sender)
                .WithMany()
                .HasForeignKey(entity => entity.SenderId)
                .OnDelete(DeleteBehavior.Restrict);
        });
}
}
