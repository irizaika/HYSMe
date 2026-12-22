
@echo off

echo =============================================
echo Restoring AuthApi, PetsApi, MessagingApi DBs
echo =============================================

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

if not exist "MessagingApi\messagebackup.db" (
    echo ERROR: Messaging database backup not found: MessagingApi\messagebackup.db
    exit /b 1
)

sqlite3 "MessagingApi\message.db" ".restore 'MessagingApi\messagebackup.db'"

if errorlevel 1 (
    echo Messaging database restore failed!
    exit /b 1
)

echo.
echo All three databases restored successfully!
pause
