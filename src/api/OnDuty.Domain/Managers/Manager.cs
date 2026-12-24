using System.Text.RegularExpressions;

namespace OnDuty.Domain.Managers;

public partial class Manager
{
    public const int MaxNameLength = 100;

    public Manager(Guid restaurantId, string name, Area area, string? phoneNumber = null)
    {
        if (restaurantId == Guid.Empty)
        {
            throw new ArgumentException("A manager must belong to a restaurant.", nameof(restaurantId));
        }

        RestaurantId = restaurantId;
        Name = ValidatedName(name);
        Area = ValidatedArea(area);
        PhoneNumber = ValidatedPhoneNumber(phoneNumber);
    }

    public Guid Id { get; private set; } = Guid.NewGuid();

    public Guid RestaurantId { get; private set; }

    public string Name { get; private set; }

    public Area Area { get; private set; }

    public string? PhoneNumber { get; private set; }

    public string? PhotoKey { get; private set; }

    public bool IsActive { get; private set; } = true;

    public void Rename(string name) => Name = ValidatedName(name);

    public void ChangeArea(Area area) => Area = ValidatedArea(area);

    public void ChangePhoneNumber(string? phoneNumber) => PhoneNumber = ValidatedPhoneNumber(phoneNumber);

    public void ChangePhoto(string? photoKey) =>
        PhotoKey = string.IsNullOrWhiteSpace(photoKey) ? null : photoKey.Trim();

    public void Deactivate() => IsActive = false;

    public void Activate() => IsActive = true;

    public override string ToString() => $"{Name} ({Area})";

    private static string ValidatedName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("A manager needs a name.", nameof(name));
        }

        var trimmed = name.Trim();

        if (trimmed.Length > MaxNameLength)
        {
            throw new ArgumentException($"A manager's name can't be longer than {MaxNameLength} characters.", nameof(name));
        }

        return trimmed;
    }

    private static Area ValidatedArea(Area area)
    {
        if (!Enum.IsDefined(area))
        {
            throw new ArgumentOutOfRangeException(nameof(area), area, "Unknown area.");
        }

        return area;
    }

    private static string? ValidatedPhoneNumber(string? phoneNumber)
    {
        if (string.IsNullOrWhiteSpace(phoneNumber))
        {
            return null;
        }

        var trimmed = phoneNumber.Trim();

        if (!InternationalPhoneNumber().IsMatch(trimmed))
        {
            throw new ArgumentException("A phone number must be in international format, for example +14165550123.", nameof(phoneNumber));
        }

        return trimmed;
    }

    [GeneratedRegex(@"^\+[1-9][0-9]{7,14}\z")]
    private static partial Regex InternationalPhoneNumber();
}
