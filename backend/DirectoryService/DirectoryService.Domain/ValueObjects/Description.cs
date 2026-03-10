using CSharpFunctionalExtensions;

namespace DirectoryService.Domain.ValueObjects;

public record Description
{
    private Description(string value)
    {
        Value = value;
    }

    public string Value { get; }

    public static Result<Description, string> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value) && value.Length >= 1000)
            return "value is invalid";

        return new Description(value);
    }
}