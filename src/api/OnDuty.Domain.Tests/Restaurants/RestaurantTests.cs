using OnDuty.Domain.Restaurants;

namespace OnDuty.Domain.Tests.Restaurants;

public class RestaurantTests
{
    [Fact]
    public void Constructor_keeps_the_values_of_a_valid_restaurant()
    {
        var restaurant = new Restaurant("Main Street", "main-street");

        Assert.NotEqual(Guid.Empty, restaurant.Id);
        Assert.Equal("Main Street", restaurant.Name);
        Assert.Equal("main-street", restaurant.Slug);
    }

    [Fact]
    public void New_restaurant_uses_Toronto_time_and_no_buffers()
    {
        var restaurant = CreateRestaurant();

        Assert.Equal("America/Toronto", restaurant.TimeZoneId);
        Assert.Equal(0, restaurant.BufferBeforeMinutes);
        Assert.Equal(0, restaurant.BufferAfterMinutes);
    }

    [Fact]
    public void Constructor_accepts_another_time_zone()
    {
        var restaurant = new Restaurant("Granville", "granville", "America/Vancouver");

        Assert.Equal("America/Vancouver", restaurant.TimeZoneId);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_rejects_an_empty_name(string name)
    {
        var exception = Assert.Throws<ArgumentException>(() => new Restaurant(name, "main-street"));

        Assert.Equal("name", exception.ParamName);
    }

    [Fact]
    public void Constructor_rejects_a_name_longer_than_the_maximum()
    {
        var tooLong = new string('a', Restaurant.MaxNameLength + 1);

        var exception = Assert.Throws<ArgumentException>(() => new Restaurant(tooLong, "main-street"));

        Assert.Equal("name", exception.ParamName);
    }

    [Theory]
    [InlineData("main")]
    [InlineData("main-street")]
    [InlineData("store-1")]
    public void Constructor_accepts_a_valid_slug(string slug)
    {
        var restaurant = new Restaurant("Main Street", slug);

        Assert.Equal(slug, restaurant.Slug);
    }

    [Theory]
    [InlineData("")]
    [InlineData("Main-Street")]
    [InlineData("main street")]
    [InlineData("main_street")]
    [InlineData("-main")]
    [InlineData("main-")]
    [InlineData("main--street")]
    [InlineData("main-street\n")]
    public void Constructor_rejects_an_invalid_slug(string slug)
    {
        var exception = Assert.Throws<ArgumentException>(() => new Restaurant("Main Street", slug));

        Assert.Equal("slug", exception.ParamName);
    }

    [Fact]
    public void Constructor_rejects_a_slug_longer_than_the_maximum()
    {
        var tooLong = new string('a', Restaurant.MaxSlugLength + 1);

        var exception = Assert.Throws<ArgumentException>(() => new Restaurant("Main Street", tooLong));

        Assert.Equal("slug", exception.ParamName);
    }

    [Fact]
    public void Constructor_rejects_an_empty_time_zone()
    {
        var exception = Assert.Throws<ArgumentException>(() => new Restaurant("Main Street", "main-street", " "));

        Assert.Equal("timeZoneId", exception.ParamName);
    }

    [Fact]
    public void Rename_changes_the_name()
    {
        var restaurant = CreateRestaurant();

        restaurant.Rename("Main Street West");

        Assert.Equal("Main Street West", restaurant.Name);
    }

    [Fact]
    public void ChangeTimeZone_changes_the_time_zone()
    {
        var restaurant = CreateRestaurant();

        restaurant.ChangeTimeZone("America/Vancouver");

        Assert.Equal("America/Vancouver", restaurant.TimeZoneId);
    }

    [Fact]
    public void SetBuffers_changes_both_buffers()
    {
        var restaurant = CreateRestaurant();

        restaurant.SetBuffers(15, 30);

        Assert.Equal(15, restaurant.BufferBeforeMinutes);
        Assert.Equal(30, restaurant.BufferAfterMinutes);
    }

    [Fact]
    public void SetBuffers_accepts_zero_and_the_maximum()
    {
        var restaurant = CreateRestaurant();

        restaurant.SetBuffers(0, Restaurant.MaxBufferMinutes);

        Assert.Equal(0, restaurant.BufferBeforeMinutes);
        Assert.Equal(Restaurant.MaxBufferMinutes, restaurant.BufferAfterMinutes);
    }

    [Theory]
    [InlineData(-1, 0, "beforeMinutes")]
    [InlineData(0, -1, "afterMinutes")]
    [InlineData(Restaurant.MaxBufferMinutes + 1, 0, "beforeMinutes")]
    [InlineData(0, Restaurant.MaxBufferMinutes + 1, "afterMinutes")]
    public void SetBuffers_rejects_a_buffer_outside_the_allowed_range(int before, int after, string expectedParamName)
    {
        var restaurant = CreateRestaurant();

        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => restaurant.SetBuffers(before, after));

        Assert.Equal(expectedParamName, exception.ParamName);
    }

    [Fact]
    public void SetBuffers_changes_nothing_when_one_value_is_rejected()
    {
        var restaurant = CreateRestaurant();
        restaurant.SetBuffers(15, 15);

        Assert.Throws<ArgumentOutOfRangeException>(() => restaurant.SetBuffers(30, -1));

        Assert.Equal(15, restaurant.BufferBeforeMinutes);
        Assert.Equal(15, restaurant.BufferAfterMinutes);
    }

    private static Restaurant CreateRestaurant() => new("Main Street", "main-street");
}
