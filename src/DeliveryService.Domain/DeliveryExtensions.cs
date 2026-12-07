namespace DeliveryService.Domain;

public static class DeliveryExtensions
{
    // Класичні extension methods за Варіантом 5
    public static bool IsHeavy(this DeliveryOrder delivery)
    {
        ArgumentNullException.ThrowIfNull(delivery);
        return delivery.GetTotalWeight() > 20.0;
    }

    public static string GetSummary(this DeliveryOrder delivery)
    {
        ArgumentNullException.ThrowIfNull(delivery);

        string status = delivery switch
        {
            { IsCancelled: true } => "Скасовано",
            { IsCompleted: true } => "Завершено",
            { IsStarted: true } => "У дорозі",
            _ => "Створено"
        };

        return $"Замовлення #{delivery.Id} | Клієнт: {delivery.Customer.Name} | Вага: {delivery.GetTotalWeight():F1} кг | Вартість: {delivery.GetDeliveryCost():F2} грн | Статус: {status}";
    }

    // Додаткове завдання: C# 14 extension block
    extension(DeliveryOrder order)
    {
        public bool HasAssignedCourier => order.Courier is not null;

        public string GetRouteLabel() =>
            $"{order.Address} (посилок: {order.Parcels.Count})";
    }
}