
@echo off

echo =================================
echo Restoring AuthApi and PetApi DBs
echo =================================

set "AUTH_BACKUP=%~1"
set "PET_BACKUP=%~2"
if not defined AUTH_BACKUP set "AUTH_BACKUP=authbackup.db"
if not defined PET_BACKUP set "PET_BACKUP=petbackup.db"

if not exist "%AUTH_BACKUP%" (
    echo ERROR: Auth database backup not found: %AUTH_BACKUP%
    exit /b 1
)

if not exist "%PET_BACKUP%" (
    echo ERROR: Pet database backup not found: %PET_BACKUP%
    exit /b 1
)

sqlite3 "auth.db" ".restore '%AUTH_BACKUP%'"

if errorlevel 1 (
    echo Auth database restore failed!
    exit /b 1
)

sqlite3 "pet.db" ".restore '%PET_BACKUP%'"

if errorlevel 1 (
    echo Pet database restore failed!
    exit /b 1
)

echo.
echo Both databases restored successfully!
