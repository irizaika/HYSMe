
$ErrorActionPreference = "Stop"

Write-Host "Running unit and integration tests..." -ForegroundColor Cyan

$testProjects = @(
    ".\AuthApi.UnitTests\AuthApi.UnitTests.csproj",
    ".\AuthApi.IntegrationTests\AuthApi.IntegrationTests.csproj",
    ".\PetApi.IntegrationTests\PetApi.IntegrationTests.csproj",
    ".\MessagingApi.UnitTests\MessagingApi.UnitTests.csproj",
    ".\MessagingApi.IntegrationTests\MessagingApi.IntegrationTests.csproj"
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
