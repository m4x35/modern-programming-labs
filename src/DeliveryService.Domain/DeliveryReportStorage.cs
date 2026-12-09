using System.Text.Json;

namespace DeliveryService.Domain;

public class DeliveryReportStorage
{
    private readonly JsonSerializerOptions _options;

    public DeliveryReportStorage(bool writeIndented = true)
    {
        _options = new JsonSerializerOptions
        {
            WriteIndented = writeIndented,
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };
    }

    public async Task SaveReportsAsync(string filePath, IEnumerable<DeliveryReport> reports)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        ArgumentNullException.ThrowIfNull(reports);

        string? directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        string json = JsonSerializer.Serialize(reports, _options);
        await File.WriteAllTextAsync(filePath, json);
    }

    public async Task<IReadOnlyList<DeliveryReport>> LoadReportsAsync(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"Файл звіту не знайдено за шляхом: {filePath}", filePath);
        }

        string json = await File.ReadAllTextAsync(filePath);
        var reports = JsonSerializer.Deserialize<List<DeliveryReport>>(json, _options);

        return reports ?? throw new JsonException("JSON-файл порожній або не містить коректного списку звітів.");
    }
}
