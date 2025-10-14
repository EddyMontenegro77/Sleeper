@echo off
echo Building Sleeper for Windows...

REM Activate virtualenv
call .venv\Scripts\activate

flet build windows

echo Build finished!
pause