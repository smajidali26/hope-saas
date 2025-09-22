namespace Hope.Core.Common.ValueObjects;

/// <summary>
/// Phone number value object for international phone number formatting
/// </summary>
public class PhoneNumber
{
    public string CountryCode { get; private set; }
    public string Number { get; private set; }

    private PhoneNumber() { } // For EF Core

    public PhoneNumber(string countryCode, string number)
    {
        CountryCode = countryCode ?? throw new ArgumentNullException(nameof(countryCode));
        Number = number ?? throw new ArgumentNullException(nameof(number));
    }

    public override string ToString()
    {
        return $"{CountryCode} {Number}";
    }

    public override bool Equals(object? obj)
    {
        if (obj is not PhoneNumber other) return false;
        return CountryCode == other.CountryCode && Number == other.Number;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(CountryCode, Number);
    }
}