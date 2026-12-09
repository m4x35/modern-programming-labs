namespace DeliveryService.Domain;

public interface ICustomerNotifier
{
    void NotifyDeliveryCompleted(DeliveryOrder order);
}

public sealed class ConsoleCustomerNotifier : ICustomerNotifier
{
    public void NotifyDeliveryCompleted(DeliveryOrder order)
    {
        ArgumentNullException.ThrowIfNull(order);
        Console.WriteLine($"   [ConsoleNotifier -> {order.Customer.Phone}] Шановний(а) {order.Customer.Name}, ваше замовлення #{order.Id} доставлено за адресою: {order.Address}!");
    }
}

public sealed class InMemoryCustomerNotifier : ICustomerNotifier
{
    private readonly List<string> _sentMessages = new();

    public IReadOnlyList<string> SentMessages => _sentMessages.AsReadOnly();

    public void NotifyDeliveryCompleted(DeliveryOrder order)
    {
        ArgumentNullException.ThrowIfNull(order);
        string message = $"Замовлення #{order.Id} для {order.Customer.Name} ({order.Customer.Phone}) доставлено.";
        _sentMessages.Add(message);
    }
}
