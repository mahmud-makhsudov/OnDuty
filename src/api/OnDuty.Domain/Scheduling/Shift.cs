namespace OnDuty.Domain.Scheduling;

public class Shift
{
    public Shift(Guid managerId, Guid restaurantId, DateOnly date, TimeOnly start, TimeOnly end)
    {
        if (managerId == Guid.Empty)
        {
            throw new ArgumentException("A shift must belong to a manager.", nameof(managerId));
        }

        if (restaurantId == Guid.Empty)
        {
            throw new ArgumentException("A shift must belong to a restaurant.", nameof(restaurantId));
        }

        if (end <= start)
        {
            throw new ArgumentException("A shift must end after it starts.", nameof(end));
        }

        ManagerId = managerId;
        RestaurantId = restaurantId;
        Date = date;
        Start = start;
        End = end;
    }

    public Guid Id { get; private set; } = Guid.NewGuid();

    public Guid ManagerId { get; private set; }

    public Guid RestaurantId { get; private set; }

    public DateOnly Date { get; private set; }

    public TimeOnly Start { get; private set; }

    public TimeOnly End { get; private set; }


    public void ApplyEdit(DraftShift edit)
    {
        ArgumentNullException.ThrowIfNull(edit);

        if (edit.SourceShiftId != Id)
        {
            throw new ArgumentException("The draft shift is not a copy of this shift.", nameof(edit));
        }

        if (edit.RestaurantId != RestaurantId)
        {
            throw new ArgumentException("The draft shift belongs to a different restaurant.", nameof(edit));
        }

        ManagerId = edit.ManagerId;
        Date = edit.Date;
        Start = edit.Start;
        End = edit.End;
    }

    public static Shift FromDraft(DraftShift draftShift)
    {
        ArgumentNullException.ThrowIfNull(draftShift);

        return new Shift(draftShift.ManagerId, draftShift.RestaurantId, draftShift.Date, draftShift.Start, draftShift.End);
    }

    public override string ToString() => $"{Date:yyyy-MM-dd} {Start:HH:mm}-{End:HH:mm}";

}
