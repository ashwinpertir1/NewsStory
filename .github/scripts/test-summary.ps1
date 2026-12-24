$ErrorActionPreference = 'Stop'

$results = @(
    Get-ChildItem -Path 'TestResults' -Filter '*.trx' -Recurse -File `
        -ErrorAction SilentlyContinue
)

$summary = @(
    '## Backend test results'
    ''
)

if ($results.Count -eq 0) {
    $summary += 'No TRX test results were generated.'
}
else {
    $total = 0
    $passed = 0
    $failed = 0
    $skipped = 0

    foreach ($file in $results) {
        [xml]$trx = Get-Content -LiteralPath $file.FullName -Raw

        $counters = $trx.TestRun.ResultSummary.Counters

        if ($null -eq $counters) {
            throw "Missing test counters in $($file.Name)"
        }

        $total += [int]$counters.total
        $passed += [int]$counters.passed
        $failed += [int]$counters.failed
        $skipped += [int]$counters.notExecuted
    }

    $summary += @(
        '| Total | Passed | Failed | Skipped |'
        '| ---: | ---: | ---: | ---: |'
        "| $total | $passed | $failed | $skipped |"
        ''
        "TRX files processed: $($results.Count)"
    )
}

if ($env:GITHUB_STEP_SUMMARY) {
    $summary | Add-Content -Path $env:GITHUB_STEP_SUMMARY -Encoding utf8
}

$summary