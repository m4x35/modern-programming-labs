namespace DeliveryService.Domain;

public class StandardDelivery : IDeliveryMethod
{
    public string Name => "Standard Delivery";

    public decimal CalculateCost(double totalWeight)
    {
        if (totalWeight <= 0)
        {
            throw new ArgumentException("Total weight must be greater than 0.");
        }

        const decimal baseRate = 50m;
        const decimal perKgRate = 10m;

        return baseRate + (decimal)totalWeight * perKgRate;
    }
}