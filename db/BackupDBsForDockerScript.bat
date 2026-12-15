
@echo off

echo =================================
echo Backing up AuthApi and PetsApi DBs
echo =================================

REM Check that SQLite3 is installed
sqlite3 --version

if errorlevel 1 (
    echo ERROR: SQLite3 is not installed or not in PATH! Run: winget install SQLite.SQLite
    exit /b 1
)

REM Optional backup file names (defaults preserve the existing manual behavior).
set "AUTH_BACKUP=%~1"
set "PET_BACKUP=%~2"
if not defined AUTH_BACKUP set "AUTH_BACKUP=authbackup.db"
if not defined PET_BACKUP set "PET_BACKUP=petbackup.db"

REM Create backup of AuthApi database
echo.
echo Backing up AuthApi database to %AUTH_BACKUP%...

sqlite3 "auth.db" ".backup '%AUTH_BACKUP%'"

if errorlevel 1 (
    echo Auth database backup failed!
    exit /b 1
)

REM Create backup of PetsApi database
echo.
echo Backing up PetsApi database to %PET_BACKUP%...

sqlite3 "pet.db" ".backup '%PET_BACKUP%'"

if errorlevel 1 (
    echo Pet database backup failed!
    exit /b 1
)

echo.
echo =================================
echo Both databases backed up successfully!
echo =================================
