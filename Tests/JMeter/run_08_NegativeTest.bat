@echo off
call "%~dp0run_jmeter_test.bat" "08_NegativeTest.jmx" "negative" %*
exit /b %ERRORLEVEL%
