using System.Globalization;
using DeliveryService.Domain;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("Modern Programming Course");
Console.WriteLine("Student: Кулик Максим | Group: 401-ТК | Variant: 5 | .NET: 10");
Console.WriteLine(new string('=', 70));

var customer = new Customer(1, "Кулик Максим", "+380663915108");
var address = new DeliveryAddress("Полтава", "Соборності", "15", "42");
var courier = new Courier(1, "Владислав Бублій", "+380998788767");

var order = new DeliveryOrder(201, customer, address, new StandardDelivery());

// Відстежуємо, чи спрацювала подія DeliveryCompleted
int deliveryCompletedEventCount = 0;
var deliveryManager = new DeliveryServiceManager();
deliveryManager.DeliveryCompleted += (_, _) => deliveryCompletedEventCount++;
Action<string> logger = msg => Console.WriteLine($"   [LOG {DateTime.Now:HH:mm:ss}] {msg}");

// --- 1. Введення даних з консолі через TryParse та коректна операція ---
Console.WriteLine("--- 1. Введення ваги посилки через double.TryParse (коректна операція) ---");
Console.Write("Введіть вагу першої посилки в кг (наприклад, 4.5 або натисніть Enter для 4.5): ");
string? weightInput = Console.ReadLine();

double parsedWeight;
if (string.IsNullOrWhiteSpace(weightInput))
{
    parsedWeight = 4.5;
    Console.WriteLine("Використано значення за замовчуванням: 4.5 кг");
}
else if (!double.TryParse(weightInput.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out parsedWeight))
{
    Console.WriteLine("Error: Invalid number format entered. Defaulting to 4.5 kg.");
    parsedWeight = 4.5;
}

try
{
    order.AddParcel(new Parcel(1, "Ноутбук та аксесуари", parsedWeight));
    order.AddParcel(new Parcel(2, "Документи", 0.5));
    Console.WriteLine($"Operation: AddParcel(weight = {parsedWeight} kg) + AddParcel(0.5 kg) -> Success!");
    Console.WriteLine($"Order status: {order.GetStatus()} | Parcels count: {order.Parcels.Count} | Total weight: {order.GetTotalWeight():F1} kg");
}
catch (Exception ex)
{
    Console.WriteLine($"Unexpected error: {ex.Message}");
}
Console.WriteLine();

// --- 2. Некоректна операція №1: Від'ємна вага посилки (ArgumentOutOfRangeException) ---
Console.WriteLine("--- 2. Некоректна операція №1: Від'ємна вага посилки ---");
Console.WriteLine("Operation: new Parcel(3, \"Тест\", -2.5)");
try
{
    var invalidParcel = new Parcel(3, "Тест", -2.5);
    order.AddParcel(invalidParcel);
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"Caught {ex.GetType().Name}: {ex.Message}");
}
Console.WriteLine($"State check -> Order status: {order.GetStatus()} | Parcels count: {order.Parcels.Count}");
Console.WriteLine();

// --- 3. Некоректна операція №2: Порожня адреса (ArgumentException) ---
Console.WriteLine("--- 3. Некоректна операція №2: Некоректна (порожня) адреса ---");
Console.WriteLine("Operation: new DeliveryAddress(\"   \", \"Соборності\", \"15\")");
try
{
    var invalidAddress = new DeliveryAddress("   ", "Соборності", "15");
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Caught {ex.GetType().Name}: {ex.Message}");
}
Console.WriteLine();

// --- 4. Некоректна операція №3: Порушення бізнес-правила макс. ваги (DomainRuleViolationException) ---
Console.WriteLine("--- 4. Некоректна операція №3: Перевищення ліміту ваги замовлення (> 50 кг) ---");
Console.WriteLine("Operation: order.AddParcel(new Parcel(4, \"Промисловий генератор\", 48.0))");
try
{
    order.AddParcel(new Parcel(4, "Промисловий генератор", 48.0));
}
catch (DomainRuleViolationException ex)
{
    Console.WriteLine($"Caught {ex.GetType().Name}: {ex.Message}");
}
Console.WriteLine($"State check -> Order status: {order.GetStatus()} | Parcels count: {order.Parcels.Count} | Total weight: {order.GetTotalWeight():F1} kg");
Console.WriteLine();

// --- 5. Некоректні операції зі станами замовлення (InvalidOperationException) ---
Console.WriteLine("--- 5. Некоректні операції зі станами замовлення (InvalidOperationException) ---");

// 5а. Спроба завершити доставку до її старту (подія DeliveryCompleted не повинна виникнути)
Console.WriteLine("Operation 5a: deliveryManager.CompleteDelivery(order) before StartDelivery()");
try
{
    deliveryManager.CompleteDelivery(order, logger);
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Caught {ex.GetType().Name}: {ex.Message}");
}
Console.WriteLine($"State check -> Order status: {order.GetStatus()} | DeliveryCompleted events fired: {deliveryCompletedEventCount}");
Console.WriteLine();

// Виконуємо коректний повний цикл: призначення кур'єра -> старт -> завершення
Console.WriteLine("--- 6. Коректне виконання доставки ---");
deliveryManager.AssignCourier(order, courier, logger);
deliveryManager.StartDelivery(order, logger);
deliveryManager.CompleteDelivery(order, logger);
Console.WriteLine($"State check -> Order status: {order.GetStatus()} | DeliveryCompleted events fired: {deliveryCompletedEventCount}");
Console.WriteLine();

// 5б. Спроба скасувати вже завершене замовлення
Console.WriteLine("--- 7. Некоректна операція №4: Скасування вже завершеної доставки ---");
Console.WriteLine("Operation: order.Cancel() on Completed order");
try
{
    order.Cancel();
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Caught {ex.GetType().Name}: {ex.Message}");
}
Console.WriteLine($"State check -> Order status: {order.GetStatus()} | Parcels count: {order.Parcels.Count}");
Console.WriteLine();

// 5в. Спроба призначити кур'єра скасованому замовленню
Console.WriteLine("--- 8. Некоректна операція №5: Призначення кур'єра скасованому замовленню ---");
var cancelledOrder = new DeliveryOrder(202, customer, address, new ExpressDelivery());
cancelledOrder.Cancel();
Console.WriteLine("Operation: cancelledOrder.AssignCourier(courier)");
try
{
    cancelledOrder.AssignCourier(courier);
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Caught {ex.GetType().Name}: {ex.Message}");
}
Console.WriteLine($"State check -> CancelledOrder status: {cancelledOrder.GetStatus()} | Courier is null: {cancelledOrder.Courier is null}");