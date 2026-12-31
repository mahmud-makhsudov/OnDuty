using OnDuty.Domain.Users;
using OnDuty.Persistence.Users;

namespace OnDuty.Application.Tests.Users;

public class AppUserTests
{
    private const string Email = "maya@example.com";
    private const string DisplayName = "Maya Chen";

    private static readonly Guid _restaurantId = Guid.NewGuid();

    [Fact]
    public void Constructor_keeps_the_values_of_a_valid_user()
    {
        var user = new AppUser(Email, DisplayName, UserRole.Staff, _restaurantId);

        Assert.NotEqual(Guid.Empty, user.Id);
        Assert.Equal(Email, user.Email);
        Assert.Equal(DisplayName, user.DisplayName);
        Assert.Equal(UserRole.Staff, user.Role);
        Assert.Equal(_restaurantId, user.RestaurantId);
    }

    [Fact]
    public void Email_is_also_the_user_name()
    {
        var user = new AppUser(Email, DisplayName, UserRole.Staff, _restaurantId);

        Assert.Equal(Email, user.UserName);
    }

    [Fact]
    public void Constructor_trims_the_email_and_the_display_name()
    {
        var user = new AppUser($"  {Email}  ", $"  {DisplayName}  ", UserRole.Staff, _restaurantId);

        Assert.Equal(Email, user.Email);
        Assert.Equal(Email, user.UserName);
        Assert.Equal(DisplayName, user.DisplayName);
    }

    [Fact]
    public void Staff_wait_for_approval()
    {
        var user = new AppUser(Email, DisplayName, UserRole.Staff, _restaurantId);

        Assert.Equal(UserStatus.PendingApproval, user.Status);
    }

    [Fact]
    public void Admin_is_approved_from_the_start()
    {
        var user = new AppUser(Email, DisplayName, UserRole.Admin, _restaurantId);

        Assert.Equal(UserStatus.Approved, user.Status);
    }

    [Fact]
    public void SuperAdmin_is_approved_from_the_start_and_has_no_restaurant()
    {
        var user = new AppUser(Email, DisplayName, UserRole.SuperAdmin, restaurantId: null);

        Assert.Equal(UserStatus.Approved, user.Status);
        Assert.Null(user.RestaurantId);
    }

    [Fact]
    public void Approve_gives_waiting_staff_access()
    {
        var user = new AppUser(Email, DisplayName, UserRole.Staff, _restaurantId);

        user.Approve();

        Assert.Equal(UserStatus.Approved, user.Status);
    }

    [Fact]
    public void Approve_rejects_a_user_who_is_not_waiting()
    {
        var user = new AppUser(Email, DisplayName, UserRole.Admin, _restaurantId);

        Assert.Throws<InvalidOperationException>(user.Approve);
    }

    [Theory]
    [InlineData(UserRole.Staff)]
    [InlineData(UserRole.Admin)]
    public void Staff_and_admins_need_a_restaurant(UserRole role)
    {
        var exception = Assert.Throws<ArgumentException>(
            () => new AppUser(Email, DisplayName, role, restaurantId: null));

        Assert.Equal("restaurantId", exception.ParamName);
    }

    [Fact]
    public void SuperAdmin_cannot_have_a_restaurant()
    {
        var exception = Assert.Throws<ArgumentException>(
            () => new AppUser(Email, DisplayName, UserRole.SuperAdmin, _restaurantId));

        Assert.Equal("restaurantId", exception.ParamName);
    }

    [Fact]
    public void Constructor_rejects_an_empty_restaurant_id()
    {
        var exception = Assert.Throws<ArgumentException>(
            () => new AppUser(Email, DisplayName, UserRole.Staff, Guid.Empty));

        Assert.Equal("restaurantId", exception.ParamName);
    }

    [Fact]
    public void Constructor_rejects_an_unknown_role()
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(
            () => new AppUser(Email, DisplayName, (UserRole)99, _restaurantId));

        Assert.Equal("role", exception.ParamName);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_rejects_an_empty_email(string email)
    {
        var exception = Assert.Throws<ArgumentException>(
            () => new AppUser(email, DisplayName, UserRole.Staff, _restaurantId));

        Assert.Equal("email", exception.ParamName);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_rejects_an_empty_display_name(string displayName)
    {
        var exception = Assert.Throws<ArgumentException>(
            () => new AppUser(Email, displayName, UserRole.Staff, _restaurantId));

        Assert.Equal("displayName", exception.ParamName);
    }

    [Fact]
    public void Constructor_accepts_a_display_name_of_the_maximum_length()
    {
        var longest = new string('a', AppUser.MaxDisplayNameLength);

        var user = new AppUser(Email, longest, UserRole.Staff, _restaurantId);

        Assert.Equal(longest, user.DisplayName);
    }

    [Fact]
    public void Constructor_rejects_a_display_name_longer_than_the_maximum()
    {
        var tooLong = new string('a', AppUser.MaxDisplayNameLength + 1);

        var exception = Assert.Throws<ArgumentException>(
            () => new AppUser(Email, tooLong, UserRole.Staff, _restaurantId));

        Assert.Equal("displayName", exception.ParamName);
    }
}
