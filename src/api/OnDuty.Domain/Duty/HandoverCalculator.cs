using OnDuty.Domain.Scheduling;

namespace OnDuty.Domain.Duty;

public static class HandoverCalculator
{

    public static Handover? For(ManagerShift leaving, IEnumerable<ManagerShift> shifts, DateTime localNow)
    {
        ArgumentNullException.ThrowIfNull(leaving);
        ArgumentNullException.ThrowIfNull(shifts);

        var leavesAt = leaving.Shift.Date.ToDateTime(leaving.Shift.End);

        if (localNow < leavesAt.AddMinutes(-30))
        {
            return null;
        }

        var workingAfterwards = shifts
            .Where(managerShift => IsWorkingAt(managerShift.Shift, leavesAt))
            .ToList();

        if (workingAfterwards.Any(managerShift => managerShift.Manager.Id == leaving.Manager.Id))
        {
            return null;
        }

        return new Handover([.. workingAfterwards
            .Where(managerShift => managerShift.Manager.IsActive && managerShift.Manager.Area == leaving.Manager.Area)
            .OrderBy(managerShift => managerShift.Manager.Name)]);
    }

    private static bool IsWorkingAt(Shift shift, DateTime moment) =>
        shift.Date.ToDateTime(shift.Start) <= moment && moment < shift.Date.ToDateTime(shift.End);
}
