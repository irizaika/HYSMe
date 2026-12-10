@echo off
setlocal

if "%~1"=="" goto usage
if "%~2"=="" goto usage

set "JMETER=%JMETER_HOME%\bin\jmeter.bat"
if not defined JMETER_HOME set "JMETER=C:\apache-jmeter-5.6.3\bin\jmeter.bat"
if not exist "%JMETER%" (
	echo JMeter was not found at "%JMETER%".
	echo Set JMETER_HOME to your JMeter installation directory or edit this script.
	exit /b 2
)

set "PLAN=%~1"
set "RESULT=%~2"
set "RUN_ID=%RANDOM%"
set "RESULTS_DIR=%~dp0Results"
set "JTL=%RESULTS_DIR%\%RESULT%-%RUN_ID%.jtl"
set "REPORT=%RESULTS_DIR%\%RESULT%-%RUN_ID%-report"
if not exist "%RESULTS_DIR%" mkdir "%RESULTS_DIR%"

cd /d "%~dp0"
echo Running %PLAN% ...
call "%JMETER%" -n -t "%PLAN%" -l "%JTL%" -e -o "%REPORT%" %3 %4 %5 %6 %7 %8 %9
set "EXIT_CODE=%ERRORLEVEL%"
if not "%EXIT_CODE%"=="0" (
	echo JMeter failed with exit code %EXIT_CODE%.
	exit /b %EXIT_CODE%
)

echo.
echo Test completed.
echo Results: %JTL%
echo HTML report: %REPORT%\index.html
exit /b 0

:usage
echo Usage: %~nx0 test-plan.jmx result-name [JMeter options]
echo Example: %~nx0 04_LoadTest.jmx load-10 -Jthreads=10 -JrampUp=10 -JdurationSeconds=130
exit /b 2
