using CSharpFunctionalExtensions;

namespace DirectoryService.Domain.ValueObjects;

public record Identifire
{
    private Identifire(string value)
    {
        Value = value;
    }

    public string Value { get; }

    public static Result<Identifire, string> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Length >= 150)
            return "value is invalid";

        return new Identifire(value);
    }
}