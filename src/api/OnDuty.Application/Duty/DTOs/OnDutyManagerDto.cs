using OnDuty.Domain.Managers;

namespace OnDuty.Application.Duty.DTOs;

public record OnDutyManagerDto(
    string ManagerName,
    Area Area,
    DateOnly Date,
    TimeOnly Start,
    TimeOnly End,
    string? PhoneNumber,
    HandoverDto? Handover);
