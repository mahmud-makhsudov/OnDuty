namespace OnDuty.Application.Duty.DTOs;

public record OnDutyNowDto(
    string RestaurantName,
    DateOnly Today,
    IReadOnlyList<OnDutyManagerDto> OnDuty,
    IReadOnlyList<UpcomingShiftDto> NextUp);
