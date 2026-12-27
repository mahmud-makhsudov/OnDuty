using OnDuty.Application.Duty.DTOs;

namespace OnDuty.Application.Tests.Duty.DTOs;

public class OnDutyManagerDtoTests
{
    [Fact]
    public void Holds_nothing_beyond_names_and_schedules()
    {
        var properties = typeof(OnDutyManagerDto).GetProperties().Select(property => property.Name);

        Assert.Equal(new[] { "ManagerName", "Area", "Date", "Start", "End", "Handover" }, properties);
    }
}
