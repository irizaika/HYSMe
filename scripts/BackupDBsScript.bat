
@echo off

echo ===========================================
echo Backing up AuthApi, PetsApi, MessagingApi DBs
echo ===========================================

REM Check that SQLite3 is installed
sqlite3 --version

if errorlevel 1 (
    echo ERROR: SQLite3 is not installed or not in PATH! Run: winget install SQLite.SQLite
    exit /b 1
)

REM Create backup of AuthApi database
echo.
echo Backing up AuthApi database...

cd ..

sqlite3 "AuthApi\auth.db" ".backup 'AuthApi\authbackup.db'"

if errorlevel 1 (
    echo Auth database backup failed!
    exit /b 1
)

REM Create backup of PetsApi database
echo.
echo Backing up PetsApi database...

sqlite3 "PetsApi\pet.db" ".backup 'PetsApi\petbackup.db'"

if errorlevel 1 (
    echo Pet database backup failed!
    exit /b 1
)

REM Create backup of MessagingApi database
if not exist "MessagingApi\message.db" (
    echo ERROR: Messaging database not found: MessagingApi\message.db
    exit /b 1
)

echo.
echo Backing up MessagingApi database...

sqlite3 "MessagingApi\message.db" ".backup 'MessagingApi\messagebackup.db'"

if errorlevel 1 (
    echo Messaging database backup failed!
    exit /b 1
)

echo.
echo ===============================================
echo All three databases backed up successfully!
echo ===============================================

pause
