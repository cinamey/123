@echo off
setlocal
cd /d "%~dp0"
set "CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" set "CSC=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
if not exist "%CSC%" (
  echo C# compiler missing. Install Microsoft .NET Framework 4.8.
  exit /b 1
)
if not exist bin mkdir bin
if not exist bin\standalone mkdir bin\standalone
set "OPTS=/nologo /codepage:65001 /langversion:5 /optimize+ /platform:anycpu /r:System.Windows.Forms.dll /r:System.Drawing.dll /r:System.Management.dll /r:Microsoft.VisualBasic.dll /r:System.Net.Http.dll"
"%CSC%" %OPTS% /target:exe /out:bin\BuildIcons.exe tools\Icons.cs src\Appearance.cs || exit /b 1
bin\BuildIcons.exe || exit /b 1
"%CSC%" %OPTS% /target:winexe /win32icon:bin\PcToolbox.ico /out:bin\PcToolbox.exe src\*.cs || exit /b 1
for %%m in (Hardware Defender Temp Memory Speed Address) do (
  call :compile %%m
  if errorlevel 1 exit /b 1
)
echo Ready: bin\PcToolbox.exe and bin\standalone
if /i not "%~1"=="test" exit /b 0
"%CSC%" %OPTS% /target:exe /main:PcTools.Tests /out:bin\Tests.exe src\*.cs tests\*.cs || exit /b 1
bin\Tests.exe
exit /b %errorlevel%

:compile
set "FLAG="
if "%1"=="Hardware" set "FLAG=HARDWARE"
if "%1"=="Defender" set "FLAG=DEFENDER"
if "%1"=="Temp" set "FLAG=TEMP"
if "%1"=="Memory" set "FLAG=MEMORY"
if "%1"=="Speed" set "FLAG=SPEED"
if "%1"=="Address" set "FLAG=ADDRESS"
"%CSC%" %OPTS% /target:winexe /win32icon:bin\Pc%1.ico /define:%FLAG% /out:bin\standalone\Pc%1.exe src\*.cs
exit /b %errorlevel%
