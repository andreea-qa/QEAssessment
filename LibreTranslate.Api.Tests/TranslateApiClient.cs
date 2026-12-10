using System.Net.Http.Json;
using System.Text.Json;

namespace LibreTranslate.Api.Tests;

public sealed record ApiResponse(HttpResponseMessage Message, string Body)
{
    public int StatusCode => (int)Message.StatusCode;

    public JsonDocument Json => JsonDocument.Parse(Body);
}

/// <summary>Thin wrapper over POST /translate, as described in https://docs.libretranslate.com/guides/api_usage/.</summary>
public sealed class TranslateApiClient : IDisposable
{
    private readonly HttpClient _http = new() { BaseAddress = TestSettings.BaseUrl, Timeout = TimeSpan.FromSeconds(60) };

    public async Task<ApiResponse> TranslateAsync(
        string text,
        string? apiKey,
        string source = "en",
        string target = "es")
    {
        var payload = new Dictionary<string, object> { ["q"] = text, ["source"] = source, ["target"] = target };
        if (apiKey is not null)
        {
            payload["api_key"] = apiKey;
        }

        return await PostAsync(payload);
    }

    public async Task<ApiResponse> PostAsync(IDictionary<string, object> payload)
    {
        var message = await _http.PostAsJsonAsync("translate", payload);
        return new ApiResponse(message, await message.Content.ReadAsStringAsync());
    }

    public void Dispose() => _http.Dispose();
}
