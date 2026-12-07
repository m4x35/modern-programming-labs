namespace DeliveryService.Domain;

public record DeliveryAddress(
    string City,
    string Street,
    string Building,
    string? Apartment
)
{
    public override string ToString()
    {
        return string.IsNullOrWhiteSpace(Apartment)
            ? $"{City}, {Street}, {Building}"
            : $"{City}, {Street}, {Building}, кв. {Apartment}";
    }
}