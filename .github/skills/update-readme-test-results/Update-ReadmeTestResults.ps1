[CmdletBinding()]
param(
    [string]$Environment = $(if ($env:TEST_ENVIRONMENT) { $env:TEST_ENVIRONMENT } else { 'local' }),
    [int]$MaxRuns = 20,
    [string]$Project = 'LibreTranslate.Api.Tests',
    [string]$ReadmePath = 'README.md'
)

$ErrorActionPreference = 'Stop'
$startMarker = '<!-- TEST-RUNS:START -->'
$endMarker = '<!-- TEST-RUNS:END -->'
$utf8 = New-Object System.Text.UTF8Encoding($false)

$resultsDir = Join-Path ([System.IO.Path]::GetTempPath()) ("trx-" + [guid]::NewGuid().ToString('N'))
$env:TEST_ENVIRONMENT = $Environment

& dotnet test $Project --logger "trx;LogFileName=results.trx" --results-directory $resultsDir
$exitCode = $LASTEXITCODE

$trxPath = Join-Path $resultsDir 'results.trx'
if (-not (Test-Path $trxPath)) {
    Write-Error "No TRX file produced (dotnet test exit code $exitCode); README not updated."
    exit $(if ($exitCode) { $exitCode } else { 1 })
}

[xml]$trx = Get-Content -Raw -Path $trxPath
$ns = New-Object System.Xml.XmlNamespaceManager($trx.NameTable)
$ns.AddNamespace('t', 'http://microsoft.com/schemas/VisualStudio/TeamTest/2010')

$counters = $trx.SelectSingleNode('//t:ResultSummary/t:Counters', $ns)
$total = [int]$counters.total
$passed = [int]$counters.passed
$failed = [int]$counters.failed
$skipped = $total - $passed - $failed

$times = $trx.SelectSingleNode('//t:Times', $ns)
$duration = ([datetimeoffset]$times.finish - [datetimeoffset]$times.start).TotalSeconds

$rows = foreach ($r in $trx.SelectNodes('//t:UnitTestResult', $ns)) {
    $outcome = switch ($r.outcome) { 'Passed' { 'Passed' } 'Failed' { 'Failed' } default { 'Skipped' } }
    $name = ($r.testName -replace '^LibreTranslate\.Api\.Tests\.', '')
    $note = ''
    $message = $r.SelectSingleNode('t:Output/t:ErrorInfo/t:Message', $ns)
    if ($message) {
        $note = (($message.InnerText -split "`r?`n") | Select-Object -First 2) -join ' '
        $note = $note.Trim() -replace '\|', '\|'
        if ($note.Length -gt 160) { $note = $note.Substring(0, 157) + '...' }
    }
    $testDuration = [timespan]::Parse($r.duration).TotalSeconds
    '| `{0}` | {1} | {2:N1}s | {3} |' -f ($name -replace '\|', '\|'), $outcome, $testDuration, $note
}

$status = if ($failed -gt 0) { 'FAILED' } else { 'PASSED' }
$stamp = Get-Date -Format 'yyyy-MM-dd HH:mm'
$entry = @(
    ('### {0} - `{1}` - {2}' -f $stamp, $Environment, $status)
    ''
    ('Total: {0}, Passed: {1}, Failed: {2}, Skipped: {3}, Duration: {4:N1}s' -f $total, $passed, $failed, $skipped, $duration)
    ''
    '| Test | Result | Duration | Notes |'
    '|---|---|---|---|'
    $rows
) -join "`n"

$readmeFull = Join-Path (Get-Location) $ReadmePath
$readme = if (Test-Path $readmeFull) { [System.IO.File]::ReadAllText($readmeFull, $utf8) } else { "# README`n" }
$readme = $readme -replace "`r`n", "`n"

$previous = @()
$pattern = '(?s)' + [regex]::Escape($startMarker) + '(.*?)' + [regex]::Escape($endMarker)
$match = [regex]::Match($readme, $pattern)
if ($match.Success) {
    $body = $match.Groups[1].Value -replace '(?s)^\s*## Test run history\s*', ''
    $previous = [regex]::Split($body, '(?m)^(?=### )') | Where-Object { $_.Trim() } | ForEach-Object { $_.Trim() }
}

$runs = @(@($entry) + @($previous) | Select-Object -First $MaxRuns)
$block = $startMarker + "`n## Test run history`n`n" + ($runs -join "`n`n") + "`n" + $endMarker

if ($match.Success) {
    $readme = $readme.Remove($match.Index, $match.Length).Insert($match.Index, $block)
} else {
    $heading = [regex]::Match($readme, '(?m)^# .*$')
    $insertAt = if ($heading.Success) { $heading.Index + $heading.Length } else { 0 }
    $readme = $readme.Insert($insertAt, "`n`n" + $block + "`n")
}

[System.IO.File]::WriteAllText($readmeFull, $readme, $utf8)
Remove-Item -Recurse -Force $resultsDir

Write-Host ("README updated: {0} - total {1}, passed {2}, failed {3}, skipped {4} ({5} run(s) kept)" -f $status, $total, $passed, $failed, $skipped, $runs.Count)
exit $exitCode
