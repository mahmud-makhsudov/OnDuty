using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnDuty.Domain.Managers;
using OnDuty.Domain.Restaurants;

namespace OnDuty.Persistence.Configurations;

public class ManagerConfiguration : IEntityTypeConfiguration<Manager>
{
    public void Configure(EntityTypeBuilder<Manager> builder)
    {
        builder.Property(manager => manager.Id).ValueGeneratedNever();
        builder.Property(manager => manager.Name).HasMaxLength(Manager.MaxNameLength);
        builder.Property(manager => manager.Area).HasConversion<string>().HasMaxLength(20);
        builder.Property(manager => manager.PhoneNumber).HasMaxLength(16);
        builder.Property(manager => manager.PhotoKey).HasMaxLength(200);

        builder.HasOne<Restaurant>()
            .WithMany()
            .HasForeignKey(manager => manager.RestaurantId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
