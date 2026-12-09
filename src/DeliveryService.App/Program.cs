using DeliveryService.Domain;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("Modern Programming Course");
Console.WriteLine("Student: Кулик Максим | Group: 401-ТК | Variant: 5 | .NET: 10");
Console.WriteLine(new string('=', 70));

// 1. Composition Root: налаштування DI-контейнера та Logging
HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);
builder.Logging.ClearProviders();
builder.Logging.AddSimpleConsole(options =>
{
    options.SingleLine = true;
    options.TimestampFormat = "HH:mm:ss ";
});

// Реєстрація реалізації інтерфейсу ICustomerNotifier та прикладного сервісу
builder.Services.AddTransient<ICustomerNotifier, ConsoleCustomerNotifier>();
builder.Services.AddTransient<DeliveryApplicationService>();

using IHost host = builder.Build();
var deliveryAppService = host.Services.GetRequiredService<DeliveryApplicationService>();

// Підготовка тестових даних
var customer = new Customer(1, "Кулик Максим", "+380663915108");
var courier = new Courier(1, "Владислав Бублій", "+380998788767");

// 2. Успішний сценарій завершення доставки
Console.WriteLine("\n--- 1. Успішний сценарій (ConsoleCustomerNotifier + LogInformation) ---");
var activeOrder = new DeliveryOrder(501, customer, new DeliveryAddress("Полтава", "Соборності", "15", "42"), new StandardDelivery());
activeOrder.AddParcel(new Parcel(1, "Ноутбук", 2.8));
activeOrder.AssignCourier(courier);
activeOrder.StartDelivery();

deliveryAppService.CompleteDelivery(activeOrder);
Console.WriteLine($"Підсумковий статус замовлення #{activeOrder.Id}: {activeOrder.GetStatus()}");

// 3. Сценарій з помилкою: спроба завершити скасовану доставку (LogWarning + збереження стану)
Console.WriteLine("\n--- 2. Помилковий сценарій: завершення скасованого замовлення (LogWarning) ---");
var cancelledOrder = new DeliveryOrder(502, customer, new DeliveryAddress("Київ", "Хрещатик", "10", "5"), new ExpressDelivery());
cancelledOrder.AddParcel(new Parcel(2, "Документи", 0.4));
cancelledOrder.Cancel();

try
{
    deliveryAppService.CompleteDelivery(cancelledOrder);
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"[Перехоплено виняток у Program] {ex.Message}");
    Console.WriteLine($"Статус замовлення #{cancelledOrder.Id} залишився незмінним: {cancelledOrder.GetStatus()}");
}

// 4. Заміна реалізації ICustomerNotifier на InMemoryCustomerNotifier без змін у DeliveryApplicationService
Console.WriteLine("\n--- 3. Заміна реалізації на InMemoryCustomerNotifier (принципи DIP та OCP) ---");
var inMemoryNotifier = new InMemoryCustomerNotifier();
var logger = host.Services.GetRequiredService<ILogger<DeliveryApplicationService>>();
var serviceWithInMemory = new DeliveryApplicationService(inMemoryNotifier, logger);

var secondOrder = new DeliveryOrder(503, customer, new DeliveryAddress("Львів", "Шевченка", "24", "11"), new StandardDelivery());
secondOrder.AddParcel(new Parcel(3, "Монітор", 4.5));
secondOrder.AssignCourier(courier);
secondOrder.StartDelivery();

serviceWithInMemory.CompleteDelivery(secondOrder);
Console.WriteLine($"Кількість повідомлень у пам'яті (InMemoryCustomerNotifier): {inMemoryNotifier.SentMessages.Count}");
foreach (var msg in inMemoryNotifier.SentMessages)
{
    Console.WriteLine($"   • Збережено в колекції: {msg}");
}
