namespace DeliveryService.Domain;

public class Parcel
{
    public int Id { get; }
    public string Description { get; }
    public double Weight { get; }

    public Parcel(int id, string description, double weight)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
        ArgumentException.ThrowIfNullOrWhiteSpace(description);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(weight);

        Id = id;
        Description = description.Trim();
        Weight = weight;
    }

    public override string ToString()
    {
        return $"{Description} ({Weight} kg)";
    }
}