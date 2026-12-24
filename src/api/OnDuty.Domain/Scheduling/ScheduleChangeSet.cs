namespace OnDuty.Domain.Scheduling;

public record ScheduleChangeSet(
    IReadOnlyList<DraftShift> Added,
    IReadOnlyList<ShiftEdit> Edited,
    IReadOnlyList<Shift> Removed)
{
    public bool HasChanges => Added.Count > 0 || Edited.Count > 0 || Removed.Count > 0;
}
