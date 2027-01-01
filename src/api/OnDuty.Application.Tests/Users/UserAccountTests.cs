using OnDuty.Application.Users;
using OnDuty.Domain.Users;

namespace OnDuty.Application.Tests.Users;

public class UserAccountTests
{
    private static readonly UserAccount _staff = new(
        Guid.NewGuid(),
        "Maya Chen",
        UserRole.Staff,
        UserStatus.Approved,
        EmailConfirmed: true,
        "demo-kitchen");

    private static readonly UserAccount _superAdmin = _staff with { Role = UserRole.SuperAdmin, RestaurantSlug = null };

    [Theory]
    [InlineData(UserRole.Staff)]
    [InlineData(UserRole.Admin)]
    public void Staff_and_admins_see_only_their_own_restaurant(UserRole role)
    {
        var account = _staff with { Role = role };

        Assert.True(account.CanSee("demo-kitchen"));
        Assert.False(account.CanSee("other-kitchen"));
    }

    [Fact]
    public void SuperAdmin_sees_every_restaurant()
    {
        Assert.True(_superAdmin.CanSee("demo-kitchen"));
        Assert.True(_superAdmin.CanSee("other-kitchen"));
    }

    [Theory]
    [InlineData(UserStatus.PendingApproval)]
    [InlineData(UserStatus.Removed)]
    public void User_who_is_not_approved_sees_nothing(UserStatus status)
    {
        Assert.False((_staff with { Status = status }).CanSee("demo-kitchen"));
        Assert.False((_superAdmin with { Status = status }).CanSee("demo-kitchen"));
    }
}
