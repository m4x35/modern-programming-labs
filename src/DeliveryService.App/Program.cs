using System.Diagnostics;
using System.Net.Http.Json;
using System.Text.Json;
using DeliveryService.Domain;
using Microsoft.Extensions.Configuration;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("Modern Programming Course");
Console.WriteLine("Student: Кулик Максим | Group: 401-ТК | Variant: 5 | .NET: 10");
Console.WriteLine(new string('=', 70));

// 1. Зчитування конфігурації з appsettings.json
string configFile = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
var config = new ConfigurationBuilder()
    .AddJsonFile(configFile, optional: false)
    .Build();

string baseUrl = config["ExternalApi:BaseUrl"]
    ?? throw new InvalidOperationException("ExternalApi:BaseUrl is not configured.");

Console.WriteLine($"ExternalApi:BaseUrl = {baseUrl}\n");

// 2. Один спільний екземпляр HttpClient для всіх запитів
using var httpClient = new HttpClient
{
    BaseAddress = new Uri(baseUrl)
};
var contactClient = new ExternalContactClient(httpClient);
int[] contactIds = [1, 2, 3];

// 3. Одночасне завантаження 3 контактів через Task.WhenAll з CancellationToken (Варіант 5)
Console.WriteLine("--- 1. Завантаження контактів потенційних замовників доставки (Task.WhenAll) ---");
Console.WriteLine("Loading external contacts...");

using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(10));
try
{
    var parallelStopwatch = Stopwatch.StartNew();
    IReadOnlyList<ExternalUser> contacts = await contactClient.GetUsersAsync(contactIds, cts.Token);
    parallelStopwatch.Stop();

    Console.WriteLine($"Received: {contacts.Count} (час виконання Task.WhenAll: {parallelStopwatch.ElapsedMilliseconds} мс)");
    foreach (var user in contacts)
    {
        Console.WriteLine($"   {user.Id} | {user.Name,-20} | {user.Email}");
    }
    Console.WriteLine("Примітка (Варіант 5): контакти завантажено лише як зовнішній довідник; об'єкти DeliveryOrder не створюються.\n");
}
catch (OperationCanceledException)
{
    Console.WriteLine("[Помилка] Час очікування запиту вичерпано або операцію скасовано.\n");
}
catch (HttpRequestException ex)
{
    Console.WriteLine($"[Помилка HTTP] Не вдалося отримати контакти: {ex.Message}\n");
}
catch (JsonException ex)
{
    Console.WriteLine($"[Помилка JSON] Некоректний формат відповіді: {ex.Message}\n");
}
// 4. Додаткове завдання: порівняння 3 послідовних запитів і 3 одночасних через Task.WhenAll
Console.WriteLine("--- 2. Порівняння часу: послідовні запити vs Task.WhenAll ---");
using var benchmarkCts = new CancellationTokenSource(TimeSpan.FromSeconds(15));
try
{
    var swSequential = Stopwatch.StartNew();
    var seqList = new List<ExternalUser>();
    foreach (int id in contactIds)
    {
        var user = await contactClient.GetUserAsync(id, benchmarkCts.Token);
        if (user is not null) seqList.Add(user);
    }
    swSequential.Stop();

    var swConcurrent = Stopwatch.StartNew();
    var concList = await contactClient.GetUsersAsync(contactIds, benchmarkCts.Token);
    swConcurrent.Stop();

    Console.WriteLine($"   • Послідовно (3 запити по черзі): {swSequential.ElapsedMilliseconds} мс (отримано: {seqList.Count})");
    Console.WriteLine($"   • Одночасно (Task.WhenAll):       {swConcurrent.ElapsedMilliseconds} мс (отримано: {concList.Count})");
    Console.WriteLine("   Пояснення: Task.WhenAll відправляє всі 3 HTTP-запити одночасно без очікування попереднього,");
    Console.WriteLine("   проте точний час залежить від мережевої затримки, кешування з'єднання (HTTP/2) та навантаження сервера.\n");
}
catch (Exception ex) when (ex is OperationCanceledException or HttpRequestException or JsonException)
{
    Console.WriteLine($"Помилка під час вимірювання: {ex.Message}\n");
}

// 5. Демонстрація обробки мережевої помилки та скасування (CancellationToken)
Console.WriteLine("--- 3. Перевірка обробки помилок HTTP та скасування ---");

using var invalidClient = new HttpClient { BaseAddress = new Uri("https://invalid.domain.local/") };
var brokenContactClient = new ExternalContactClient(invalidClient);
try
{
    await brokenContactClient.GetUserAsync(1, CancellationToken.None);
}
catch (HttpRequestException ex)
{
    Console.WriteLine($"[Перехоплено HttpRequestException] Помилка з'єднання із сервером: {ex.Message}");
}

using var immediateCancelCts = new CancellationTokenSource();
immediateCancelCts.Cancel();
try
{
    await contactClient.GetUserAsync(1, immediateCancelCts.Token);
}
catch (OperationCanceledException)
{
    Console.WriteLine("[Перехоплено OperationCanceledException] HTTP-запит коректно скасовано через CancellationToken.");
}
