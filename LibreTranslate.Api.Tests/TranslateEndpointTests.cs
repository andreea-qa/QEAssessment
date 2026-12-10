using System.Text.Json;

namespace LibreTranslate.Api.Tests;

public sealed class TranslateEndpointTests : IDisposable
{
    private readonly TranslateApiClient _client = new();

    public void Dispose() => _client.Dispose();

    [ValidCredentialsFact]
    public async Task Translate_WithValidPayload_ReturnsTranslatedText()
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

        ApiAssert.ClientErrorWithJsonError(response);
    }

    [ValidCredentialsTheory]
    [InlineData("Hello!", "en", "zz")] // unsupported target language
    [InlineData("", "en", "es")]       // empty q
    public async Task Translate_WithInvalidFields_IsRejected(string text, string source, string target)
    {
        var response = await _client.TranslateAsync(text, TestSettings.ApiKey, source, target);

        ApiAssert.ClientErrorWithJsonError(response);
    }

    [ValidCredentialsFact]
    public async Task Translate_WithMissingQ_IsRejected()
    {
        var payload = new Dictionary<string, object> { ["source"] = "en", ["target"] = "es" };
        if (TestSettings.ApiKey is not null)
        {
            payload["api_key"] = TestSettings.ApiKey;
        }

        var response = await _client.PostAsync(payload);

        ApiAssert.ClientErrorWithJsonError(response);
    }
}
