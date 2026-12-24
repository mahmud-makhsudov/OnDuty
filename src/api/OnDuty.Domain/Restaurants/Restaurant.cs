using System.Text.RegularExpressions;

namespace OnDuty.Domain.Restaurants;

public partial class Restaurant
{
    public const string DefaultTimeZoneId = "America/Toronto";
    public const int MaxNameLength = 100;
    public const int MaxSlugLength = 50;
    public const int MaxBufferMinutes = 120;

    public Restaurant(string name, string slug, string timeZoneId = DefaultTimeZoneId)
    {
        Name = ValidatedName(name);
        Slug = ValidatedSlug(slug);
        TimeZoneId = ValidatedTimeZoneId(timeZoneId);
    }

    public Guid Id { get; private set; } = Guid.NewGuid();

    public string Name { get; private set; }

    public string Slug { get; private set; }

    public string TimeZoneId { get; private set; }

    public int BufferBeforeMinutes { get; private set; }

    public int BufferAfterMinutes { get; private set; }

    public void Rename(string name) => Name = ValidatedName(name);

    public void ChangeTimeZone(string timeZoneId) => TimeZoneId = ValidatedTimeZoneId(timeZoneId);

    public void SetBuffers(int beforeMinutes, int afterMinutes)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(beforeMinutes);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(beforeMinutes, MaxBufferMinutes);
        ArgumentOutOfRangeException.ThrowIfNegative(afterMinutes);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(afterMinutes, MaxBufferMinutes);

        BufferBeforeMinutes = beforeMinutes;
        BufferAfterMinutes = afterMinutes;
    }

    private static string ValidatedName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("A restaurant needs a name.", nameof(name));
        }

        var trimmed = name.Trim();

        if (trimmed.Length > MaxNameLength)
        {
            throw new ArgumentException($"A restaurant's name can't be longer than {MaxNameLength} characters.", nameof(name));
        }

        return trimmed;
    }

    private static string ValidatedSlug(string slug)
    {
        if (slug is null || slug.Length > MaxSlugLength || !SlugFormat().IsMatch(slug))
        {
            throw new ArgumentException(
                $"A slug must be at most {MaxSlugLength} lowercase letters, digits and single hyphens, for example \"main-street\".",
                nameof(slug));
        }

        return slug;
    }

    private static string ValidatedTimeZoneId(string timeZoneId)
    {
        if (string.IsNullOrWhiteSpace(timeZoneId))
        {
            throw new ArgumentException("A restaurant needs a time zone, for example \"America/Toronto\".", nameof(timeZoneId));
        }

        return timeZoneId.Trim();
    }

    [GeneratedRegex(@"^[a-z0-9]+(?:-[a-z0-9]+)*\z")]
    private static partial Regex SlugFormat();
}
