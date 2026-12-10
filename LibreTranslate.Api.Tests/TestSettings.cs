using System.Text.Json;

namespace LibreTranslate.Api.Tests;

public sealed class EnvironmentSettings
{
    public required Uri BaseUrl { get; init; }

    /// <summary>Whether the server rejects requests without a valid API key.</summary>
    public bool ApiKeyRequired { get; init; }

    public string? ApiKey { get; init; }

    /// <summary>Max characters per request; null means the server enforces no limit.</summary>
    public int? CharLimit { get; init; }

    /// <summary>Max requests per minute; null means the server enforces no rate limit.</summary>
    public int? RateLimit { get; init; }
}

public sealed class TestSettingsFile
{
    public string DefaultEnvironment { get; init; } = "local";

    public Dictionary<string, EnvironmentSettings> Environments { get; init; } = new(StringComparer.OrdinalIgnoreCase);
}

/// <summary>
/// Settings for the environment under test. Environments are defined in testsettings.json and selected with the
/// TEST_ENVIRONMENT variable (falls back to "DefaultEnvironment"). LIBRETRANSLATE_API_KEY overrides the file's
/// ApiKey so secrets stay out of source control.
/// </summary>
public static class TestSettings
{
    public const string EnvironmentVariable = "TEST_ENVIRONMENT";
    public const string ApiKeyVariable = "LIBRETRANSLATE_API_KEY";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
    };

    private static readonly (string Name, EnvironmentSettings Settings) Selected = Load();

    public static string EnvironmentName => Selected.Name;

    public static Uri BaseUrl => Selected.Settings.BaseUrl;

    public static bool ApiKeyRequired => Selected.Settings.ApiKeyRequired;

    public static int? CharLimit => Selected.Settings.CharLimit;

    public static int? RateLimit => Selected.Settings.RateLimit;

    public static string? ApiKey { get; } =
        Environment.GetEnvironmentVariable(ApiKeyVariable) is { Length: > 0 } key
            ? key
            : Selected.Settings.ApiKey is { Length: > 0 } fileKey ? fileKey : null;

    private static (string, EnvironmentSettings) Load()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "testsettings.json");
        var file = JsonSerializer.Deserialize<TestSettingsFile>(File.ReadAllText(path), JsonOptions)
                   ?? throw new InvalidOperationException($"{path} is empty.");

        var name = Environment.GetEnvironmentVariable(EnvironmentVariable) is { Length: > 0 } selected
            ? selected
            : file.DefaultEnvironment;

        if (!file.Environments.TryGetValue(name, out var settings))
        {
            throw new InvalidOperationException(
                $"Environment '{name}' not found in testsettings.json. " +
                $"Available: {string.Join(", ", file.Environments.Keys)}.");
        }

        return (name, settings);
    }
}
