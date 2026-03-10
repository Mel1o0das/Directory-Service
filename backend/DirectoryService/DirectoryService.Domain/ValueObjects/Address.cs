using CSharpFunctionalExtensions;

namespace DirectoryService.Domain.ValueObjects;

public record Address
{
    private Address(string city, string street, short streetNumber)
    {
        City = city;
        Street = street;
        StreetNumber = streetNumber;
    }

    public string City { get; }

    public string Street { get; }

    public short StreetNumber { get; }

    public static Result<Address, string> Create(string city, string street, short streetNumber)
    {
        if (string.IsNullOrWhiteSpace(city))
            return "value is required";

        if (string.IsNullOrWhiteSpace(street))
            return "value is required";

        if (streetNumber <= 0)
            return "value is invalid";

        return new Address(city, street, streetNumber);
    }
}