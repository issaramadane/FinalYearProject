using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using FinalYearProject.Models;

namespace FinalYearProject.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<CreatorProfile> CreatorProfiles { get; set; }
        public DbSet<Exhibition> Exhibitions { get; set; }
        public DbSet<ExhibitionFloor> ExhibitionFloors { get; set; }
        public DbSet<ExhibitionBooth> ExhibitionBooths { get; set; }
        public DbSet<ExhibitionLike> ExhibitionLikes { get; set; }
        public DbSet<ExhibitionComment> ExhibitionComments { get; set; }
        public DbSet<ExhibitionBoothBooking> ExhibitionBoothBookings { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // FIX: Prevent "multiple cascade paths" error for Booking table
            // Booking -> Booth (Cascade) + Booking -> Exhibition (Restrict)
            builder.Entity<ExhibitionBoothBooking>()
                .HasOne(b => b.Exhibition)
                .WithMany()
                .HasForeignKey(b => b.ExhibitionId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<ExhibitionBoothBooking>()
                .HasOne(b => b.Booth)
                .WithMany()
                .HasForeignKey(b => b.ExhibitionBoothId)
                .OnDelete(DeleteBehavior.Cascade);

            // FIX: Silence decimal warnings - use decimal(18,2)
            builder.Entity<ExhibitionBooth>()
                .Property(b => b.Width).HasColumnType("decimal(18,2)");
            builder.Entity<ExhibitionBooth>()
                .Property(b => b.Height).HasColumnType("decimal(18,2)");
            builder.Entity<ExhibitionBooth>()
                .Property(b => b.PositionX).HasColumnType("decimal(18,2)");
            builder.Entity<ExhibitionBooth>()
                .Property(b => b.PositionY).HasColumnType("decimal(18,2)");
            builder.Entity<ExhibitionBooth>()
                .Property(b => b.Price).HasColumnType("decimal(18,2)");

            builder.Entity<ExhibitionFloor>()
                .Property(f => f.Width).HasColumnType("decimal(18,2)");
            builder.Entity<ExhibitionFloor>()
                .Property(f => f.Length).HasColumnType("decimal(18,2)");
        }
    }
}