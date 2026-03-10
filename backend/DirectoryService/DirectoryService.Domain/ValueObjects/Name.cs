using CSharpFunctionalExtensions;

namespace DirectoryService.Domain.ValueObjects;

public record Name
{
    private Name(string value)
    {
        Value = value;
    }

    public string Value { get; }

    public static Result<Name, string> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Length >= 150)
            return "value is invalid";

        return new Name(value);
    }
}