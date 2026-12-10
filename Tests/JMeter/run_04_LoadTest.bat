@echo off
setlocal

echo Select a load profile:
echo 1. 10 users, 10 second ramp, 2 minutes at full load
echo 2. 25 users, 25 second ramp, 5 minutes at full load
echo 3. 50 users, 50 second ramp, 5 minutes at full load
echo 4. 100 users, 100 second ramp, 5 minutes at full load
set /p "PROFILE=Enter 1-4: "

if "%PROFILE%"=="1" call "%~dp0run_jmeter_test.bat" "04_LoadTest.jmx" "load-10" -Jthreads=10 -JrampUp=10 -JdurationSeconds=130 %*
if "%PROFILE%"=="2" call "%~dp0run_jmeter_test.bat" "04_LoadTest.jmx" "load-25" -Jthreads=25 -JrampUp=25 -JdurationSeconds=325 %*
if "%PROFILE%"=="3" call "%~dp0run_jmeter_test.bat" "04_LoadTest.jmx" "load-50" -Jthreads=50 -JrampUp=50 -JdurationSeconds=350 %*
if "%PROFILE%"=="4" call "%~dp0run_jmeter_test.bat" "04_LoadTest.jmx" "load-100" -Jthreads=100 -JrampUp=100 -JdurationSeconds=400 %*
if not "%PROFILE%"=="1" if not "%PROFILE%"=="2" if not "%PROFILE%"=="3" if not "%PROFILE%"=="4" (
	echo Invalid selection.
	exit /b 2
)
exit /b %ERRORLEVEL%
