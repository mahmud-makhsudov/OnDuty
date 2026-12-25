using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnDuty.Domain.Restaurants;
using OnDuty.Domain.Scheduling;

namespace OnDuty.Persistence.Configurations;

public class ScheduleDraftConfiguration : IEntityTypeConfiguration<ScheduleDraft>
{
    public void Configure(EntityTypeBuilder<ScheduleDraft> builder)
    {
        builder.Property(draft => draft.Id).ValueGeneratedNever();

        builder.HasIndex(draft => new { draft.RestaurantId, draft.WeekStart }).IsUnique();

        builder.HasOne<Restaurant>()
            .WithMany()
            .HasForeignKey(draft => draft.RestaurantId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(draft => draft.Shifts)
            .WithOne()
            .HasForeignKey("ScheduleDraftId")
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);
    }
}
