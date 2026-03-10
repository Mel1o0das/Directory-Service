using CSharpFunctionalExtensions;

namespace DirectoryService.Domain.ValueObjects;

public record TimeZone
{
    private TimeZone(string value)
    {
        Value = value;
    }

    public string Value { get; }

    public static Result<TimeZone, string> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return "value is required";

        return new TimeZone(value);
    }
}