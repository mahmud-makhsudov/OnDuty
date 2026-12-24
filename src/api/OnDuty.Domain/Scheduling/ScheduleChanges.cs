namespace OnDuty.Domain.Scheduling;

public static class ScheduleChanges
{
    public static ScheduleChangeSet Between(IEnumerable<Shift> published, IEnumerable<DraftShift> draft)
    {
        ArgumentNullException.ThrowIfNull(published);
        ArgumentNullException.ThrowIfNull(draft);

        var publishedById = published.ToDictionary(shift => shift.Id);
        var draftShifts = draft.ToList();

        var added = new List<DraftShift>();
        var edited = new List<ShiftEdit>();

        foreach (var draftShift in draftShifts)
        {
            var source = SourceOf(draftShift, publishedById);

            if (source is null)
            {
                added.Add(draftShift);
                continue;
            }

            if (IsDifferent(source, draftShift))
            {
                edited.Add(new ShiftEdit(source, draftShift));
            }
        }

        var usedSourceIds = draftShifts
            .Select(draftShift => draftShift.SourceShiftId)
            .ToHashSet();

        var removed = publishedById.Values
            .Where(shift => !usedSourceIds.Contains(shift.Id));

        return new ScheduleChangeSet(
            [.. added.OrderBy(shift => shift.Date).ThenBy(shift => shift.Start)],
            [.. edited.OrderBy(edit => edit.After.Date).ThenBy(edit => edit.After.Start)],
            [.. removed.OrderBy(shift => shift.Date).ThenBy(shift => shift.Start)]);
    }

    private static Shift? SourceOf(DraftShift draftShift, IReadOnlyDictionary<Guid, Shift> publishedById) =>
        draftShift.SourceShiftId is Guid sourceId && publishedById.TryGetValue(sourceId, out var source)
            ? source
            : null;

    private static bool IsDifferent(Shift before, DraftShift after) =>
        before.ManagerId != after.ManagerId
        || before.Date != after.Date
        || before.Start != after.Start
        || before.End != after.End;
}
