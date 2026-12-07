namespace DeliveryService.Domain;

public class ExpressDelivery : IDeliveryMethod
{
    public string Name => "Express Delivery";

    public decimal CalculateCost(double totalWeight)
    {
        if (totalWeight <= 0)
        {
            throw new ArgumentException("Total weight must be greater than 0.");
        }

        const decimal baseRate = 100m;
        const decimal perKgRate = 20m;

        return baseRate + (decimal)totalWeight * perKgRate;
    }
}