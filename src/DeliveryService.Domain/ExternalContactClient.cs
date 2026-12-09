using System.Net.Http.Json;

namespace DeliveryService.Domain;

public class ExternalContactClient
{
    private readonly HttpClient _httpClient;

    public ExternalContactClient(HttpClient httpClient)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
    }

    public async Task<ExternalUser?> GetUserAsync(int id, CancellationToken token)
    {
        return await _httpClient.GetFromJsonAsync<ExternalUser>($"users/{id}", token);
    }

    public async Task<IReadOnlyList<ExternalUser>> GetUsersAsync(IEnumerable<int> ids, CancellationToken token)
    {
        var tasks = ids.Select(id => GetUserAsync(id, token));
        ExternalUser?[] results = await Task.WhenAll(tasks);

        return results.Where(u => u is not null).Cast<ExternalUser>().ToList();
    }
}
