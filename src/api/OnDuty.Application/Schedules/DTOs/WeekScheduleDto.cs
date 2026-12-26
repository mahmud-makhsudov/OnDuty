namespace OnDuty.Application.Schedules.DTOs;

public record WeekScheduleDto(
    string RestaurantName,
    DateOnly Today,
    DateOnly WeekStart,
    IReadOnlyList<ScheduledShiftDto> Shifts);
