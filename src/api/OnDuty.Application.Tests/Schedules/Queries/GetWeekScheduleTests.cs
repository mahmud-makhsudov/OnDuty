using OnDuty.Application.Core;
using OnDuty.Application.Schedules.DTOs;
using OnDuty.Application.Schedules.Queries;
using OnDuty.Application.Tests.Support;
using OnDuty.Domain.Managers;
using OnDuty.Domain.Restaurants;
using OnDuty.Domain.Scheduling;

namespace OnDuty.Application.Tests.Schedules.Queries;

[Collection(DatabaseCollection.Name)]
public class GetWeekScheduleTests(DatabaseFixture database)
{
    private static readonly DateOnly _monday = new(2026, 11, 30);
    private static readonly DateOnly _sunday = new(2026, 12, 6);

    private readonly Restaurant _restaurant = CreateRestaurant();

    [Fact]
    public async Task An_unknown_restaurant_is_not_found()
    {
        var result = await AskAsync("no-such-restaurant", _monday);

        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorKind.NotFound, result.Error?.Kind);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    [InlineData(6)]
    public async Task Any_day_of_the_week_gives_the_week_that_starts_on_its_Monday(int daysAfterMonday)
    {
        await SaveAsync(_restaurant);

        var result = await AskAsync(_restaurant.Slug, _monday.AddDays(daysAfterMonday));

        Assert.Equal(_monday, result.Value.WeekStart);
    }

    [Fact]
    public async Task Without_a_date_it_is_the_current_week_at_the_restaurant()
    {
        await SaveAsync(_restaurant);
        var sundayEveningInToronto = new DateTimeOffset(_sunday, new TimeOnly(20, 0), TimeSpan.FromHours(-5));

        var result = await AskAsync(_restaurant.Slug, date: null, sundayEveningInToronto);

        Assert.Equal(_restaurant.Name, result.Value.RestaurantName);
        Assert.Equal(_sunday, result.Value.Today);
        Assert.Equal(_monday, result.Value.WeekStart);
    }

    [Fact]
    public async Task Only_shifts_from_Monday_to_Sunday_are_included()
    {
        var maya = CreateManager("Maya Chen");
        await SaveAsync(
            _restaurant,
            [maya],
            [
                ShiftOf(maya, _monday.AddDays(-1), 9),
                ShiftOf(maya, _monday, 9),
                ShiftOf(maya, _sunday, 9),
                ShiftOf(maya, _sunday.AddDays(1), 9),
            ]);

        var result = await AskAsync(_restaurant.Slug, _monday);

        Assert.Equal(new[] { _monday, _sunday }, result.Value.Shifts.Select(shift => shift.Date));
    }

    [Fact]
    public async Task Shifts_are_ordered_by_date_then_start_then_name()
    {
        var maya = CreateManager("Maya Chen");
        var alex = CreateManager("Alex Kim");
        await SaveAsync(
            _restaurant,
            [maya, alex],
            [
                ShiftOf(alex, _monday.AddDays(1), 7),
                ShiftOf(maya, _monday, 12),
                ShiftOf(maya, _monday.AddDays(2), 9),
                ShiftOf(alex, _monday.AddDays(2), 9),
                ShiftOf(alex, _monday, 9),
            ]);

        var result = await AskAsync(_restaurant.Slug, _monday);

        Assert.Equal(
            new[] { "Alex Kim", "Maya Chen", "Alex Kim", "Alex Kim", "Maya Chen" },
            result.Value.Shifts.Select(shift => shift.ManagerName));
    }

    [Fact]
    public async Task Inactive_managers_are_not_shown()
    {
        var maya = CreateManager("Maya Chen");
        maya.Deactivate();
        await SaveAsync(_restaurant, [maya], [ShiftOf(maya, _monday, 9)]);

        var result = await AskAsync(_restaurant.Slug, _monday);

        Assert.Empty(result.Value.Shifts);
    }

    [Fact]
    public async Task Shifts_of_another_restaurant_are_not_shown()
    {
        var otherRestaurant = CreateRestaurant();
        var kim = new Manager(otherRestaurant.Id, "Kim Lee", Area.FrontOfHouse);
        await SaveAsync(_restaurant);
        await SaveAsync(otherRestaurant, [kim], [ShiftOf(kim, _monday, 9)]);

        var result = await AskAsync(_restaurant.Slug, _monday);

        Assert.Empty(result.Value.Shifts);
    }

    private async Task<Result<WeekScheduleDto>> AskAsync(string slug, DateOnly? date, DateTimeOffset? now = null)
    {
        await using var context = database.CreateContext();
        var clock = new FixedTimeProvider(now ?? new DateTimeOffset(2026, 12, 1, 12, 0, 0, TimeSpan.FromHours(-5)));
        var handler = new GetWeekScheduleHandler(context, clock);

        return await handler.Handle(new GetWeekScheduleQuery(slug, date), CancellationToken.None);
    }

    private async Task SaveAsync(Restaurant restaurant, Manager[]? managers = null, Shift[]? shifts = null)
    {
        await using var context = database.CreateContext();
        context.Restaurants.Add(restaurant);
        context.Managers.AddRange(managers ?? []);
        context.Shifts.AddRange(shifts ?? []);
        await context.SaveChangesAsync();
    }

    private static Restaurant CreateRestaurant() => new("Main Street", $"main-street-{Guid.NewGuid():N}");

    private Manager CreateManager(string name) => new(_restaurant.Id, name, Area.FrontOfHouse);

    private static Shift ShiftOf(Manager manager, DateOnly date, int startHour) =>
        new(manager.Id, manager.RestaurantId, date, new TimeOnly(startHour, 0), new TimeOnly(startHour + 8, 0));
}
