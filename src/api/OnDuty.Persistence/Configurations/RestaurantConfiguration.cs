using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnDuty.Domain.Restaurants;

namespace OnDuty.Persistence.Configurations;

public class RestaurantConfiguration : IEntityTypeConfiguration<Restaurant>
{
    public void Configure(EntityTypeBuilder<Restaurant> builder)
    {
        builder.Property(restaurant => restaurant.Id).ValueGeneratedNever();
        builder.Property(restaurant => restaurant.Name).HasMaxLength(Restaurant.MaxNameLength);
        builder.Property(restaurant => restaurant.Slug).HasMaxLength(Restaurant.MaxSlugLength);
        builder.Property(restaurant => restaurant.TimeZoneId).HasMaxLength(100);

        builder.HasIndex(restaurant => restaurant.Slug).IsUnique();
    }
}
