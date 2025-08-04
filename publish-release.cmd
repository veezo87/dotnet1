@echo off
REM Publish sandbox as single .exe
cd sandbox
if not exist Properties\PublishProfiles mkdir Properties\PublishProfiles
if not exist ..\..\publish mkdir ..\..\publish

dotnet publish -c Release -p:PublishProfile=WinExe
cd ..

REM Publish astra-parser as single .exe
cd astra-parser
if not exist Properties\PublishProfiles mkdir Properties\PublishProfiles
if not exist ..\..\publish mkdir ..\..\publish

dotnet publish -c Release -p:PublishProfile=WinExe
cd ..

echo Publish complete. Check the 'publish' folder for .exe files.