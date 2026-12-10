@echo off
call "%~dp0run_jmeter_test.bat" "01_RegisterUsers.jmx" "register-users" %*
exit /b %ERRORLEVEL%
