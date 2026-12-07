namespace DeliveryService.Domain;

public record DeliveryAddress
{
    public string City { get; }
    public string Street { get; }
    public string House { get; }
    public string? Apartment { get; }

    public DeliveryAddress(string city, string street, string house, string? apartment = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(city);
        ArgumentException.ThrowIfNullOrWhiteSpace(street);
        ArgumentException.ThrowIfNullOrWhiteSpace(house);

        City = city.Trim();
        Street = street.Trim();
        House = house.Trim();
        Apartment = string.IsNullOrWhiteSpace(apartment) ? null : apartment.Trim();
    }

    public override string ToString()
    {
        return string.IsNullOrEmpty(Apartment)
            ? $"{City}, {Street}, {House}"
            : $"{City}, {Street}, {House}, кв. {Apartment}";
    }
}