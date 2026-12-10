@echo off
setlocal

echo Select a stress profile:
echo 1. 25 users
echo 2. 50 users
echo 3. 100 users
echo 4. 150 users
echo 5. 200 users
set /p "PROFILE=Enter 1-5: "

if "%PROFILE%"=="1" call "%~dp0run_jmeter_test.bat" "05_StressTest.jmx" "stress-25" -Jthreads=25 -JrampUp=10 -JdurationSeconds=130 %*
if "%PROFILE%"=="2" call "%~dp0run_jmeter_test.bat" "05_StressTest.jmx" "stress-50" -Jthreads=50 -JrampUp=10 -JdurationSeconds=130 %*
if "%PROFILE%"=="3" call "%~dp0run_jmeter_test.bat" "05_StressTest.jmx" "stress-100" -Jthreads=100 -JrampUp=10 -JdurationSeconds=130 %*
if "%PROFILE%"=="4" call "%~dp0run_jmeter_test.bat" "05_StressTest.jmx" "stress-150" -Jthreads=150 -JrampUp=10 -JdurationSeconds=130 %*
if "%PROFILE%"=="5" call "%~dp0run_jmeter_test.bat" "05_StressTest.jmx" "stress-200" -Jthreads=200 -JrampUp=10 -JdurationSeconds=130 %*
if not "%PROFILE%"=="1" if not "%PROFILE%"=="2" if not "%PROFILE%"=="3" if not "%PROFILE%"=="4" if not "%PROFILE%"=="5" (
	echo Invalid selection.
	exit /b 2
)
exit /b %ERRORLEVEL%
