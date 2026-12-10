using System.Text.Json;

namespace LibreTranslate.Api.Tests;

public sealed class TranslateEndpointTests : IDisposable
{
    private readonly TranslateApiClient _client = new();

    public void Dispose() => _client.Dispose();

    [ApiKeyEnforcedFact]
    public async Task Translate_WithoutApiKey_IsRejected()
    {
        var response = await _client.TranslateAsync("Hello!", apiKey: null);

        AssertClientErrorWithJsonError(response);
    }

    [ApiKeyEnforcedFact]
    public async Task Translate_WithInvalidApiKey_IsRejected()
    {
        var response = await _client.TranslateAsync("Hello!", apiKey: $"invalid-{Guid.NewGuid():N}");

        AssertClientErrorWithJsonError(response);
    }

    [ValidCredentialsFact]
    public async Task Translate_WithValidApiKeyAndPayload_ReturnsTranslatedText()
    {
        var response = await _client.TranslateAsync("Hello!", TestSettings.ApiKey);

        Assert.Equal(200, response.StatusCode);
        using var json = response.Json;
        Assert.Equal(JsonValueKind.Object, json.RootElement.ValueKind);
        Assert.True(json.RootElement.TryGetProperty("translatedText", out var translated), "Missing 'translatedText'.");
        Assert.Equal(JsonValueKind.String, translated.ValueKind);
        Assert.False(string.IsNullOrWhiteSpace(translated.GetString()), "'translatedText' is empty.");
    }

    [CharLimitEnforcedFact]
    public async Task Translate_PayloadOverCharLimit_IsRejected()
    {
        var text = new string('a', TestSettings.CharLimit!.Value + 1);

        var response = await _client.TranslateAsync(text, TestSettings.ApiKey);

        AssertClientErrorWithJsonError(response);
    }

    private static void AssertClientErrorWithJsonError(ApiResponse response)
    {
        Assert.InRange(response.StatusCode, 400, 499);
        Assert.Contains("json", response.Message.Content.Headers.ContentType?.MediaType, StringComparison.OrdinalIgnoreCase);

        using var json = response.Json;
        Assert.Equal(JsonValueKind.Object, json.RootElement.ValueKind);
        Assert.True(json.RootElement.TryGetProperty("error", out var error), "Missing 'error' field.");
        Assert.Equal(JsonValueKind.String, error.ValueKind);
        Assert.False(string.IsNullOrWhiteSpace(error.GetString()), "'error' is empty.");
    }
}
