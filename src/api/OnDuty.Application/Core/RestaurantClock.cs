using OnDuty.Domain.Restaurants;

namespace OnDuty.Application.Core;

public static class RestaurantClock
{
    public static DateTime LocalNow(this TimeProvider timeProvider, Restaurant restaurant)
    {
        var timeZone = TimeZoneInfo.FindSystemTimeZoneById(restaurant.TimeZoneId);

        return TimeZoneInfo.ConvertTime(timeProvider.GetUtcNow(), timeZone).DateTime;
    }
}
