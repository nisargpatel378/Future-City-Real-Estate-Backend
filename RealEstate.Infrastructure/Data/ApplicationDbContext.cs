using Microsoft.EntityFrameworkCore;
using RealEstate.Core.Entities;
using RealEstate.Core.Enums;

namespace RealEstate.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Property> Properties => Set<Property>();
    public DbSet<PropertyImage> PropertyImages => Set<PropertyImage>();
    public DbSet<Amenity> Amenities => Set<Amenity>();
    public DbSet<PropertyAmenity> PropertyAmenities => Set<PropertyAmenity>();
    public DbSet<Favorite> Favorites => Set<Favorite>();
    public DbSet<Inquiry> Inquiries => Set<Inquiry>();
    public DbSet<InquiryMessage> InquiryMessages => Set<InquiryMessage>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<ContactMessage> ContactMessages => Set<ContactMessage>();
    public DbSet<PropertyView> PropertyViews => Set<PropertyView>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User
        modelBuilder.Entity<User>(e =>
        {
            e.HasKey(u => u.Id);
            e.Property(u => u.Email).IsRequired().HasMaxLength(200);
            e.HasIndex(u => u.Email).IsUnique();
            e.Property(u => u.Name).IsRequired().HasMaxLength(100);
            e.Property(u => u.Role).HasConversion<string>();
        });

        // Property
        modelBuilder.Entity<Property>(e =>
        {
            e.HasKey(p => p.Id);
            e.Property(p => p.Title).IsRequired().HasMaxLength(300);
            e.Property(p => p.Slug).IsRequired().HasMaxLength(350);
            e.HasIndex(p => p.Slug).IsUnique();
            e.Property(p => p.Price).HasColumnType("decimal(18,2)");
            e.Property(p => p.PropertyType).HasConversion<string>();
            e.Property(p => p.Purpose).HasConversion<string>();
        });

        // PropertyImage
        modelBuilder.Entity<PropertyImage>(e =>
        {
            e.HasKey(pi => pi.Id);
            e.HasOne(pi => pi.Property)
             .WithMany(p => p.Images)
             .HasForeignKey(pi => pi.PropertyId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        // Amenity + PropertyAmenity (many-to-many)
        modelBuilder.Entity<PropertyAmenity>(e =>
        {
            e.HasKey(pa => new { pa.PropertyId, pa.AmenityId });
            e.HasOne(pa => pa.Property)
             .WithMany(p => p.PropertyAmenities)
             .HasForeignKey(pa => pa.PropertyId)
             .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(pa => pa.Amenity)
             .WithMany(a => a.PropertyAmenities)
             .HasForeignKey(pa => pa.AmenityId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        // Favorite
        modelBuilder.Entity<Favorite>(e =>
        {
            e.HasKey(f => f.Id);
            e.HasIndex(f => new { f.UserId, f.PropertyId }).IsUnique();
            e.HasOne(f => f.User)
             .WithMany(u => u.Favorites)
             .HasForeignKey(f => f.UserId)
             .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(f => f.Property)
             .WithMany(p => p.Favorites)
             .HasForeignKey(f => f.PropertyId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        // Inquiry
        modelBuilder.Entity<Inquiry>(e =>
        {
            e.HasKey(i => i.Id);
            e.Property(i => i.Status).HasConversion<string>();
            e.HasOne(i => i.User)
             .WithMany(u => u.Inquiries)
             .HasForeignKey(i => i.UserId)
             .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(i => i.Property)
             .WithMany(p => p.Inquiries)
             .HasForeignKey(i => i.PropertyId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        // InquiryMessage
        modelBuilder.Entity<InquiryMessage>(e =>
        {
            e.HasKey(m => m.Id);
            e.Property(m => m.SenderType).HasConversion<string>();
            e.HasOne(m => m.Inquiry)
             .WithMany(i => i.Messages)
             .HasForeignKey(m => m.InquiryId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        // Notification
        modelBuilder.Entity<Notification>(e =>
        {
            e.HasKey(n => n.Id);
            e.HasOne(n => n.User)
             .WithMany(u => u.Notifications)
             .HasForeignKey(n => n.UserId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        // PropertyView
        modelBuilder.Entity<PropertyView>(e =>
        {
            e.HasKey(pv => pv.Id);
            e.HasOne(pv => pv.Property)
             .WithMany(p => p.Views)
             .HasForeignKey(pv => pv.PropertyId)
             .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
