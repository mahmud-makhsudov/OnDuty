namespace OnDuty.Application.Duty.DTOs;

public record OnDutyNowDto(IReadOnlyList<PublicShiftDto> OnDuty, IReadOnlyList<PublicShiftDto> NextUp);
