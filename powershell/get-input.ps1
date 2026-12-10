<#
.SYNOPSIS
    Downloads your personal Advent of Code puzzle input into a day's folder.
.DESCRIPTION
    The session cookie is read from AOC_SESSION in the .env file in the repository root
    (git-ignored), or from an AOC_SESSION environment variable.
    An input that is already downloaded is not fetched again unless -Force is given,
    to keep traffic to adventofcode.com low.
.EXAMPLE
    ./powershell/get-input.ps1 -Day 1
#>
param(
    [Parameter(Mandatory)] [ValidateRange(1, 12)] [int] $Day,
    [switch] $Force
)

$ErrorActionPreference = 'Stop'
$year = 2026

# This script lives in powershell/, one level below the repository root.
$repoRoot = Split-Path $PSScriptRoot -Parent

$dayDir = Get-ChildItem (Join-Path $repoRoot 'src') -Directory -Filter ('Day{0:D2}-*' -f $Day) |
    Select-Object -First 1
if (-not $dayDir) {
    throw ("No project found for day {0}. Create src/Day{0:D2}-PuzzleTitle first (see CLAUDE.md)." -f $Day)
}

$inputPath = Join-Path $dayDir.FullName 'input.txt'
if (-not $Force -and (Test-Path $inputPath) -and (Get-Item $inputPath).Length -gt 0) {
    Write-Host "Input for day $Day is already downloaded. Use -Force to fetch it again."
    return
}

# Puzzles unlock at midnight US Eastern Time (UTC-5).
$unlock = [DateTimeOffset]::new($year, 12, $Day, 0, 0, 0, [TimeSpan]::FromHours(-5))
if ([DateTimeOffset]::UtcNow -lt $unlock) {
    throw "Day $Day unlocks at $($unlock.ToLocalTime().ToString('g')) local time."
}

# Settings come from .env (KEY=value lines); environment variables take precedence.
$settings = @{}
$envFile = Join-Path $repoRoot '.env'
if (Test-Path $envFile) {
    foreach ($line in Get-Content $envFile) {
        if ($line -match '^\s*([A-Za-z_][A-Za-z0-9_]*)\s*=\s*(.*?)\s*$') {
            $settings[$Matches[1]] = $Matches[2].Trim('"', "'")
        }
    }
}

$session = $env:AOC_SESSION
if (-not $session) {
    $session = $settings['AOC_SESSION']
}
if (-not $session) {
    throw "No session cookie found. Paste it after AOC_SESSION= in $envFile."
}

# The Advent of Code author asks automated tools to identify themselves.
$userAgent = $env:AOC_USER_AGENT
if (-not $userAgent) {
    $userAgent = $settings['AOC_USER_AGENT']
}
if (-not $userAgent) {
    $userAgent = 'advent-of-code-2026-csharp/get-input.ps1'
}

$webSession = [Microsoft.PowerShell.Commands.WebRequestSession]::new()
$webSession.Cookies.Add([System.Net.Cookie]::new('session', $session, '/', 'adventofcode.com'))

try {
    $response = Invoke-WebRequest "https://adventofcode.com/$year/day/$Day/input" `
        -WebSession $webSession -UserAgent $userAgent -UseBasicParsing
}
catch {
    throw "Could not download the input for day ${Day}: $($_.Exception.Message) " +
        "If this is a 400 error, your session cookie has probably expired: copy a fresh one from your browser."
}

[System.IO.File]::WriteAllText($inputPath, $response.Content)
Write-Host "Saved the input for day $Day to $inputPath"
