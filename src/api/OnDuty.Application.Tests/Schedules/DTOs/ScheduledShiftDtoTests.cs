using OnDuty.Application.Schedules.DTOs;

namespace OnDuty.Application.Tests.Schedules.DTOs;

public class ScheduledShiftDtoTests
{
    [Fact]
    public void Holds_nothing_beyond_names_and_schedules()
    {
        var properties = typeof(ScheduledShiftDto).GetProperties().Select(property => property.Name);

        Assert.Equal(new[] { "ManagerName", "Area", "Date", "Start", "End", "IsOpening", "IsClosing" }, properties);
    }
}
