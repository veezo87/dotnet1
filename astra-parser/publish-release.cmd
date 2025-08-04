@echo off
REM Publish astra-parser as single .exe
if not exist Properties\PublishProfiles mkdir Properties\PublishProfiles
if not exist ..\publish mkdir ..\publish

dotnet publish -c Release -p:PublishProfile=WinExe

echo Publish complete. Check the '..\publish' folder for the .exe file.