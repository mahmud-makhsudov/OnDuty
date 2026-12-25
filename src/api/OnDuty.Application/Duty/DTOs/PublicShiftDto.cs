using OnDuty.Domain.Managers;

namespace OnDuty.Application.Duty.DTOs;

public record PublicShiftDto(string ManagerName, Area Area, DateOnly Date, TimeOnly Start, TimeOnly End);
