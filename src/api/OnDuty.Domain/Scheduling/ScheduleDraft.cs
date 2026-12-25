namespace OnDuty.Domain.Scheduling;

public class ScheduleDraft
{
    private readonly List<DraftShift> _shifts = [];

    public ScheduleDraft(Guid restaurantId, DateOnly weekStart)
    {
        if (restaurantId == Guid.Empty)
        {
            throw new ArgumentException("A schedule draft must belong to a restaurant.", nameof(restaurantId));
        }

        if (Week.StartOf(weekStart) != weekStart)
        {
            throw new ArgumentException("A schedule draft must start on a Monday.", nameof(weekStart));
        }

        RestaurantId = restaurantId;
        WeekStart = weekStart;
    }

    public Guid Id { get; private set; } = Guid.NewGuid();

    public Guid RestaurantId { get; private set; }

    public DateOnly WeekStart { get; private set; }

    public IReadOnlyList<DraftShift> Shifts => _shifts;

    public void Add(DraftShift shift)
    {
        ArgumentNullException.ThrowIfNull(shift);

        if (shift.RestaurantId != RestaurantId)
        {
            throw new ArgumentException("The shift belongs to a different restaurant.", nameof(shift));
        }

        if (Week.StartOf(shift.Date) != WeekStart)
        {
            throw new ArgumentException("The shift is outside the draft's week.", nameof(shift));
        }

        if (shift.SourceShiftId is not null && _shifts.Any(existing => existing.SourceShiftId == shift.SourceShiftId))
        {
            throw new ArgumentException("The draft already has a copy of this published shift.", nameof(shift));
        }

        _shifts.Add(shift);
    }

    public void Remove(Guid draftShiftId) => _shifts.Remove(FindShift(draftShiftId));

    public void Reschedule(Guid draftShiftId, DateOnly date, TimeOnly start, TimeOnly end)
    {
        var draftShift = FindShift(draftShiftId);

        if (Week.StartOf(date) != WeekStart)
        {
            throw new ArgumentException("The new date is outside the draft's week.", nameof(date));
        }

        draftShift.Reschedule(date, start, end);
    }

    public void Reassign(Guid draftShiftId, Guid managerId)
    {
         FindShift(draftShiftId).Reassign(managerId);
    }

    private DraftShift FindShift(Guid draftShiftId) =>
        _shifts.Find(existing => existing.Id == draftShiftId)
        ?? throw new ArgumentException("The draft has no shift with this ID.", nameof(draftShiftId));
}
