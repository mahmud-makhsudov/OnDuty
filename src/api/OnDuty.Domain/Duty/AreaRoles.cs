using OnDuty.Domain.Managers;
using OnDuty.Domain.Scheduling;

namespace OnDuty.Domain.Duty;

public record AreaRoles(
    Area Area,
    IReadOnlyList<ManagerShift> Openers,
    IReadOnlyList<ManagerShift> Closers);
