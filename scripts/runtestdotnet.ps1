
$ErrorActionPreference = "Stop"

$Root = Split-Path -Parent $PSScriptRoot

Write-Host "Running unit and integration tests..." -ForegroundColor Cyan

$testProjects = @(
    (Join-Path $Root "Tests\AuthApi.UnitTests\AuthApi.UnitTests.csproj"),
    (Join-Path $Root "Tests\AuthApi.IntegrationTests\AuthApi.IntegrationTests.csproj"),
    (Join-Path $Root "Tests\PetApi.IntegrationTests\PetApi.IntegrationTests.csproj"),
    (Join-Path $Root "Tests\MessagingApi.UnitTests\MessagingApi.UnitTests.csproj"),
    (Join-Path $Root "Tests\MessagingApi.IntegrationTests\MessagingApi.IntegrationTests.csproj")
)

$emptyProjects = @($testProjects | Where-Object { [string]::IsNullOrWhiteSpace($_) })
if ($testProjects.Count -eq 0 -or $emptyProjects.Count -gt 0) {
    throw "The test project list contains an empty project path. Refusing to run dotnet test without an explicit project."
}

$failedProjects = @()

foreach ($project in $testProjects) {
    if (-not (Test-Path -LiteralPath $project -PathType Leaf)) {
        $failedProjects += $project
        Write-Host "NOT FOUND: $project" -ForegroundColor Red
        continue
    }

    Write-Host "`nRunning $project..." -ForegroundColor Yellow

    dotnet test $project --no-restore

    if ($LASTEXITCODE -ne 0) {
        $failedProjects += $project
        Write-Host "FAILED: $project" -ForegroundColor Red
    }
}

if ($failedProjects.Count -gt 0) {
    Write-Host "`nSome tests failed:" -ForegroundColor Red
    $failedProjects | ForEach-Object {
        Write-Host " - $_"
    }
    exit 1
}

Write-Host "`nAll tests passed!" -ForegroundColor Green
exit 0
