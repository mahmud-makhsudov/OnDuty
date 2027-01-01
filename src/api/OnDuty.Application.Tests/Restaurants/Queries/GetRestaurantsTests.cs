using OnDuty.Application.Core;
using OnDuty.Application.Restaurants.DTOs;
using OnDuty.Application.Restaurants.Queries;
using OnDuty.Application.Tests.Support;
using OnDuty.Application.Users;
using OnDuty.Domain.Restaurants;
using OnDuty.Domain.Users;

namespace OnDuty.Application.Tests.Restaurants.Queries;

[Collection(DatabaseCollection.Name)]
public class GetRestaurantsTests(DatabaseFixture database)
{
    private static readonly UserAccount _superAdmin = new(
        Guid.NewGuid(),
        "Robin Blake",
        UserRole.SuperAdmin,
        UserStatus.Approved,
        EmailConfirmed: true,
        RestaurantSlug: null);

    [Fact]
    public async Task SuperAdmin_gets_every_restaurant_sorted_by_name()
    {
        var second = new Restaurant("Beta Kitchen", $"beta-{Guid.NewGuid():N}");
        var first = new Restaurant("Alpha Grill", $"alpha-{Guid.NewGuid():N}");
        await SaveAsync(second, first);

        var result = await AskAsync(_superAdmin, _superAdmin.Id);

        var added = result.Value.Where(restaurant => restaurant.Slug == first.Slug || restaurant.Slug == second.Slug);
        Assert.Equal([new RestaurantDto("Alpha Grill", first.Slug), new RestaurantDto("Beta Kitchen", second.Slug)], added);
    }

    [Theory]
    [InlineData(UserRole.Staff)]
    [InlineData(UserRole.Admin)]
    public async Task Staff_and_admins_are_refused(UserRole role)
    {
        var result = await AskAsync(_superAdmin with { Role = role }, _superAdmin.Id);

        Assert.Equal(ErrorKind.Forbidden, result.Error?.Kind);
    }

    [Fact]
    public async Task Removed_SuperAdmin_is_refused()
    {
        var result = await AskAsync(_superAdmin with { Status = UserStatus.Removed }, _superAdmin.Id);

        Assert.Equal(ErrorKind.Forbidden, result.Error?.Kind);
    }

    [Fact]
    public async Task User_who_does_not_exist_is_refused()
    {
        var result = await AskAsync(_superAdmin, Guid.NewGuid());

        Assert.Equal(ErrorKind.Forbidden, result.Error?.Kind);
    }

    private async Task<Result<IReadOnlyList<RestaurantDto>>> AskAsync(UserAccount account, Guid userId)
    {
        await using var context = database.CreateContext();
        var handler = new GetRestaurantsHandler(new FakeUserAccounts(account), context);

        return await handler.Handle(new GetRestaurantsQuery(userId), CancellationToken.None);
    }

    private async Task SaveAsync(params Restaurant[] restaurants)
    {
        await using var context = database.CreateContext();
        context.Restaurants.AddRange(restaurants);
        await context.SaveChangesAsync();
    }
}
