using OnDuty.Domain.Scheduling;

namespace OnDuty.Domain.Duty;

public record Handover(IReadOnlyList<ManagerShift> TakingOver);
