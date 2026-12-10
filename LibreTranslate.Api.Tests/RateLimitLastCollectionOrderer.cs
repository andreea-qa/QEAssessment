using Xunit.Abstractions;
using Xunit.Sdk;

[assembly: CollectionBehavior(DisableTestParallelization = true)]
[assembly: TestCollectionOrderer(
    "LibreTranslate.Api.Tests.RateLimitLastCollectionOrderer",
    "LibreTranslate.Api.Tests")]

namespace LibreTranslate.Api.Tests;

/// <summary>Runs the rate-limit collection last so exhausting the quota can't fail other tests.</summary>
public sealed class RateLimitLastCollectionOrderer : ITestCollectionOrderer
{
    public IEnumerable<ITestCollection> OrderTestCollections(IEnumerable<ITestCollection> testCollections) =>
        testCollections.OrderBy(c => c.DisplayName.Contains(RateLimitTests.CollectionName) ? 1 : 0);
}
