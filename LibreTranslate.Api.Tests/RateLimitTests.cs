namespace LibreTranslate.Api.Tests;

[Collection(CollectionName)]
public sealed class RateLimitTests : IDisposable
{
    public const string CollectionName = "RateLimit";

    private static readonly TimeSpan WindowResetTimeout = TimeSpan.FromSeconds(70);

    private readonly TranslateApiClient _client = new();

    public void Dispose() => _client.Dispose();

    [RateLimitEnforcedFact]
    public async Task Translate_ExceedingRateLimit_Returns429AfterSuccessfulRequests()
    {
        var limit = TestSettings.RateLimit!.Value;
        var statusCodes = new List<int>();
        var windowDeadline = DateTime.UtcNow + WindowResetTimeout;

        ApiResponse? limited = null;
        while (statusCodes.Count < limit + 1)
        {
            var response = await _client.TranslateAsync("Hello!", TestSettings.ApiKey);

            if (response.StatusCode == 429)
            {
                // Quota already spent by earlier tests: wait for the window to reset and start the burst again.
                if (statusCodes.Count == 0 && DateTime.UtcNow < windowDeadline)
                {
                    await Task.Delay(TimeSpan.FromSeconds(5));
                    continue;
                }

                limited = response;
                statusCodes.Add(429);
                break;
            }

            statusCodes.Add(response.StatusCode);
        }

        Assert.True(limited is not null, $"No 429 after {limit + 1} requests. Status codes: {string.Join(", ", statusCodes)}.");

        var beforeLimit = statusCodes.SkipLast(1).ToList();
        Assert.NotEmpty(beforeLimit);
        Assert.All(beforeLimit, code => Assert.Equal(200, code));
        ApiAssert.JsonError(limited);
    }
}
