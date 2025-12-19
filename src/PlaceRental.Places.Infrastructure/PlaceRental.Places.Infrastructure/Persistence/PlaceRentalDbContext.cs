using Microsoft.EntityFrameworkCore;
using PlaceRental.Places.Core.Entities;

namespace PlaceRental.Places.Infrastructure.Persistence
{
    public class PlaceRentalDbContext : DbContext
    {
        public PlaceRentalDbContext(
            DbContextOptions<PlaceRentalDbContext> options)
            : base(options)
        {

        }

        public DbSet<Place> Places { get; set; }
        public DbSet<PlaceAmenity> PlaceAmenities { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.Entity<Place>(e =>
            {
                e.HasKey(p => p.Id);

                e.HasMany(p => p.Amenities)
                    .WithOne()
                    .HasForeignKey(a => a.IdPlace)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasMany(p => p.Reservations)
                    .WithOne(b => b.Place)
                    .HasForeignKey(a => a.IdPlace)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(p => p.User)
                   .WithMany()
                   .HasForeignKey(p => p.CreatedBy)

                   .OnDelete(DeleteBehavior.Restrict);
                e.OwnsOne(p => p.Address, a =>
                {
                    a.Property(d => d.Street).HasColumnName("Street");
                    a.Property(d => d.ZipCode).HasColumnName("ZipCode");
                    a.Property(d => d.City).HasColumnName("City");
                    a.Property(d => d.State).HasColumnName("State");
                    a.Property(d => d.Country).HasColumnName("Country");

                });
            });

            builder.Entity<User>(e =>
            {
                e.HasKey(p => p.Id);

                e.Property(e => e.Id)
                    .ValueGeneratedNever();
            });

            builder.Entity<PlaceAmenity>(e =>
            {
                e.HasKey(p => p.Id);
            });

            var baseEntityType = typeof(BaseEntity);
            var entityTypes = builder.Model.GetEntityTypes()
                .Where(t => baseEntityType.IsAssignableFrom(t.ClrType));

            foreach (var entityType in entityTypes)
            {
                builder.Entity(entityType.ClrType).Ignore(nameof(BaseEntity.Events));
            }

            base.OnModelCreating(builder);
        }
    }
}
