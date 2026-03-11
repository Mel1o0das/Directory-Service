using CSharpFunctionalExtensions;
using DirectoryService.Domain.Shared;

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
        if (string.IsNullOrWhiteSpace(value) || value.Length >= Constants.Text.MAX_LOW_TEXT_LENGTH)
            return "value is invalid";

        return new Identifire(value);
    }
}