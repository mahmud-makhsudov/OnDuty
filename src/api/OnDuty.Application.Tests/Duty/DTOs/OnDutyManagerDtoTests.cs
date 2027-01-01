using OnDuty.Application.Duty.DTOs;

namespace OnDuty.Application.Tests.Duty.DTOs;

public class OnDutyManagerDtoTests
{
    [Fact]
    public void Holds_only_what_staff_need_to_reach_the_manager()
    {
        var properties = typeof(OnDutyManagerDto).GetProperties().Select(property => property.Name);

        Assert.Equal(new[] { "ManagerName", "Area", "Date", "Start", "End", "PhoneNumber", "Handover" }, properties);
    }
}
