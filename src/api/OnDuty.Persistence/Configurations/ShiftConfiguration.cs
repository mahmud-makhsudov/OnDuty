using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnDuty.Domain.Managers;
using OnDuty.Domain.Restaurants;
using OnDuty.Domain.Scheduling;

namespace OnDuty.Persistence.Configurations;

public class ShiftConfiguration : IEntityTypeConfiguration<Shift>
{
    public void Configure(EntityTypeBuilder<Shift> builder)
    {
        builder.Property(shift => shift.Id).ValueGeneratedNever();

        builder.HasIndex(shift => new { shift.RestaurantId, shift.Date });

        builder.HasOne<Manager>()
            .WithMany()
            .HasForeignKey(shift => shift.ManagerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Restaurant>()
            .WithMany()
            .HasForeignKey(shift => shift.RestaurantId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
