using Microsoft.Extensions.Logging;

namespace DeliveryService.Domain;

public sealed class DeliveryApplicationService(
    ICustomerNotifier notifier,
    ILogger<DeliveryApplicationService> logger)
{
    private readonly ICustomerNotifier _notifier = notifier ?? throw new ArgumentNullException(nameof(notifier));
    private readonly ILogger<DeliveryApplicationService> _logger = logger ?? throw new ArgumentNullException(nameof(logger));

    public void CompleteDelivery(DeliveryOrder order)
    {
        ArgumentNullException.ThrowIfNull(order);

        _logger.LogInformation("Спроба завершити доставку замовлення {OrderId} (поточний статус: {Status})", order.Id, order.GetStatus());

        try
        {
            // Предметна перевірка та зміна стану залишаються у доменній сутності DeliveryOrder
            order.CompleteDelivery();
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning("Не вдалося завершити замовлення {OrderId} у статусі {Status}: {Reason}", order.Id, order.GetStatus(), ex.Message);
            throw;
        }

        _notifier.NotifyDeliveryCompleted(order);
        _logger.LogInformation("Доставку замовлення {OrderId} успішно завершено, сповіщення надіслано клієнту {CustomerName}", order.Id, order.Customer.Name);
    }
}
