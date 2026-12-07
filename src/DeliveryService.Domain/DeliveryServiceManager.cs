namespace DeliveryService.Domain;

// Publisher (видавець події)
public class DeliveryServiceManager
{
    public event EventHandler<DeliveryOrder>? DeliveryCompleted;

    public void AssignCourier(DeliveryOrder order, Courier courier, Action<string> logger)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(courier);
        ArgumentNullException.ThrowIfNull(logger);

        order.AssignCourier(courier);
        logger($"Замовленню #{order.Id} призначено кур'єра: {courier.Name}");
    }

    public void StartDelivery(DeliveryOrder order, Action<string> logger)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(logger);

        order.StartDelivery();
        logger($"Доставку замовлення #{order.Id} розпочато (клієнт: {order.Customer.Name})");
    }

    public void CompleteDelivery(DeliveryOrder order, Action<string> logger)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(logger);

        order.CompleteDelivery();
        logger($"Доставку замовлення #{order.Id} успішно завершено");

        // Сповіщення всіх підписників про подію DeliveryCompleted
        DeliveryCompleted?.Invoke(this, order);
    }
}

// Subscriber 1
public class CustomerNotificationService
{
    public void Handle(object? sender, DeliveryOrder order)
    {
        Console.WriteLine($"   [SMS -> {order.Customer.Phone}] Шановний(а) {order.Customer.Name}, ваше замовлення #{order.Id} доставлено за адресою: {order.Address}!");
    }
}

// Subscriber 2
public class LoggingService
{
    public void Handle(object? sender, DeliveryOrder order)
    {
        Console.WriteLine($"   [AUDIT LOG] {DateTime.Now:yyyy-MM-dd HH:mm:ss} | Замовлення #{order.Id} закрито. Кур'єр: {order.Courier?.Name ?? "Не призначено"}, сума: {order.GetDeliveryCost():F2} грн.");
    }
}