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
}
