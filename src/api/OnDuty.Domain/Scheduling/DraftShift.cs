namespace OnDuty.Domain.Scheduling;

public class DraftShift
{
    public DraftShift(Guid? sourceShiftId, Guid managerId, Guid restaurantId, DateOnly date, TimeOnly start, TimeOnly end)
    {
        if (sourceShiftId == Guid.Empty)
        {
            throw new ArgumentException("A source shift ID can't be empty; use null for a newly added shift.", nameof(sourceShiftId));
        }

        if (managerId == Guid.Empty)
        {
            throw new ArgumentException("A draft shift must belong to a manager.", nameof(managerId));
        }

        if (restaurantId == Guid.Empty)
        {
            throw new ArgumentException("A draft shift must belong to a restaurant.", nameof(restaurantId));
        }

        EnsureEndsAfterStart(start, end);

        SourceShiftId = sourceShiftId;
        ManagerId = managerId;
        RestaurantId = restaurantId;
        Date = date;
        Start = start;
        End = end;
    }

    public Guid Id { get; private set; } = Guid.NewGuid();

    public Guid? SourceShiftId { get; private set; }

    public Guid ManagerId { get; private set; }

    public Guid RestaurantId { get; private set; }

    public DateOnly Date { get; private set; }

    public TimeOnly Start { get; private set; }

    public TimeOnly End { get; private set; }

    public static DraftShift CopyOf(Shift shift)
    {
        ArgumentNullException.ThrowIfNull(shift);

        return new DraftShift(shift.Id, shift.ManagerId, shift.RestaurantId, shift.Date, shift.Start, shift.End);
    }

    internal void Reschedule(DateOnly date, TimeOnly start, TimeOnly end)
    {
        EnsureEndsAfterStart(start, end);

        Date = date;
        Start = start;
        End = end;
    }

    internal void Reassign(Guid managerId)
    {
        if (managerId == Guid.Empty)
        {
            throw new ArgumentException("A draft shift must belong to a manager.", nameof(managerId));
        }

        ManagerId = managerId;
    }

    public override string ToString() => $"{Date:yyyy-MM-dd} {Start:HH:mm}-{End:HH:mm}";

    private static void EnsureEndsAfterStart(TimeOnly start, TimeOnly end)
    {
        if (end <= start)
        {
            throw new ArgumentException("A shift must end after it starts.", nameof(end));
        }
    }
}
