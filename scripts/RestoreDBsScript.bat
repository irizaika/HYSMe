
@echo off
pause

echo =================================
echo Restoring AuthApi and PetApi DBs
echo =================================

cd ..

sqlite3 "AuthApi\auth.db" ".restore 'AuthApi\authbackup.db'"

if errorlevel 1 (
    echo Auth database restore failed!
    exit /b 1
)

sqlite3 "PetsApi\pet.db" ".restore 'PetsApi\petbackup.db'"

if errorlevel 1 (
    echo Pet database restore failed!
    exit /b 1
)

echo.
echo Both databases restored successfully!
pause
