namespace OnDuty.Application.Duty.DTOs;

public record OnDutyNowDto(
    string RestaurantName,
    DateOnly Today,
    IReadOnlyList<PublicShiftDto> OnDuty,
    IReadOnlyList<PublicShiftDto> NextUp);
