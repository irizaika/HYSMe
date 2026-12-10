@echo off
setlocal

echo Select an endurance profile:
echo 1. 30 minutes at 20 users
echo 2. 60 minutes at 20 users
set /p "PROFILE=Enter 1 or 2: "

if "%PROFILE%"=="1" call "%~dp0run_jmeter_test.bat" "07_EnduranceTest.jmx" "endurance-30m" -JdurationSeconds=1820 %*
if "%PROFILE%"=="2" call "%~dp0run_jmeter_test.bat" "07_EnduranceTest.jmx" "endurance-60m" -JdurationSeconds=3620 %*
if not "%PROFILE%"=="1" if not "%PROFILE%"=="2" (
	echo Invalid selection.
	exit /b 2
)
exit /b %ERRORLEVEL%
