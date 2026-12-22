
@echo off

echo =============================================
echo Restoring AuthApi, PetsApi, MessagingApi DBs
echo =============================================

set "AUTH_BACKUP=%~1"
set "PET_BACKUP=%~2"
set "MESSAGE_BACKUP=%~3"
if not defined AUTH_BACKUP set "AUTH_BACKUP=authbackup.db"
if not defined PET_BACKUP set "PET_BACKUP=petbackup.db"
if not defined MESSAGE_BACKUP set "MESSAGE_BACKUP=messagebackup.db"

if not exist "%AUTH_BACKUP%" (
    echo ERROR: Auth database backup not found: %AUTH_BACKUP%
    exit /b 1
)

if not exist "%PET_BACKUP%" (
    echo ERROR: Pet database backup not found: %PET_BACKUP%
    exit /b 1
)

if not exist "%MESSAGE_BACKUP%" (
    echo ERROR: Messaging database backup not found: %MESSAGE_BACKUP%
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

sqlite3 "message.db" ".restore '%MESSAGE_BACKUP%'"

if errorlevel 1 (
    echo Messaging database restore failed!
    exit /b 1
)

echo.
echo All three databases restored successfully!
