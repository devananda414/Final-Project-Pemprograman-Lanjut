@echo off
setlocal
set "DEST=%LOCALAPPDATA%\Programs\ParkirPro"

if exist "%DEST%" rmdir /s /q "%DEST%"

del /q "%USERPROFILE%\Desktop\ParkirPro.lnk" 2>nul
del /q "%APPDATA%\Microsoft\Windows\Start Menu\Programs\ParkirPro.lnk" 2>nul

echo ParkirPro dihapus dari %DEST%.
pause
