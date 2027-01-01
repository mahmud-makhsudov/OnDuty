using OnDuty.Domain.Managers;

namespace OnDuty.Application.Duty.DTOs;

public record UpcomingShiftDto(string ManagerName, Area Area, DateOnly Date, TimeOnly Start, TimeOnly End);
