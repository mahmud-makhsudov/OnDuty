using OnDuty.Domain.Scheduling;

namespace OnDuty.Application.Duty.DTOs;

public static class UpcomingShiftMapping
{
    public static UpcomingShiftDto ToUpcomingDto(this ManagerShift managerShift) => new(
        managerShift.Manager.Name,
        managerShift.Manager.Area,
        managerShift.Shift.Date,
        managerShift.Shift.Start,
        managerShift.Shift.End
    );
}
