@echo off
echo ================================
echo Building Sleeper with PyInstaller
echo ================================
echo.

REM Go to script directory
cd /d "%~dp0"

REM Verify main.py exists in src folder
if not exist "src\main.py" (
    echo ❌ Error: src\main.py not found!
    echo Current directory: %CD%
    echo.
    pause
    exit /b 1
)

REM Check for icon
set ICON_PARAM=
if exist "src\sleeper_icon.ico" (
    echo ✅ Icon found: src\assets\sleeper_icon.ico
    set ICON_PARAM=--icon src\assets\sleeper_icon.ico
) else (
    echo ⚠️  Warning: No icon found, using default Flet icon
    echo    To add custom icon, place sleeper_icon.ico in src folder
)


REM Activate virtualenv
if exist ".venv\Scripts\activate.bat" (
    call .venv\Scripts\activate
) else (
    echo ⚠️  Warning: Virtual environment not found, using system Python
)

REM Install PyInstaller if not installed
pip show pyinstaller >nul 2>&1
if errorlevel 1 (
    echo Installing PyInstaller...
    pip install pyinstaller
)

REM Clean previous builds
echo Cleaning previous builds...
if exist "build" rmdir /s /q "build"
if exist "dist" rmdir /s /q "dist"
if exist "Sleeper.spec" del "Sleeper.spec"

REM Build with PyInstaller
echo.
echo Building executable...
pyinstaller ^
    --name "Sleeper" ^
    --onefile ^
    --windowed ^
    --add-data "src/assets;assets" ^
    --add-data "src/WebApp;WebApp" ^
    --add-data "src/API;API" ^
    --add-data "src/app;app" ^
    --hidden-import uvicorn.logging ^
    --hidden-import uvicorn.loops.auto ^
    --hidden-import uvicorn.protocols.http.auto ^
    --hidden-import uvicorn.protocols.websockets.auto ^
    --hidden-import uvicorn.lifespan.on ^
    --hidden-import websockets.legacy.client ^
    --hidden-import websockets.legacy.server ^
    --icon src/assets/sleeper_icon.ico ^
    src/main.py

if %errorlevel% equ 0 (
    echo.
    echo ================================
    echo ✅ Build successful!
    echo ================================
    echo.
    echo Executable location: dist\Sleeper.exe
    echo.
) else (
    echo.
    echo ================================
    echo ❌ Build failed!
    echo ================================
    echo.
)

pause