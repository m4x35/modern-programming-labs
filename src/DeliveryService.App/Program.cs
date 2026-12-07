using DeliveryService.Domain;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("Modern Programming Course");
Console.WriteLine("Student: Кулик Максим | Group: 401-ТК | Variant: 5 | .NET: 10");
Console.WriteLine(new string('=', 65));

InMemoryRepository<DeliveryOrder> orderRepository = DeliveryTestData.CreateSeededOrderRepository();
IReadOnlyCollection<DeliveryOrder> orders = orderRepository.GetAll();

Console.WriteLine($"Загальна кількість замовлень у репозиторії: {orders.Count}");
Console.WriteLine();

var activeDeliveries = orders
    .Where(o => o.IsStarted && !o.IsCompleted && !o.IsCancelled)
    .ToList();

Console.WriteLine($"1. Активні доставки ({activeDeliveries.Count}):");
foreach (var order in activeDeliveries)
{
    Console.WriteLine($"   - Замовлення #{order.Id}: клієнт {order.Customer.Name}, кур'єр {order.Courier?.Name}, вага {order.GetTotalWeight():F1} кг");
}
Console.WriteLine();

var top5HeaviestOrders = orders
    .OrderByDescending(o => o.GetTotalWeight())
    .Take(5)
    .Select(o => new
    {
        o.Id,
        CustomerName = o.Customer.Name,
        TotalWeight = o.GetTotalWeight(),
        Cost = o.GetDeliveryCost()
    })
    .ToList();

Console.WriteLine("2. Топ-5 найважчих замовлень:");
foreach (var item in top5HeaviestOrders)
{
    Console.WriteLine($"   - Замовлення #{item.Id} ({item.CustomerName}): {item.TotalWeight:F1} кг, вартість {item.Cost:F2} грн");
}
Console.WriteLine();

double totalParcelsWeight = orders
    .SelectMany(o => o.Parcels)
    .Sum(p => p.Weight);

Console.WriteLine($"3. Загальна вага всіх посилок: {totalParcelsWeight:F2} кг");
Console.WriteLine();

decimal averageDeliveryCost = orders
    .Average(o => o.GetDeliveryCost());

Console.WriteLine($"4. Середня вартість доставки: {averageDeliveryCost:F2} грн");
Console.WriteLine();

var deliveriesPerCourier = orders
    .Where(o => o.Courier is not null)
    .GroupBy(o => o.Courier!)
    .Select(g => new
    {
        CourierName = g.Key.Name,
        DeliveriesCount = g.Count()
    })
    .OrderByDescending(x => x.DeliveriesCount)
    .ToList();

Console.WriteLine("5. Кількість доставок для кожного кур'єра:");
foreach (var item in deliveriesPerCourier)
{
    Console.WriteLine($"   - {item.CourierName}: {item.DeliveriesCount}");
}
Console.WriteLine();

var allParcels = orders
    .SelectMany(o => o.Parcels)
    .ToList();

Console.WriteLine($"6. Усі посилки через SelectMany (всього {allParcels.Count} шт.):");
Console.WriteLine($"   Перші 5: {string.Join(", ", allParcels.Take(5))}");
Console.WriteLine();

var top3CouriersByCompleted = orders
    .Where(o => o.IsCompleted && o.Courier is not null)
    .GroupBy(o => o.Courier!)
    .Select(g => new
    {
        CourierId = g.Key.Id,
        CourierName = g.Key.Name,
        CompletedCount = g.Count()
    })
    .OrderByDescending(x => x.CompletedCount)
    .ThenBy(x => x.CourierName)
    .Take(3)
    .ToList();

Console.WriteLine("7. Топ-3 кур'єрів за кількістю завершених доставок:");
foreach (var item in top3CouriersByCompleted)
{
    Console.WriteLine($"   - {item.CourierName} (ID: {item.CourierId}): {item.CompletedCount} завершених");
}
Console.WriteLine();

var frequentCustomers = orders
    .GroupBy(o => o.Customer)
    .Where(g => g.Count() > 3)
    .Select(g => new
    {
        CustomerName = g.Key.Name,
        OrdersCount = g.Count()
    })
    .ToList();

Console.WriteLine("8. Клієнти з більше ніж 3 доставками:");
foreach (var item in frequentCustomers)
{
    Console.WriteLine($"   - {item.CustomerName}: {item.OrdersCount} замовлень");
}
Console.WriteLine();

bool hasHeavyParcelOver20Kg = orders
    .SelectMany(o => o.Parcels)
    .Any(p => p.Weight > 20.0);

Console.WriteLine($"9. Чи є посилка вагою понад 20 кг (Any): {(hasHeavyParcelOver20Kg ? "Так" : "Ні")}");
Console.WriteLine();

Dictionary<int, int> completedDeliveriesByCourierId = orders
    .Where(o => o.IsCompleted && o.Courier is not null)
    .GroupBy(o => o.Courier!.Id)
    .ToDictionary(g => g.Key, g => g.Count());

Console.WriteLine("10. Словник (CourierId -> CompletedDeliveriesCount):");
foreach (var kvp in completedDeliveriesByCourierId.OrderBy(k => k.Key))
{
    Console.WriteLine($"   - CourierId = {kvp.Key} -> CompletedDeliveriesCount = {kvp.Value}");
}