
$ErrorActionPreference = "Stop"

Write-Host "Running unit and integration tests..." -ForegroundColor Cyan

$testProjects = @(
    ".\AuthApi.UnitTests\AuthApi.UnitTests.csproj",
    ".\AuthApi.IntegrationTests\AuthApi.IntegrationTests.csproj",
    ".\PetApi.IntegrationTests\PetApi.IntegrationTests.csproj"
)

$failedProjects = @()

foreach ($project in $testProjects) {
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
