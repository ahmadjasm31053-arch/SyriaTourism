using Microsoft.EntityFrameworkCore;
using SyriaTourism.API.Models;

namespace SyriaTourism.API.Data;

public class SyriaTourismDbContext : DbContext
{
    public SyriaTourismDbContext(DbContextOptions<SyriaTourismDbContext> options) : base(options) { }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Destination> Destinations => Set<Destination>();
    public DbSet<Tour> Tours => Set<Tour>();
    public DbSet<TourDestination> TourDestinations => Set<TourDestination>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<ContactMessage> ContactMessages => Set<ContactMessage>();
    public DbSet<NewsletterSubscriber> NewsletterSubscribers => Set<NewsletterSubscriber>();

    public DbSet<AppUser> Users => Set<AppUser>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<TourDestination>()
            .HasKey(td => new { td.TourId, td.DestinationId });

        modelBuilder.Entity<TourDestination>()
            .HasOne(td => td.Tour)
            .WithMany(t => t.TourDestinations)
            .HasForeignKey(td => td.TourId);

        modelBuilder.Entity<TourDestination>()
            .HasOne(td => td.Destination)
            .WithMany(d => d.TourDestinations)
            .HasForeignKey(td => td.DestinationId);

        modelBuilder.Entity<Destination>()
            .Property(d => d.Rating)
            .HasColumnType("decimal(3,2)");

        modelBuilder.Entity<Tour>()
            .Property(t => t.Price)
            .HasColumnType("decimal(10,2)");

        modelBuilder.Entity<Destination>()
            .Property(d => d.Latitude)
            .HasColumnType("decimal(10,7)");

        modelBuilder.Entity<Destination>()
            .Property(d => d.Longitude)
            .HasColumnType("decimal(10,7)");

        modelBuilder.Entity<NewsletterSubscriber>()
            .HasIndex(n => n.Email)
            .IsUnique();

        modelBuilder.Entity<AppUser>()
            .HasIndex(u => u.Email)
            .IsUnique();

        modelBuilder.Entity<AppUser>()
            .HasIndex(u => u.Username)
            .IsUnique();
    }
}
