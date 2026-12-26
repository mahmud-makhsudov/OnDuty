using OnDuty.Domain.Managers;

namespace OnDuty.Application.Schedules.DTOs;

public record ScheduledShiftDto(
    string ManagerName,
    Area Area,
    DateOnly Date,
    TimeOnly Start,
    TimeOnly End,
    bool IsOpening,
    bool IsClosing);
