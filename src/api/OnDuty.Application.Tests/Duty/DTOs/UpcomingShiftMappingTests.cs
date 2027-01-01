using OnDuty.Application.Duty.DTOs;
using OnDuty.Domain.Managers;
using OnDuty.Domain.Scheduling;

namespace OnDuty.Application.Tests.Duty.DTOs;

public class UpcomingShiftMappingTests
{
    [Fact]
    public void ToUpcomingDto_copies_the_name_area_and_times()
    {
        var manager = new Manager(Guid.NewGuid(), "Maya Chen", Area.BackOfHouse, "+14165550101");
        var shift = new Shift(manager.Id, manager.RestaurantId, new DateOnly(2026, 12, 1), new TimeOnly(9, 0), new TimeOnly(17, 0));

        var dto = new ManagerShift(manager, shift).ToUpcomingDto();

        Assert.Equal("Maya Chen", dto.ManagerName);
        Assert.Equal(Area.BackOfHouse, dto.Area);
        Assert.Equal(new DateOnly(2026, 12, 1), dto.Date);
        Assert.Equal(new TimeOnly(9, 0), dto.Start);
        Assert.Equal(new TimeOnly(17, 0), dto.End);
    }

    [Fact]
    public void UpcomingShiftDto_holds_nothing_beyond_names_and_schedules()
    {
        var properties = typeof(UpcomingShiftDto).GetProperties().Select(property => property.Name);

        Assert.Equal(new[] { "ManagerName", "Area", "Date", "Start", "End" }, properties);
    }
}
