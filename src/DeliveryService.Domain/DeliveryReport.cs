namespace DeliveryService.Domain;

public sealed record DeliveryReport(
    int DeliveryId,
    string CustomerName,
    string Status,
    int ParcelsCount,
    double TotalWeight,
    decimal Cost)
{
    public static DeliveryReport FromOrder(DeliveryOrder order)
    {
        ArgumentNullException.ThrowIfNull(order);

        return new DeliveryReport(
            DeliveryId: order.Id,
            CustomerName: order.Customer.Name,
            Status: order.GetStatus(),
            ParcelsCount: order.Parcels.Count,
            TotalWeight: order.GetTotalWeight(),
            Cost: order.GetDeliveryCost());
    }
}
