@echo off
call "%~dp0run_jmeter_test.bat" "06_SpikeTest.jmx" "spike" %*
exit /b %ERRORLEVEL%
