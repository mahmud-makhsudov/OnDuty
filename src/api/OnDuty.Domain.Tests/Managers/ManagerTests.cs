using OnDuty.Domain.Managers;

namespace OnDuty.Domain.Tests.Managers;

public class ManagerTests
{
    private static readonly Guid _restaurantId = Guid.NewGuid();

    [Fact]
    public void Constructor_keeps_the_values_of_a_valid_manager()
    {
        var manager = new Manager(_restaurantId, "Maya Chen", Area.FrontOfHouse, "+14165550123");

        Assert.NotEqual(Guid.Empty, manager.Id);
        Assert.Equal(_restaurantId, manager.RestaurantId);
        Assert.Equal("Maya Chen", manager.Name);
        Assert.Equal(Area.FrontOfHouse, manager.Area);
        Assert.Equal("+14165550123", manager.PhoneNumber);
    }

    [Fact]
    public void New_manager_is_active_and_has_no_photo()
    {
        var manager = CreateManager();

        Assert.True(manager.IsActive);
        Assert.Null(manager.PhotoKey);
    }

    [Fact]
    public void Constructor_trims_the_name()
    {
        var manager = new Manager(_restaurantId, "  Maya Chen  ", Area.FrontOfHouse);

        Assert.Equal("Maya Chen", manager.Name);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_rejects_an_empty_name(string name)
    {
        var exception = Assert.Throws<ArgumentException>(
            () => new Manager(_restaurantId, name, Area.FrontOfHouse));

        Assert.Equal("name", exception.ParamName);
    }

    [Fact]
    public void Constructor_rejects_a_name_longer_than_the_maximum()
    {
        var tooLong = new string('a', Manager.MaxNameLength + 1);

        var exception = Assert.Throws<ArgumentException>(
            () => new Manager(_restaurantId, tooLong, Area.FrontOfHouse));

        Assert.Equal("name", exception.ParamName);
    }

    [Fact]
    public void Constructor_rejects_a_missing_restaurant()
    {
        var exception = Assert.Throws<ArgumentException>(
            () => new Manager(Guid.Empty, "Maya Chen", Area.FrontOfHouse));

        Assert.Equal("restaurantId", exception.ParamName);
    }

    [Fact]
    public void Constructor_rejects_an_unknown_area()
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(
            () => new Manager(_restaurantId, "Maya Chen", (Area)99));

        Assert.Equal("area", exception.ParamName);
    }

    [Theory]
    [InlineData("4165550123")]
    [InlineData("416-555-0123")]
    [InlineData("+1 416 555 0123")]
    [InlineData("+0123456789")]
    [InlineData("+1234")]
    [InlineData("+1\u0664\u0661\u0666\u0665\u0665\u0665\u0660\u0661\u0662\u0663")]
    public void Constructor_rejects_a_phone_number_not_in_international_format(string phoneNumber)
    {
        var exception = Assert.Throws<ArgumentException>(
            () => new Manager(_restaurantId, "Maya Chen", Area.FrontOfHouse, phoneNumber));

        Assert.Equal("phoneNumber", exception.ParamName);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_treats_a_blank_phone_number_as_none(string? phoneNumber)
    {
        var manager = new Manager(_restaurantId, "Maya Chen", Area.FrontOfHouse, phoneNumber);

        Assert.Null(manager.PhoneNumber);
    }

    [Fact]
    public void Rename_changes_the_name()
    {
        var manager = CreateManager();

        manager.Rename("Maya Patel");

        Assert.Equal("Maya Patel", manager.Name);
    }

    [Fact]
    public void Rename_rejects_an_empty_name_and_keeps_the_old_one()
    {
        var manager = CreateManager();

        var exception = Assert.Throws<ArgumentException>(() => manager.Rename(" "));

        Assert.Equal("name", exception.ParamName);
        Assert.Equal("Maya Chen", manager.Name);
    }

    [Fact]
    public void ChangeArea_moves_the_manager_to_the_other_area()
    {
        var manager = CreateManager();

        manager.ChangeArea(Area.BackOfHouse);

        Assert.Equal(Area.BackOfHouse, manager.Area);
    }

    [Fact]
    public void ChangePhoneNumber_replaces_and_removes_the_number()
    {
        var manager = CreateManager();

        manager.ChangePhoneNumber("+16475550199");
        Assert.Equal("+16475550199", manager.PhoneNumber);

        manager.ChangePhoneNumber(null);
        Assert.Null(manager.PhoneNumber);
    }

    [Fact]
    public void ChangePhoneNumber_rejects_a_number_not_in_international_format()
    {
        var manager = CreateManager();

        var exception = Assert.Throws<ArgumentException>(() => manager.ChangePhoneNumber("647-555-0199"));

        Assert.Equal("phoneNumber", exception.ParamName);
    }

    [Fact]
    public void ChangePhoto_sets_and_removes_the_photo()
    {
        var manager = CreateManager();

        manager.ChangePhoto("managers/maya.jpg");
        Assert.Equal("managers/maya.jpg", manager.PhotoKey);

        manager.ChangePhoto(null);
        Assert.Null(manager.PhotoKey);
    }

    [Fact]
    public void Deactivate_and_Activate_switch_the_manager_off_and_on()
    {
        var manager = CreateManager();

        manager.Deactivate();
        Assert.False(manager.IsActive);

        manager.Activate();
        Assert.True(manager.IsActive);
    }

    private static Manager CreateManager() => new(_restaurantId, "Maya Chen", Area.FrontOfHouse);
}
