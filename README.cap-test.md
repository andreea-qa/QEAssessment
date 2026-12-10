# QEAssessment

<!-- TEST-RUNS:START -->
## Test run history

### 2026-12-10 11:50 - `local` - PASSED

Total: 6, Passed: 4, Failed: 0, Skipped: 2, Duration: 9.4s

| Test | Result | Duration | Notes |
|---|---|---|---|
| `TranslateEndpointTests.Translate_WithInvalidFields_IsRejected(text: "", source: "en", target: "es")` | Passed | 2.2s |  |
| `TranslateEndpointTests.Translate_WithMissingQ_IsRejected` | Passed | 2.0s |  |
| `TranslateEndpointTests.Translate_PayloadOverCharLimit_IsRejected` | Skipped | 0.0s | Environment 'local' has no character limit. |
| `TranslateEndpointTests.Translate_WithValidPayload_ReturnsTranslatedText` | Passed | 2.0s |  |
| `RateLimitTests.Translate_ExceedingRateLimit_Returns429AfterSuccessfulRequests` | Skipped | 0.0s | Environment 'local' has no rate limit. |
| `TranslateEndpointTests.Translate_WithInvalidFields_IsRejected(text: "Hello!", source: "en", target: "zz")` | Passed | 2.1s |  |

### 2026-12-10 11:50 - `local` - PASSED

Total: 6, Passed: 4, Failed: 0, Skipped: 2, Duration: 9.7s

| Test | Result | Duration | Notes |
|---|---|---|---|
| `RateLimitTests.Translate_ExceedingRateLimit_Returns429AfterSuccessfulRequests` | Skipped | 0.0s | Environment 'local' has no rate limit. |
| `TranslateEndpointTests.Translate_PayloadOverCharLimit_IsRejected` | Skipped | 0.0s | Environment 'local' has no character limit. |
| `TranslateEndpointTests.Translate_WithValidPayload_ReturnsTranslatedText` | Passed | 2.1s |  |
| `TranslateEndpointTests.Translate_WithMissingQ_IsRejected` | Passed | 2.1s |  |
| `TranslateEndpointTests.Translate_WithInvalidFields_IsRejected(text: "Hello!", source: "en", target: "zz")` | Passed | 2.1s |  |
| `TranslateEndpointTests.Translate_WithInvalidFields_IsRejected(text: "", source: "en", target: "es")` | Passed | 2.2s |  |
<!-- TEST-RUNS:END -->


xUnit (net10.0) black-box tests for the LibreTranslate `POST /translate` endpoint, based on
<https://docs.libretranslate.com/guides/api_usage/>.

## Configuration

Environments are defined in [`LibreTranslate.Api.Tests/testsettings.json`](LibreTranslate.Api.Tests/testsettings.json):

| Setting | Meaning |
|---|---|
| `BaseUrl` | Server URL |
| `ApiKeyRequired` | Server rejects requests without a valid API key |
| `ApiKey` | Optional key (prefer the env var below) |
| `CharLimit` | Max characters per request; `null` = no limit |
| `RateLimit` | Max requests per minute; `null` = no limit |

Environment variables:

- `TEST_ENVIRONMENT` selects the environment (default: `local`).
- `LIBRETRANSLATE_API_KEY` supplies the API key and overrides the file.

## Running

```powershell
dotnet test LibreTranslate.Api.Tests                                  # local
$env:TEST_ENVIRONMENT = "public"; $env:LIBRETRANSLATE_API_KEY = "<key>"
dotnet test LibreTranslate.Api.Tests                                  # public
```

Tests that don't apply to an environment (or lack a required key) are skipped with a reason.

## Earlier manual results (before automated history)

### local (`http://localhost:5000/`)

Total: 6, Passed: 4, Failed: 0, Skipped: 2.

| Test | Result | Notes |
|---|---|---|
| `Translate_WithValidPayload_ReturnsTranslatedText` | Passed | 200, `translatedText` is a non-empty string |
| `Translate_WithInvalidFields_IsRejected` (unsupported target `zz`) | Passed | 400, JSON `error` |
| `Translate_WithInvalidFields_IsRejected` (empty `q`) | Passed | 400, JSON `error` |
| `Translate_WithMissingQ_IsRejected` | Passed | 400, JSON `error` |
| `Translate_PayloadOverCharLimit_IsRejected` | Skipped | Local server has no character limit (`charLimit: -1`) |
| `Translate_ExceedingRateLimit_Returns429AfterSuccessfulRequests` | Skipped | Local server has no rate limit |

### local-limited (`http://localhost:5001/`)

Total: 6, Passed: 6, Failed: 0, Skipped: 0. Same tests as above, including the char-limit and rate-limit tests,
run against a second instance started with:

```powershell
libretranslate --port 5001 --load-only en,es --req-limit 10 --char-limit 5000
```

## Rate-limit test notes

- Tests run sequentially and the rate-limit collection is ordered last, so exhausting the quota can't fail other tests.
- The test first waits (up to 70s) for the quota window to reset, then sends requests until it sees a 429, and asserts
  every earlier response was 200.
- The quota is per client and per minute, so re-running the suite within a minute of a previous run can make the
  other tests receive 429. Wait a minute between runs against a rate-limited server.
