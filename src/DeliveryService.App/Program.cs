using System.Text.Json;
using DeliveryService.Domain;
using Microsoft.Extensions.Configuration;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("Modern Programming Course");
Console.WriteLine("Student: Кулик Максим | Group: 401-ТК | Variant: 5 | .NET: 10");
Console.WriteLine(new string('=', 70));

string configFile = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
var config = new ConfigurationBuilder()
    .AddJsonFile(configFile, optional: false)
    .Build();

string relativePath = config["Storage:FilePath"]
    ?? throw new InvalidOperationException("Storage:FilePath is not configured.");

bool writeIndented = bool.TryParse(config["Storage:WriteIndented"], out bool parsedIndented) ? parsedIndented : true;
string reportFilePath = Path.Combine(AppContext.BaseDirectory, relativePath);

Console.WriteLine("--- 1. Конфігурація з appsettings.json ---");
Console.WriteLine($"Storage:FilePath      = {relativePath}");
Console.WriteLine($"Storage:WriteIndented = {writeIndented}");
Console.WriteLine($"Повний шлях до файлу  = {reportFilePath}\n");

var orders = CreateSampleOrders();
List<DeliveryReport> reportsToExport = orders.Select(DeliveryReport.FromOrder).ToList();
var storage = new DeliveryReportStorage(writeIndented);

await storage.SaveReportsAsync(reportFilePath, reportsToExport);
Console.WriteLine($"--- 2. Експорт звіту в JSON ({reportsToExport.Count} записів збережено) ---");
Console.WriteLine("Вміст збереженого JSON-файлу:");
Console.WriteLine(await File.ReadAllTextAsync(reportFilePath));
Console.WriteLine();
Console.WriteLine("--- 3. Імпорт звіту з JSON та аналіз ---");
try
{
    IReadOnlyList<DeliveryReport> restoredReports = await storage.LoadReportsAsync(reportFilePath);
    foreach (var r in restoredReports)
        Console.WriteLine($"   • Доставка #{r.DeliveryId,-3} | Клієнт: {r.CustomerName,-18} | Статус: {r.Status,-11} | Посилок: {r.ParcelsCount} | Вага: {r.TotalWeight,5:F1} кг | Вартість: {r.Cost,6:F2} грн");

    int completedCount = restoredReports.Count(r => r.Status == "Completed");
    Console.WriteLine($"\nПідсумок зі звіту -> Загалом записів: {restoredReports.Count} | Завершених доставок (Completed): {completedCount}\n");
}
catch (Exception ex) when (ex is FileNotFoundException or UnauthorizedAccessException or IOException or JsonException)
{
    Console.WriteLine($"Помилка читання звіту: {ex.Message}\n");
}

Console.WriteLine("--- 4. Перевірка обробки помилок файлів та JSON ---");
try { await storage.LoadReportsAsync(Path.Combine(AppContext.BaseDirectory, "data", "missing.json")); }
catch (FileNotFoundException ex) { Console.WriteLine($"[Перехоплено FileNotFoundException] {ex.Message}"); }

string brokenJsonPath = Path.Combine(AppContext.BaseDirectory, "data", "broken.json");
try
{
    await File.WriteAllTextAsync(brokenJsonPath, "{ invalid json: [1, 2, ");
    await storage.LoadReportsAsync(brokenJsonPath);
}
catch (JsonException ex) { Console.WriteLine($"[Перехоплено JsonException] Некоректний формат JSON: {ex.Message}"); }
finally { if (File.Exists(brokenJsonPath)) File.Delete(brokenJsonPath); }

static List<DeliveryOrder> CreateSampleOrders()
{
    var c1 = new Customer(1, "Кулик Максим", "+380663915108");
    var c2 = new Customer(2, "Олена Коваленко", "+380671112233");
    var c3 = new Customer(3, "Тарас Озьорний", "+380504445566");
    var c4 = new Customer(4, "Владік Панасенко", "+380937778899");
    var c5 = new Customer(5, "Жека Березняк", "+380639990011");
    var k1 = new Courier(1, "Владислав Бублій", "+380998788767");
    var k2 = new Courier(2, "Ігор Савченко", "+380971234567");

    var o1 = new DeliveryOrder(301, c1, new DeliveryAddress("Полтава", "Соборності", "15", "42"), new StandardDelivery());
    o1.AddParcel(new Parcel(1, "Ноутбук", 2.8)); o1.AddParcel(new Parcel(2, "Рюкзак", 1.2)); o1.AssignCourier(k1); o1.StartDelivery(); o1.CompleteDelivery();

    var o2 = new DeliveryOrder(302, c2, new DeliveryAddress("Київ", "Хрещатик", "22", "10"), new ExpressDelivery());
    o2.AddParcel(new Parcel(3, "Документи", 0.5)); o2.AssignCourier(k2); o2.StartDelivery(); o2.CompleteDelivery();

    var o3 = new DeliveryOrder(303, c3, new DeliveryAddress("Харків", "Сумська", "48"), new StandardDelivery());
    o3.AddParcel(new Parcel(4, "Монітор", 6.4)); o3.AssignCourier(k1); o3.StartDelivery();

    var o4 = new DeliveryOrder(304, c4, new DeliveryAddress("Львів", "Шевченка", "12", "5"), new ExpressDelivery());
    o4.AddParcel(new Parcel(5, "Смартфон", 0.4)); o4.AddParcel(new Parcel(6, "Чохол", 0.2));

    var o5 = new DeliveryOrder(305, c5, new DeliveryAddress("Дніпро", "Яворницького", "77"), new StandardDelivery());
    o5.AddParcel(new Parcel(7, "Кавоварка", 4.5)); o5.AssignCourier(k2); o5.StartDelivery(); o5.CompleteDelivery();

    var o6 = new DeliveryOrder(306, c1, new DeliveryAddress("Полтава", "Європейська", "31"), new StandardDelivery());
    o6.AddParcel(new Parcel(8, "Клавіатура", 1.1)); o6.Cancel();

    return [o1, o2, o3, o4, o5, o6];
}