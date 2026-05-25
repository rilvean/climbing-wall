using System.Text.RegularExpressions;
using ClimbingWall.Persistence.Exceptions;

namespace ClimbingWall.Persistence.ValueObjects;

public sealed record Email
{
    public const int MaxLength = 50;

    public const string Pattern =
        @"^(?!.*(\.\.|__|\+\+|--))[a-z0-9][a-z0-9._+-]+[a-z0-9]@[a-z][a-z0-9.-]+[a-z0-9]\.[a-z]{2,}$";

    private static readonly Regex Regex = new(
        Pattern,
        RegexOptions.Compiled
    );

    private Email(string value) => Value = value;

    public string Value { get; }

    public static Email Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new EmailException("Email is empty.");

        value = value.Trim().ToLower();

        if (value.Length > MaxLength)
            throw new EmailException("Email is too long.");

        if (!Regex.IsMatch(value))
            throw new EmailException("Invalid email.");

        return new Email(value);
    }

    public static implicit operator string(Email email) => email.Value;
    public override string ToString() => Value;
}