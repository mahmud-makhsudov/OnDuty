namespace OnDuty.Domain;

public record AreaRoles(
    Area Area,
    IReadOnlyList<ManagerShift> Openers,
    IReadOnlyList<ManagerShift> Closers);

public static class DayRoles
{
    public static IReadOnlyList<AreaRoles> For(Restaurant restaurant, IEnumerable<ManagerShift> shifts, DateOnly date)
    {
        ArgumentNullException.ThrowIfNull(restaurant);
        ArgumentNullException.ThrowIfNull(shifts);

        return [.. shifts
            .Where(managerShift =>
                managerShift.Manager.IsActive
                && managerShift.Shift.RestaurantId == restaurant.Id
                && managerShift.Shift.Date == date)
            .GroupBy(managerShift => managerShift.Manager.Area)
            .OrderBy(area => area.Key)
            .Select(area => RolesIn(area))];
    }

    private static AreaRoles RolesIn(IGrouping<Area, ManagerShift> areaShifts)
    {
        var earliestStart = areaShifts.Min(managerShift => managerShift.Shift.Start);
        var latestEnd = areaShifts.Max(managerShift => managerShift.Shift.End);

        var openers = areaShifts
            .Where(managerShift => managerShift.Shift.Start == earliestStart)
            .OrderBy(managerShift => managerShift.Manager.Name)
            .ToList();

        var closers = areaShifts
            .Where(managerShift => managerShift.Shift.End == latestEnd)
            .OrderBy(managerShift => managerShift.Manager.Name)
            .ToList();

        return new AreaRoles(areaShifts.Key, openers, closers);
    }
}
