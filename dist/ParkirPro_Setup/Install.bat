@echo off
setlocal
set "SRC=%~dp0"
set "DEST=%LOCALAPPDATA%\Programs\ParkirPro"

echo Installing ParkirPro to %DEST% ...
if not exist "%DEST%" mkdir "%DEST%"

copy /y "%SRC%FinalProject.exe"        "%DEST%\" >nul
copy /y "%SRC%FinalProject.exe.config" "%DEST%\" >nul
copy /y "%SRC%\System.Data.SQLite.dll" "%DEST%\" >nul
xcopy /y /i "%SRC%x64" "%DEST%\x64" >nul
xcopy /y /i "%SRC%x86" "%DEST%\x86" >nul

powershell -NoProfile -Command ^
  "$w=New-Object -ComObject WScript.Shell;" ^
  "$d=$w.CreateShortcut([Environment]::GetFolderPath('Desktop')+'\ParkirPro.lnk');" ^
  "$d.TargetPath='%DEST%\FinalProject.exe'; $d.WorkingDirectory='%DEST%'; $d.Save();" ^
  "$sm=[Environment]::GetFolderPath('Programs')+'\ParkirPro.lnk'; $m=$w.CreateShortcut($sm);" ^
  "$m.TargetPath='%DEST%\FinalProject.exe'; $m.WorkingDirectory='%DEST%'; $m.Save();"

echo.
echo Selesai. Shortcut ParkirPro dibuat di Desktop dan Start Menu.
echo.
pause
start "" "%DEST%\FinalProject.exe"
