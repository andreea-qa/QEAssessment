---
name: update-readme-test-results
description: Run the LibreTranslate xUnit tests and record the results at the top of README.md, keeping only the last 20 runs. Use after every test run, or when asked to run the tests, refresh the README test results, or log a test run.
---

# Update README test results

Runs `LibreTranslate.Api.Tests` and prepends the run to the **Test run history** section at the top of
[README.md](../../../README.md). Older runs stay below it; only the 20 most recent are kept.

## Steps

1. From the repository root (the folder containing `README.md`), run the script. Pick the environment from
   `LibreTranslate.Api.Tests/testsettings.json` (default `local`):

   ```powershell
   powershell -File .github/skills/update-readme-test-results/Update-ReadmeTestResults.ps1 -Environment local
   ```

   Use `pwsh -File ...` if PowerShell 7 is installed. For environments needing a key, set
   `LIBRETRANSLATE_API_KEY` first. Never write the key into the README.

2. The script runs `dotnet test`, parses the TRX output, and rewrites the block between
   `<!-- TEST-RUNS:START -->` and `<!-- TEST-RUNS:END -->`. If the markers are missing it inserts the
   section right after the README's first `# ` heading.

3. Report the summary line (passed/failed/skipped) to the user. If tests failed, include the failing test
   names and messages. The script exits with the `dotnet test` exit code.

## Rules

- Newest run first; do not edit or reorder older entries by hand.
- Keep at most 20 entries (`-MaxRuns 20`); the script drops the oldest.
- Do not hand-edit the content between the markers except to fix the script's output.
- If the script cannot run (no `dotnet`, server down), do not add a fabricated entry. Tell the user why.
