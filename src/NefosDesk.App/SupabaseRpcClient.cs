using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace NefosDesk.App;

public sealed class SupabaseRpcClient
{
    private readonly HttpClient _http;

    public SupabaseRpcClient(string url, string anonKey)
    {
        _http = new HttpClient
        {
            BaseAddress = new Uri($"{url.TrimEnd('/')}/rest/v1/rpc/")
        };
        _http.DefaultRequestHeaders.Add("apikey", anonKey);
        _http.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", anonKey);
    }

    public async Task<T?> CallAsync<T>(string functionName, object payload)
    {
        using var res = await _http.PostAsJsonAsync(functionName, payload);
        var json = await res.Content.ReadAsStringAsync();

        if (!res.IsSuccessStatusCode)
            throw new HttpRequestException($"RPC {functionName} gagal ({(int)res.StatusCode}): {json}");

        return JsonSerializer.Deserialize<T>(json);
    }
}