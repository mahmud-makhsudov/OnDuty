using OnDuty.Domain.Restaurants;
using OnDuty.Domain.Scheduling;

namespace OnDuty.Domain.Duty;

public static class OnDutyCalculator
{
    public static IReadOnlyList<ManagerShift> CurrentlyOnDuty(Restaurant restaurant, IEnumerable<ManagerShift> shifts, DateTime localNow)
    {
        ArgumentNullException.ThrowIfNull(restaurant);
        ArgumentNullException.ThrowIfNull(shifts);

        return [.. OnDutyAt(DutyWindows(restaurant, shifts), localNow).Select(window => window.ManagerShift)];
    }

    public static IReadOnlyList<ManagerShift> NextUp(Restaurant restaurant, IEnumerable<ManagerShift> shifts, DateTime localNow)
    {
        ArgumentNullException.ThrowIfNull(restaurant);
        ArgumentNullException.ThrowIfNull(shifts);

        var windows = DutyWindows(restaurant, shifts).ToList();

        var onDutyManagerIds = OnDutyAt(windows, localNow)
            .Select(window => window.ManagerShift.Manager.Id)
            .ToHashSet();

        return [.. windows
            .Where(window => window.Start > localNow && !onDutyManagerIds.Contains(window.ManagerShift.Manager.Id))
            .GroupBy(window => window.ManagerShift.Manager.Area)
            .OrderBy(area => area.Key)
            .SelectMany(area => SoonestInArea(area))];
    }

    private static IEnumerable<DutyWindow> DutyWindows(Restaurant restaurant, IEnumerable<ManagerShift> shifts) =>
        shifts
            .Where(managerShift => managerShift.Manager.IsActive && managerShift.Shift.RestaurantId == restaurant.Id)
            .Select(managerShift => new DutyWindow(
                managerShift,
                managerShift.Shift.Date.ToDateTime(managerShift.Shift.Start).AddMinutes(-restaurant.BufferBeforeMinutes),
                managerShift.Shift.Date.ToDateTime(managerShift.Shift.End).AddMinutes(restaurant.BufferAfterMinutes)));

    private static IEnumerable<DutyWindow> OnDutyAt(IEnumerable<DutyWindow> windows, DateTime moment) =>
        windows
            .Where(window => window.Contains(moment))
            .GroupBy(window => window.ManagerShift.Manager.Id)
            .Select(managerWindows => managerWindows.MaxBy(window => window.End))
            .OrderBy(window => window.ManagerShift.Manager.Area)
            .ThenBy(window => window.Start)
            .ThenBy(window => window.ManagerShift.Manager.Name);

    private static IEnumerable<ManagerShift> SoonestInArea(IEnumerable<DutyWindow> areaWindows)
    {
        var soonestStart = areaWindows.Min(window => window.Start);

        return areaWindows
            .Where(window => window.Start == soonestStart)
            .OrderBy(window => window.ManagerShift.Manager.Name)
            .Select(window => window.ManagerShift);
    }

    private readonly record struct DutyWindow(ManagerShift ManagerShift, DateTime Start, DateTime End)
    {
        public bool Contains(DateTime moment) => Start <= moment && moment < End;
    }
}
