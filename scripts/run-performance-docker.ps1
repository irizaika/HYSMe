
param(
    [ValidateSet(
        "Register",
        "Smoke",
        "PetsFunctional",
        "Load",
        "Stress",
        "Spike",
        "Endurance",
        "Negative",
        "PetJourney"
    )]
    [string]$Test = "Smoke",

    [int]$Threads = 50,
    [int]$RampUp = 50,
    [int]$DurationSeconds = 350,
    
    [switch]$StopAfter
)

$ErrorActionPreference = "Stop"

# ==========================================
# CONFIGURATION
# ==========================================

$Root = Split-Path -Parent $PSScriptRoot

$ComposeFile = Join-Path $Root "docker-compose.test.yml"
$JMeterDir = Join-Path $Root "Tests\JMeter"
$ResultsRoot = Join-Path $Root "Results\Docker"

# Change this if JMeter is installed elsewhere.
$JMeterHome = $env:JMETER_HOME

if ([string]::IsNullOrWhiteSpace($JMeterHome)) {
    $JMeterHome = "C:\apache-jmeter-5.6.3"
}

$JMeter = Join-Path $JMeterHome "bin\jmeter.bat"

# ==========================================
# CHECK FILES
# ==========================================

if (!(Test-Path $ComposeFile)) {
    throw "docker-compose.test.yml was not found."
}

if (!(Test-Path $JMeter)) {
    throw "JMeter not found: $JMeter. Set JMETER_HOME correctly."
}

if (!(Test-Path $JMeterDir)) {
    throw "Tests\JMeter folder was not found."
}

# Require existing dedicated test databases.
# Do not silently create empty database files.
$DbDir = Join-Path $Root "db"

foreach ($DbFile in @("auth.db", "pet.db")) {
    if (!(Test-Path (Join-Path $DbDir $DbFile))) {
        throw "Missing Docker test database: db\$DbFile. Prepare your test databases first."
    }
}

# ==========================================
# SELECT TEST PLAN
# ==========================================

$Plan = switch ($Test) {
    "Register"       { "01_RegisterUsers.jmx" }
    "Smoke"          { "02_SmokeTest.jmx" }
    "PetsFunctional" { "03_PetsApiFunctionalTest.jmx" }
    "Load"           { "04_LoadTest.jmx" }
    "Stress"         { "05_StressTest.jmx" }
    "Spike"          { "06_SpikeTest.jmx" }
    "Endurance"      { "07_EnduranceTest.jmx" }
    "Negative"       { "08_NegativeTest.jmx" }
    "PetJourney"     { "09_PetAndSightingFunctionalTest.jmx" }
}

$PlanPath = Join-Path $JMeterDir $Plan

if (!(Test-Path $PlanPath)) {
    throw "Test plan not found: $PlanPath"
}

# ==========================================
# CREATE UNIQUE RESULTS FOLDER
# ==========================================

$Timestamp = Get-Date -Format "yyyyMMdd-HHmmss"
$RunName = "$Test-$Timestamp"

$RunDir = Join-Path $ResultsRoot $RunName
New-Item -ItemType Directory -Path $RunDir -Force | Out-Null

$JtlFile = Join-Path $RunDir "results.jtl"
$HtmlDir = Join-Path $RunDir "html-report"

Write-Host ""
Write-Host "==========================================" -ForegroundColor Cyan
Write-Host " Docker + JMeter Performance Test" -ForegroundColor Cyan
Write-Host "==========================================" -ForegroundColor Cyan
Write-Host "Test:       $Test"
Write-Host "Plan:       $Plan"
Write-Host "Threads:    $Threads"
Write-Host "Ramp-up:    $RampUp seconds"
Write-Host "Duration:   $DurationSeconds seconds"
Write-Host "Results:    $RunDir"
Write-Host ""

$ExitCode = 0

try {

    # ======================================
    # START ONLY THE TWO API CONTAINERS
    # ======================================

    Write-Host "Starting AuthApi and PetsApi..." -ForegroundColor Cyan

    Push-Location $Root

    try {
        docker compose -f $ComposeFile up --build -d authapi petsapi

        if ($LASTEXITCODE -ne 0) {
            throw "Docker Compose failed to start the APIs."
        }
    }
    finally {
        Pop-Location
    }

    # ======================================
    # WAIT FOR API PORTS
    # ======================================

    Write-Host "Waiting for AuthApi (port 5001)..."

    $AuthReady = $false

    for ($i = 0; $i -lt 60; $i++) {
        if (Test-NetConnection 127.0.0.1 -Port 5001 -InformationLevel Quiet) {
            $AuthReady = $true
            break
        }
        Start-Sleep -Seconds 2
    }

    if (!$AuthReady) {
        throw "AuthApi did not become available on port 5001."
    }

    Write-Host "AuthApi is available." -ForegroundColor Green

    Write-Host "Waiting for PetsApi (port 5002)..."

    $PetsReady = $false

    for ($i = 0; $i -lt 60; $i++) {
        if (Test-NetConnection 127.0.0.1 -Port 5002 -InformationLevel Quiet) {
            $PetsReady = $true
            break
        }
        Start-Sleep -Seconds 2
    }

    if (!$PetsReady) {
        throw "PetsApi did not become available on port 5002."
    }

    Write-Host "PetsApi is available." -ForegroundColor Green

    # Give applications a little extra time to finish startup.
    Start-Sleep -Seconds 5

    # ======================================
    # PREPARE JMETER ARGUMENTS
    # ======================================

    $JMeterArgs = @(
        "-n",
        "-t", $Plan,
        "-l", $JtlFile,
        "-e",
        "-o", $HtmlDir,
        "-Jprotocol=http",
        "-JauthHost=localhost",
        "-JauthPort=5001",
        "-JpetsHost=localhost",
        "-JpetsPort=5002"
    )

    # Add relevant test-specific properties.
    switch ($Test) {
        "Load" {
            $JMeterArgs += "-Jthreads=$Threads"
            $JMeterArgs += "-JrampUp=$RampUp"
            $JMeterArgs += "-JdurationSeconds=$DurationSeconds"
        }

        "Stress" {
            $JMeterArgs += "-Jthreads=$Threads"
            $JMeterArgs += "-JrampUp=$RampUp"
            $JMeterArgs += "-JdurationSeconds=$DurationSeconds"
        }

        "Endurance" {
            $JMeterArgs += "-JdurationSeconds=$DurationSeconds"
        }

        "PetJourney" {
            $JMeterArgs += "-Jthreads=$Threads"
        }
    }

    # ======================================
    # RUN JMETER
    # ======================================

    Write-Host ""
    Write-Host "Starting JMeter..." -ForegroundColor Cyan

    Push-Location $JMeterDir

    try {
        & $JMeter @JMeterArgs
        $ExitCode = $LASTEXITCODE
    }
    finally {
        Pop-Location
    }

    if ($ExitCode -ne 0) {
        Write-Warning "JMeter finished with exit code $ExitCode."
    }
    else {
        Write-Host "JMeter completed successfully." -ForegroundColor Green
    }

    # ======================================
    # SHOW RESULTS
    # ======================================

    Write-Host ""
    Write-Host "==========================================" -ForegroundColor Cyan
    Write-Host " Test finished" -ForegroundColor Cyan
    Write-Host "==========================================" -ForegroundColor Cyan
    Write-Host "JTL:    $JtlFile"
    Write-Host "Report: $(Join-Path $HtmlDir 'index.html')"

}
catch {
    $ExitCode = 1
    Write-Host "ERROR: $_" -ForegroundColor Red
}
finally {

    # ======================================
    # OPTIONAL DOCKER SHUTDOWN
    # ======================================

    if ($StopAfter) {
        Write-Host "Stopping the Docker environment..."
        & (Join-Path $PSScriptRoot "stop-performance-docker.ps1")
    }
    else
    {
        Write-Host ""
        Write-Host "The test script does not stop the Docker environment automatically."
        Write-Host "If it is running, stop it with: .\scripts\stop-performance-docker.ps1 or run it with the -StopAfter switch in the test script"
    }
}

exit $ExitCode
