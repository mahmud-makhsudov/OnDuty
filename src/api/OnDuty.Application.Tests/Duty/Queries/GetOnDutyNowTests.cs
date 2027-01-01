using OnDuty.Application.Core;
using OnDuty.Application.Duty.DTOs;
using OnDuty.Application.Duty.Queries;
using OnDuty.Application.Tests.Support;
using OnDuty.Domain.Managers;
using OnDuty.Domain.Restaurants;
using OnDuty.Domain.Scheduling;

namespace OnDuty.Application.Tests.Duty.Queries;

[Collection(DatabaseCollection.Name)]
public class GetOnDutyNowTests(DatabaseFixture database)
{
    private static readonly DateOnly _tuesday = new(2026, 12, 1);
    private static readonly DateOnly _wednesday = new(2026, 12, 2);

    [Fact]
    public async Task An_unknown_restaurant_is_not_found()
    {
        var result = await AskAsync("no-such-restaurant", TorontoTime(_tuesday, 12, 0));

        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorKind.NotFound, result.Error?.Kind);
    }

    [Fact]
    public async Task A_manager_is_on_duty_during_their_shift()
    {
        var restaurant = CreateRestaurant();
        await SaveAsync(restaurant, ShiftOf(restaurant, "Maya Chen", _tuesday, new TimeOnly(9, 0), new TimeOnly(17, 0), "+14165550101"));

        var result = await AskAsync(restaurant.Slug, TorontoTime(_tuesday, 12, 0));

        var expected = new OnDutyManagerDto(
            "Maya Chen",
            Area.FrontOfHouse,
            _tuesday,
            new TimeOnly(9, 0),
            new TimeOnly(17, 0),
            "+14165550101",
            Handover: null);
        Assert.Equal(expected, Assert.Single(result.Value.OnDuty));
        Assert.Empty(result.Value.NextUp);
    }

    [Fact]
    public async Task A_manager_on_duty_may_have_no_phone_number()
    {
        var restaurant = CreateRestaurant();
        await SaveAsync(restaurant, ShiftOf(restaurant, "Maya Chen", _tuesday, new TimeOnly(9, 0), new TimeOnly(17, 0)));

        var result = await AskAsync(restaurant.Slug, TorontoTime(_tuesday, 12, 0));

        Assert.Null(Assert.Single(result.Value.OnDuty).PhoneNumber);
    }

    [Fact]
    public async Task The_answer_names_the_restaurant()
    {
        var restaurant = CreateRestaurant();
        await SaveAsync(restaurant, ShiftOf(restaurant, "Maya Chen", _tuesday, new TimeOnly(9, 0), new TimeOnly(17, 0)));

        var result = await AskAsync(restaurant.Slug, TorontoTime(_tuesday, 12, 0));

        Assert.Equal(restaurant.Name, result.Value.RestaurantName);
    }

    [Fact]
    public async Task Now_is_the_local_time_of_the_restaurant()
    {
        var restaurant = CreateRestaurant();
        await SaveAsync(restaurant, ShiftOf(restaurant, "Maya Chen", _tuesday, new TimeOnly(16, 0), new TimeOnly(23, 0)));

        // 8 PM on Tuesday in Toronto is already 1 AM on Wednesday in UTC.
        var result = await AskAsync(restaurant.Slug, TorontoTime(_tuesday, 20, 0));

        Assert.Equal(_tuesday, result.Value.Today);
        Assert.Equal("Maya Chen", Assert.Single(result.Value.OnDuty).ManagerName);
    }

    [Fact]
    public async Task A_shift_of_yesterday_still_counts_while_its_buffer_runs_past_midnight()
    {
        var restaurant = CreateRestaurant();
        await SaveAsync(restaurant, ShiftOf(restaurant, "Maya Chen", _tuesday, new TimeOnly(17, 0), new TimeOnly(23, 50)));

        var result = await AskAsync(restaurant.Slug, TorontoTime(_wednesday, 0, 4));

        Assert.Equal("Maya Chen", Assert.Single(result.Value.OnDuty).ManagerName);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(7)]
    public async Task Next_up_looks_up_to_seven_days_ahead(int daysAhead)
    {
        var restaurant = CreateRestaurant();
        var date = _tuesday.AddDays(daysAhead);
        await SaveAsync(restaurant, ShiftOf(restaurant, "Maya Chen", date, new TimeOnly(9, 0), new TimeOnly(17, 0)));

        var result = await AskAsync(restaurant.Slug, TorontoTime(_tuesday, 12, 0));

        Assert.Empty(result.Value.OnDuty);
        Assert.Equal(date, Assert.Single(result.Value.NextUp).Date);
    }

    [Fact]
    public async Task A_shift_more_than_seven_days_ahead_is_not_next_up()
    {
        var restaurant = CreateRestaurant();
        await SaveAsync(restaurant, ShiftOf(restaurant, "Maya Chen", _tuesday.AddDays(8), new TimeOnly(9, 0), new TimeOnly(17, 0)));

        var result = await AskAsync(restaurant.Slug, TorontoTime(_tuesday, 12, 0));

        Assert.Empty(result.Value.NextUp);
    }

    [Fact]
    public async Task Managers_of_another_restaurant_are_not_shown()
    {
        var restaurant = CreateRestaurant();
        var otherRestaurant = CreateRestaurant();
        await SaveAsync(restaurant, ShiftOf(restaurant, "Maya Chen", _tuesday, new TimeOnly(9, 0), new TimeOnly(17, 0)));
        await SaveAsync(otherRestaurant, ShiftOf(otherRestaurant, "Kim Lee", _tuesday, new TimeOnly(9, 0), new TimeOnly(17, 0)));

        var result = await AskAsync(restaurant.Slug, TorontoTime(_tuesday, 12, 0));

        Assert.Equal("Maya Chen", Assert.Single(result.Value.OnDuty).ManagerName);
    }

    [Fact]
    public async Task A_manager_who_leaves_soon_shows_who_takes_over()
    {
        var restaurant = CreateRestaurant();
        await SaveAsync(
            restaurant,
            ShiftOf(restaurant, "Maya Chen", _tuesday, new TimeOnly(9, 0), new TimeOnly(17, 0)),
            ShiftOf(restaurant, "Jordan Reyes", _tuesday, new TimeOnly(16, 0), new TimeOnly(23, 0)));

        var result = await AskAsync(restaurant.Slug, TorontoTime(_tuesday, 16, 45));

        var maya = Assert.Single(result.Value.OnDuty, manager => manager.ManagerName == "Maya Chen");
        var jordan = Assert.Single(result.Value.OnDuty, manager => manager.ManagerName == "Jordan Reyes");
        Assert.Equal("Jordan Reyes", Assert.Single(maya.Handover!.TakingOver));
        Assert.Null(jordan.Handover);
    }

    [Fact]
    public async Task A_manager_who_leaves_soon_without_a_successor_has_an_empty_handover()
    {
        var restaurant = CreateRestaurant();
        await SaveAsync(restaurant, ShiftOf(restaurant, "Maya Chen", _tuesday, new TimeOnly(9, 0), new TimeOnly(17, 0)));

        var result = await AskAsync(restaurant.Slug, TorontoTime(_tuesday, 16, 45));

        var maya = Assert.Single(result.Value.OnDuty);
        Assert.NotNull(maya.Handover);
        Assert.Empty(maya.Handover.TakingOver);
    }

    private async Task<Result<OnDutyNowDto>> AskAsync(string slug, DateTimeOffset now)
    {
        await using var context = database.CreateContext();
        var handler = new GetOnDutyNowHandler(context, new FixedTimeProvider(now));

        return await handler.Handle(new GetOnDutyNowQuery(slug), CancellationToken.None);
    }

    private async Task SaveAsync(Restaurant restaurant, params ManagerShift[] managerShifts)
    {
        await using var context = database.CreateContext();
        context.Restaurants.Add(restaurant);
        context.Managers.AddRange(managerShifts.Select(managerShift => managerShift.Manager));
        context.Shifts.AddRange(managerShifts.Select(managerShift => managerShift.Shift));
        await context.SaveChangesAsync();
    }

    // Every test uses its own restaurant, so tests can share one database without affecting each other.
    private static Restaurant CreateRestaurant()
    {
        var restaurant = new Restaurant("Main Street", $"main-street-{Guid.NewGuid():N}");
        restaurant.SetBuffers(15, 15);

        return restaurant;
    }

    private static ManagerShift ShiftOf(
        Restaurant restaurant,
        string managerName,
        DateOnly date,
        TimeOnly start,
        TimeOnly end,
        string? phoneNumber = null)
    {
        var manager = new Manager(restaurant.Id, managerName, Area.FrontOfHouse, phoneNumber);

        return new ManagerShift(manager, new Shift(manager.Id, restaurant.Id, date, start, end));
    }

    // Toronto is five hours behind UTC in December.
    private static DateTimeOffset TorontoTime(DateOnly date, int hour, int minute) =>
        new(date, new TimeOnly(hour, minute), TimeSpan.FromHours(-5));
}
