using DeliveryService.Domain;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("Modern Programming Course");
Console.WriteLine("Student: Кулик Максим | Group: 401-ТК | Variant: 5 | .NET: 10");
Console.WriteLine(new string('=', 70));

// 1. Action<string> logger — делегат логування з часовою міткою
Action<string> logger = message =>
    Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] {message}");

// 2. Func<DeliveryOrder, decimal> — гнучкі стратегії розрахунку вартості доставки через лямбди
Func<DeliveryOrder, decimal> standardPricing = order =>
    50m + (decimal)order.GetTotalWeight() * 10m;

Func<DeliveryOrder, decimal> expressHeavyPricing = order =>
{
    decimal baseCost = 100m + (decimal)order.GetTotalWeight() * 20m;
    return order.IsHeavy() ? baseCost + 75m : baseCost; // надбавка за великогабаритний вантаж > 20 кг
};

Func<DeliveryOrder, decimal> vipDiscountPricing = order =>
    standardPricing(order) * 0.85m; // знижка 15%

// 3. Predicate<DeliveryOrder> — перевірка, чи вага замовлення > 20 кг
Predicate<DeliveryOrder> isHeavyPredicate = order =>
    order.GetTotalWeight() > 20.0;

// Підготовка даних
var customer1 = new Customer(1, "Кулик Максим", "+380663915108");
var customer2 = new Customer(2, "Тарас Озьорний", "+380502223344");
var courier = new Courier(1, "Владислав Бублій", "+380998788767");

var order1 = new DeliveryOrder(
    101,
    customer1,
    new DeliveryAddress("Полтава", "Соборності", "15", "42"),
    new StandardDelivery());
order1.AddParcel(new Parcel(1, "Ноутбук", 2.5));
order1.AddParcel(new Parcel(2, "Монітор 27\"", 6.0));

var order2 = new DeliveryOrder(
    102,
    customer2,
    new DeliveryAddress("Кременчук", "Небесної Сотні", "21", null),
    new ExpressDelivery());
order2.AddParcel(new Parcel(3, "Інверторний генератор", 23.5));
order2.AddParcel(new Parcel(4, "Набір кабелів", 1.5));

// Демонстрація Func<DeliveryOrder, decimal>
Console.WriteLine("--- 1. Розрахунок вартості доставки через Func<DeliveryOrder, decimal> ---");
Console.WriteLine($"Замовлення #{order1.Id} ({order1.GetTotalWeight():F1} кг):");
Console.WriteLine($"   - Стандартний тариф: {standardPricing(order1):F2} грн");
Console.WriteLine($"   - Тариф зі знижкою 15%: {vipDiscountPricing(order1):F2} грн");
Console.WriteLine($"Замовлення #{order2.Id} ({order2.GetTotalWeight():F1} кг):");
Console.WriteLine($"   - Експрес + надбавка за вагу: {expressHeavyPricing(order2):F2} грн");
Console.WriteLine();

// Демонстрація Predicate<DeliveryOrder>
Console.WriteLine("--- 2. Перевірка ваги через Predicate<DeliveryOrder> (TotalWeight > 20) ---");
Console.WriteLine($"   - Замовлення #{order1.Id} важке? {isHeavyPredicate(order1)}");
Console.WriteLine($"   - Замовлення #{order2.Id} важке? {isHeavyPredicate(order2)}");
Console.WriteLine();

// 4. Демонстрація Events (Publisher + 2 Subscribers) та Action<string> у 3 доменних операціях
Console.WriteLine("--- 3. Життєвий цикл доставки, Action logger та подія DeliveryCompleted ---");
var deliveryManager = new DeliveryServiceManager();
var smsSubscriber = new CustomerNotificationService();
var auditSubscriber = new LoggingService();

// Підписка двох обробників на одну подію
deliveryManager.DeliveryCompleted += smsSubscriber.Handle;
deliveryManager.DeliveryCompleted += auditSubscriber.Handle;

// Три доменні операції з використанням Action<string> logger
deliveryManager.AssignCourier(order2, courier, logger);
deliveryManager.StartDelivery(order2, logger);
deliveryManager.CompleteDelivery(order2, logger);
Console.WriteLine();

// 5. Демонстрація Extension Methods та C# 14 Extension Block
Console.WriteLine("--- 4. Extension Methods та C# 14 Extension Block ---");
foreach (var ord in new[] { order1, order2 })
{
    Console.WriteLine($"   • {ord.GetSummary()}");
    Console.WriteLine($"     IsHeavy(): {ord.IsHeavy()} | HasAssignedCourier (C# 14): {ord.HasAssignedCourier} | Маршрут: {ord.GetRouteLabel()}");
}