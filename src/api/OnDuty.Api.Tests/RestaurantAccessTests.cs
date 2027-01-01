using System.Net;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using OnDuty.Api.Tests.Support;
using OnDuty.Domain.Users;
using OnDuty.Persistence;
using OnDuty.Persistence.Users;

namespace OnDuty.Api.Tests;

[Collection(ApiCollection.Name)]
public class RestaurantAccessTests(ApiFixture api)
{
    private const string UnknownRestaurant = "no-such-kitchen";

    [Theory]
    [InlineData(ApiFixture.OwnRestaurant, "on-duty")]
    [InlineData(ApiFixture.OwnRestaurant, "schedule")]
    [InlineData(UnknownRestaurant, "on-duty")]
    public async Task Visitor_who_is_not_signed_in_sees_nothing(string slug, string page)
    {
        var response = await api.CreateClient().GetAsync(AddressOf(slug, page));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData("staff@example.com", "on-duty")]
    [InlineData("staff@example.com", "schedule")]
    [InlineData("admin@example.com", "on-duty")]
    [InlineData("admin@example.com", "schedule")]
    public async Task Staff_and_admins_see_their_own_restaurant(string email, string page)
    {
        var client = await api.SignInAsync(email);

        var response = await client.GetAsync(AddressOf(ApiFixture.OwnRestaurant, page));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Theory]
    [InlineData("staff@example.com", ApiFixture.OtherRestaurant, "on-duty")]
    [InlineData("staff@example.com", ApiFixture.OtherRestaurant, "schedule")]
    [InlineData("staff@example.com", UnknownRestaurant, "on-duty")]
    [InlineData("admin@example.com", ApiFixture.OtherRestaurant, "on-duty")]
    [InlineData("admin@example.com", ApiFixture.OtherRestaurant, "schedule")]
    public async Task Staff_and_admins_are_refused_everywhere_else(string email, string slug, string page)
    {
        var client = await api.SignInAsync(email);

        var response = await client.GetAsync(AddressOf(slug, page));

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Theory]
    [InlineData(ApiFixture.OwnRestaurant, HttpStatusCode.OK)]
    [InlineData(ApiFixture.OtherRestaurant, HttpStatusCode.OK)]
    [InlineData(UnknownRestaurant, HttpStatusCode.NotFound)]
    public async Task SuperAdmin_sees_every_restaurant(string slug, HttpStatusCode expected)
    {
        var client = await api.SignInAsync("superadmin@example.com");

        var response = await client.GetAsync(AddressOf(slug, "on-duty"));

        Assert.Equal(expected, response.StatusCode);
    }

    [Fact]
    public async Task Removed_user_is_refused_even_with_a_valid_cookie()
    {
        var email = await AddStaffAsync();
        var client = await api.SignInAsync(email);

        await RemoveAsync(email);
        var response = await client.GetAsync(AddressOf(ApiFixture.OwnRestaurant, "on-duty"));

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    private static string AddressOf(string slug, string page) => $"/api/restaurants/{slug}/{page}";

    private async Task<string> AddStaffAsync()
    {
        await using var scope = api.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
        var restaurant = await context.Restaurants.SingleAsync(restaurant => restaurant.Slug == ApiFixture.OwnRestaurant);

        var email = $"{Guid.NewGuid():N}@example.com";
        var user = new AppUser(email, "Maya Chen", UserRole.Staff, restaurant.Id) { EmailConfirmed = true };
        user.Approve();

        var created = await userManager.CreateAsync(user, ApiFixture.Password);
        Assert.True(created.Succeeded);

        return email;
    }

    private async Task RemoveAsync(string email)
    {
        await using var scope = api.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        await context.Users
            .Where(user => user.Email == email)
            .ExecuteUpdateAsync(setters => setters.SetProperty(user => user.Status, UserStatus.Removed));
    }
}
