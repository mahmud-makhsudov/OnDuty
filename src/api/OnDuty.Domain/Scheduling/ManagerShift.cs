using OnDuty.Domain.Managers;

namespace OnDuty.Domain.Scheduling;

public record ManagerShift
{
    public ManagerShift(Manager manager, Shift shift)
    {
        ArgumentNullException.ThrowIfNull(manager);
        ArgumentNullException.ThrowIfNull(shift);

        if (shift.ManagerId != manager.Id)
        {
            throw new ArgumentException("The shift belongs to a different manager.", nameof(shift));
        }

        if (shift.RestaurantId != manager.RestaurantId)
        {
            throw new ArgumentException("The shift is at a different restaurant than the manager's.", nameof(shift));
        }

        Manager = manager;
        Shift = shift;
    }

    public Manager Manager { get; }

    public Shift Shift { get; }
}
