
@echo off
call "%~dp0run_jmeter_test.bat" "02_SmokeTest.jmx" "smoke" %*
exit /b %ERRORLEVEL%
