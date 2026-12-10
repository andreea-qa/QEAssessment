namespace LibreTranslate.Api.Tests;

/// <summary>Runs only on environments that reject requests lacking a valid API key.</summary>
public sealed class ApiKeyEnforcedFactAttribute : FactAttribute
{
    public ApiKeyEnforcedFactAttribute()
    {
        if (!TestSettings.ApiKeyRequired)
        {
            Skip = $"Environment '{TestSettings.EnvironmentName}' does not enforce API keys.";
        }
    }
}

/// <summary>Runs only when a working API key is available (or none is needed for the environment).</summary>
public sealed class ValidCredentialsFactAttribute : FactAttribute
{
    public ValidCredentialsFactAttribute()
    {
        Skip = MissingKeyReason();
    }

    internal static string? MissingKeyReason() =>
        TestSettings.ApiKeyRequired && TestSettings.ApiKey is null
            ? $"Set the {TestSettings.ApiKeyVariable} environment variable to run this test."
            : null;
}

/// <summary>Runs only on environments that enforce a character limit.</summary>
public sealed class CharLimitEnforcedFactAttribute : FactAttribute
{
    public CharLimitEnforcedFactAttribute()
    {
        Skip = TestSettings.CharLimit is null
            ? $"Environment '{TestSettings.EnvironmentName}' has no character limit."
            : ValidCredentialsFactAttribute.MissingKeyReason();
    }
}
