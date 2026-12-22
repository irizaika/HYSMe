$ErrorActionPreference = "Stop"

$Root = Split-Path -Parent $PSScriptRoot
$Runner = Join-Path $PSScriptRoot "run-performance-docker.ps1"
$Stopper = Join-Path $PSScriptRoot "stop-performance-docker.ps1"
$BackupScript = Join-Path $Root "db\BackupDBsForDockerScript.bat"
$RestoreScript = Join-Path $Root "db\RestoreDBsForDockerScript.bat"
$DbDir = Join-Path $Root "db"

foreach ($ScriptPath in @($Runner, $Stopper, $BackupScript, $RestoreScript)) {
	if (!(Test-Path $ScriptPath)) {
		throw "Required script was not found: $ScriptPath"
	}
}

if ($PSVersionTable.PSEdition -eq "Core") {
	$PowerShellExe = Join-Path $PSHOME "pwsh.exe"
}
else {
	$PowerShellExe = Join-Path $PSHOME "powershell.exe"
}

if (!(Test-Path $PowerShellExe)) {
	throw "PowerShell executable was not found: $PowerShellExe"
}

foreach ($DatabaseFile in @("auth.db", "pet.db", "message.db")) {
	if (!(Test-Path (Join-Path $DbDir $DatabaseFile))) {
		throw "Required test database was not found: db\$DatabaseFile"
	}
}

$BackupTimestamp = Get-Date -Format "yyyyMMdd-HHmmss"
$AuthBackupName = "authbackup-suite-$BackupTimestamp.db"
$PetBackupName = "petbackup-suite-$BackupTimestamp.db"
$MessageBackupName = "messagebackup-suite-$BackupTimestamp.db"
$BackupCompleted = $false
$SuiteExitCode = 0

$Tests = @(
	[pscustomobject]@{ Name = "Register"; Parameters = @() },
	[pscustomobject]@{ Name = "Smoke"; Parameters = @() },
	[pscustomobject]@{ Name = "PetsFunctional"; Parameters = @() },
	[pscustomobject]@{ Name = "Load - 10 users"; Parameters = @("-Test", "Load", "-Threads", "10", "-RampUp", "10", "-DurationSeconds", "130") },
	[pscustomobject]@{ Name = "Load - 25 users"; Parameters = @("-Test", "Load", "-Threads", "25", "-RampUp", "25", "-DurationSeconds", "325") },
	[pscustomobject]@{ Name = "Load - 50 users"; Parameters = @("-Test", "Load", "-Threads", "50", "-RampUp", "50", "-DurationSeconds", "350") },
	[pscustomobject]@{ Name = "Load - 100 users"; Parameters = @("-Test", "Load", "-Threads", "100", "-RampUp", "100", "-DurationSeconds", "400") },
	[pscustomobject]@{ Name = "Stress - 25 users"; Parameters = @("-Test", "Stress", "-Threads", "25", "-RampUp", "10", "-DurationSeconds", "130") },
	[pscustomobject]@{ Name = "Stress - 50 users"; Parameters = @("-Test", "Stress", "-Threads", "50", "-RampUp", "10", "-DurationSeconds", "130") },
	[pscustomobject]@{ Name = "Stress - 100 users"; Parameters = @("-Test", "Stress", "-Threads", "100", "-RampUp", "10", "-DurationSeconds", "130") },
	[pscustomobject]@{ Name = "Stress - 150 users"; Parameters = @("-Test", "Stress", "-Threads", "150", "-RampUp", "10", "-DurationSeconds", "130") },
	[pscustomobject]@{ Name = "Stress - 200 users"; Parameters = @("-Test", "Stress", "-Threads", "200", "-RampUp", "10", "-DurationSeconds", "130") },
	[pscustomobject]@{ Name = "Spike"; Parameters = @() },
	[pscustomobject]@{ Name = "Endurance - 30 minutes"; Parameters = @("-Test", "Endurance", "-DurationSeconds", "1820") },
	[pscustomobject]@{ Name = "Negative"; Parameters = @() },
	[pscustomobject]@{ Name = "PetJourney - 10 users"; Parameters = @("-Test", "PetJourney", "-Threads", "10") }
)

Write-Host "Running $($Tests.Count) JMeter tests sequentially." -ForegroundColor Cyan
Write-Host "Each run writes a separate timestamped folder under Results\Docker."
Write-Host "The original databases will be restored from these snapshots: $AuthBackupName, $PetBackupName, $MessageBackupName"
Write-Host "Monitor the APIs and database, especially during stress tests. Press Ctrl+C to stop the suite."
Write-Host ""

$FailedTest = $null

try {
	Write-Host "Stopping any existing test containers before taking the database snapshot..." -ForegroundColor Cyan
	& $PowerShellExe -NoProfile -ExecutionPolicy Bypass -File $Stopper
	if ($LASTEXITCODE -ne 0) {
		throw "Could not stop the existing Docker test environment before backup."
	}

	Write-Host "Backing up test databases..." -ForegroundColor Cyan
	Push-Location $DbDir
	try {
		& $BackupScript $AuthBackupName $PetBackupName $MessageBackupName
		$BackupExitCode = $LASTEXITCODE
	}
	finally {
		Pop-Location
	}

	if ($BackupExitCode -ne 0) {
		throw "Database backup failed with exit code $BackupExitCode. No tests will run."
	}

	foreach ($BackupName in @($AuthBackupName, $PetBackupName, $MessageBackupName)) {
		if (!(Test-Path (Join-Path $DbDir $BackupName))) {
			throw "Expected database backup was not created: db\$BackupName"
		}
	}
	$BackupCompleted = $true

	for ($Index = 0; $Index -lt $Tests.Count; $Index++) {
		$CurrentTest = $Tests[$Index]
		$Arguments = @("-NoProfile", "-ExecutionPolicy", "Bypass", "-File", $Runner)

		if ($CurrentTest.Parameters.Count -eq 0) {
			$Arguments += @("-Test", $CurrentTest.Name)
		}
		else {
			$Arguments += $CurrentTest.Parameters
		}

		if ($Index -eq $Tests.Count - 1) {
			$Arguments += "-StopAfter"
		}

		Write-Host "[$($Index + 1)/$($Tests.Count)] Starting $($CurrentTest.Name)..." -ForegroundColor Cyan
		& $PowerShellExe @Arguments
		$TestExitCode = $LASTEXITCODE

		if ($TestExitCode -ne 0) {
			$FailedTest = $CurrentTest.Name
			throw "Test '$FailedTest' failed with exit code $TestExitCode. The remaining tests will not run."
		}
	}
}
catch {
	$SuiteExitCode = 1
	Write-Host "ERROR: $_" -ForegroundColor Red
}
finally {
	Write-Host "Stopping the Docker test environment..." -ForegroundColor Cyan
	& $PowerShellExe -NoProfile -ExecutionPolicy Bypass -File $Stopper
	$StopExitCode = $LASTEXITCODE

	if ($StopExitCode -ne 0) {
		$SuiteExitCode = 1
		Write-Warning "Docker shutdown failed with exit code $StopExitCode. Database restore will not run while containers may still be using the files."
	}
	elseif ($BackupCompleted) {
		Write-Host "Restoring the original test databases..." -ForegroundColor Cyan
		Push-Location $DbDir
		try {
			& $RestoreScript $AuthBackupName $PetBackupName $MessageBackupName
			$RestoreExitCode = $LASTEXITCODE
		}
		finally {
			Pop-Location
		}

		if ($RestoreExitCode -ne 0) {
			$SuiteExitCode = 1
			Write-Warning "Database restore failed with exit code $RestoreExitCode. Restore manually using db\RestoreDBsForDockerScript.bat $AuthBackupName $PetBackupName $MessageBackupName."
		}
	}
}

if ($SuiteExitCode -eq 0) {
	Write-Host "All tests completed and the original test databases were restored." -ForegroundColor Green
}
else {
	Write-Host "The suite did not complete successfully. Check the messages above and database state." -ForegroundColor Red
}

exit $SuiteExitCode
