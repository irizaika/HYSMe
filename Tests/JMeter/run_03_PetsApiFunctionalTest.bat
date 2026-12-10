@echo off
call "%~dp0run_jmeter_test.bat" "03_PetsApiFunctionalTest.jmx" "pets-functional" %*
exit /b %ERRORLEVEL%
