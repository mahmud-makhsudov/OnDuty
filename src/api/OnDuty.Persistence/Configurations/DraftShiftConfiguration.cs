using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnDuty.Domain.Managers;
using OnDuty.Domain.Restaurants;
using OnDuty.Domain.Scheduling;

namespace OnDuty.Persistence.Configurations;

public class DraftShiftConfiguration : IEntityTypeConfiguration<DraftShift>
{
    public void Configure(EntityTypeBuilder<DraftShift> builder)
    {
        builder.ToTable("DraftShifts");

        builder.Property(draftShift => draftShift.Id).ValueGeneratedNever();

        // SourceShiftId has no foreign key on purpose: the published shift may be deleted while a draft still points to it.

        builder.HasOne<Manager>()
            .WithMany()
            .HasForeignKey(draftShift => draftShift.ManagerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Restaurant>()
            .WithMany()
            .HasForeignKey(draftShift => draftShift.RestaurantId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
