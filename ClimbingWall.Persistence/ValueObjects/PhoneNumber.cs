using System.Text.RegularExpressions;
using ClimbingWall.Persistence.Exceptions;

namespace ClimbingWall.Persistence.ValueObjects;

public sealed record PhoneNumber
{
    public const int MaxLenght = 10;
    public const string Pattern = @"^\d{10}$";

    private static readonly Regex Regex = new(
        Pattern,
        RegexOptions.Compiled
    );

    private PhoneNumber(string value) => Value = value;

    public string Value { get; }

    public static PhoneNumber Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new PhoneNumberException("Phone number is empty.");

        value = value.Trim();

        if (value.Length > MaxLenght)
            throw new PhoneNumberException("Phone number is too long.");

        if (!Regex.IsMatch(value))
            throw new PhoneNumberException("Invalid phone number.");

        return new PhoneNumber(value);
    }

    public static implicit operator string(PhoneNumber email) => email.Value;
    public override string ToString() => Value;
}