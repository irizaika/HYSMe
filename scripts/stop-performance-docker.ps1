$ErrorActionPreference = "Stop"

$Root = Split-Path -Parent $PSScriptRoot
$ComposeFile = Join-Path $Root "docker-compose.test.yml"

if (!(Test-Path $ComposeFile)) {
	throw "docker-compose.test.yml was not found: $ComposeFile"
}

Write-Host "Stopping the Docker test environment..." -ForegroundColor Cyan
Write-Host "This removes the containers and Compose network; it does not delete db\auth.db or db\pet.db."

Push-Location $Root
try {
	docker compose -f $ComposeFile down --remove-orphans
	if ($LASTEXITCODE -ne 0) {
		throw "Docker Compose shutdown failed with exit code $LASTEXITCODE."
	}
}
finally {
	Pop-Location
}

Write-Host "Docker test environment stopped. Test database files were preserved." -ForegroundColor Green
