using Microsoft.EntityFrameworkCore;
using OnDuty.Domain.Managers;
using OnDuty.Domain.Restaurants;
using OnDuty.Domain.Scheduling;

namespace OnDuty.Persistence;

/// <summary>Fills an empty development database with an invented restaurant.</summary>
public static class DemoData
{
    private const int _daysToSchedule = 28;

    public static async Task SeedAsync(AppDbContext context, DateOnly today)
    {
        if (await context.Restaurants.AnyAsync())
        {
            return;
        }

        var restaurant = new Restaurant("Demo Kitchen", "demo-kitchen");
        restaurant.SetBuffers(15, 15);

        var maya = new Manager(restaurant.Id, "Maya Chen", Area.FrontOfHouse, "+14165550101");
        var jordan = new Manager(restaurant.Id, "Jordan Reyes", Area.FrontOfHouse, "+14165550102");
        var priya = new Manager(restaurant.Id, "Priya Nair", Area.BackOfHouse, "+14165550103");
        var daniel = new Manager(restaurant.Id, "Daniel Okafor", Area.BackOfHouse, "+14165550104");

        context.Restaurants.Add(restaurant);
        context.Managers.AddRange(maya, jordan, priya, daniel);

        var monday = Week.StartOf(today);

        for (var day = 0; day < _daysToSchedule; day++)
        {
            var date = monday.AddDays(day);

            context.Shifts.AddRange(
                OpeningShift(maya, date),
                ClosingShift(jordan, date),
                OpeningShift(priya, date),
                ClosingShift(daniel, date));
        }

        await context.SaveChangesAsync();
    }

    private static Shift OpeningShift(Manager manager, DateOnly date) =>
        new(manager.Id, manager.RestaurantId, date, new TimeOnly(9, 0), new TimeOnly(17, 0));

    private static Shift ClosingShift(Manager manager, DateOnly date) =>
        new(manager.Id, manager.RestaurantId, date, new TimeOnly(16, 0), new TimeOnly(23, 30));
}
