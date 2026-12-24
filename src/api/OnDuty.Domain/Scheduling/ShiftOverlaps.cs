namespace OnDuty.Domain.Scheduling;

public static class ShiftOverlaps
{
    public static IReadOnlyList<ShiftOverlap> Find(IEnumerable<DraftShift> shifts)
    {
        ArgumentNullException.ThrowIfNull(shifts);

        var overlaps = new List<ShiftOverlap>();

        foreach (var managerDay in shifts.GroupBy(shift => (shift.ManagerId, shift.Date)))
        {
            var sorted = managerDay
                .OrderBy(shift => shift.Start)
                .ThenBy(shift => shift.End)
                .ToList();

            for (var i = 0; i < sorted.Count; i++)
            {
                for (var j = i + 1; j < sorted.Count; j++)
                {
                    if (Overlap(sorted[i], sorted[j]))
                    {
                        overlaps.Add(new ShiftOverlap(sorted[i], sorted[j]));
                    }
                }
            }
        }

        return
        [
            .. overlaps
                .OrderBy(overlap => overlap.First.Date)
                .ThenBy(overlap => overlap.First.Start)
        ];
    }

    private static bool Overlap(DraftShift a, DraftShift b) =>
        a.Start < b.End && b.Start < a.End;
}
