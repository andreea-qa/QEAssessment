using System.Text.Json;

namespace LibreTranslate.Api.Tests;

public static class ApiAssert
{
    /// <summary>Asserts a 4xx status and a JSON body with a non-empty string "error" field.</summary>
    public static void ClientErrorWithJsonError(ApiResponse response)
    {
        Assert.InRange(response.StatusCode, 400, 499);
        JsonError(response);
    }

    public static void JsonError(ApiResponse response)
    {
        Assert.Contains("json", response.Message.Content.Headers.ContentType?.MediaType, StringComparison.OrdinalIgnoreCase);

        using var json = response.Json;
        Assert.Equal(JsonValueKind.Object, json.RootElement.ValueKind);
        Assert.True(json.RootElement.TryGetProperty("error", out var error), "Missing 'error' field.");
        Assert.Equal(JsonValueKind.String, error.ValueKind);
        Assert.False(string.IsNullOrWhiteSpace(error.GetString()), "'error' is empty.");
    }
}
