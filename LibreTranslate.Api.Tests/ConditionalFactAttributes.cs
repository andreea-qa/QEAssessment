namespace LibreTranslate.Api.Tests;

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

public sealed class ValidCredentialsTheoryAttribute : TheoryAttribute
{
    public ValidCredentialsTheoryAttribute()
    {
        Skip = ValidCredentialsFactAttribute.MissingKeyReason();
    }
}

/// <summary>Runs only on environments that enforce a rate limit (requests per minute).</summary>
public sealed class RateLimitEnforcedFactAttribute : FactAttribute
{
    public RateLimitEnforcedFactAttribute()
    {
        Skip = TestSettings.RateLimit is null
            ? $"Environment '{TestSettings.EnvironmentName}' has no rate limit."
            : ValidCredentialsFactAttribute.MissingKeyReason();
    }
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
