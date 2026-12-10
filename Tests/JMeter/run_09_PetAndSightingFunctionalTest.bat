@echo off
call "%~dp0run_jmeter_test.bat" "09_PetAndSightingFunctionalTest.jmx" "pet-sighting-journey" %*
exit /b %ERRORLEVEL%
