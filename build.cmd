@echo off
setlocal
pushd "%~dp0" || exit /b 1
set "CSC=%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" (echo Missing .NET Framework x64 compiler. & goto fail)
if not exist "bin" mkdir "bin"
if not exist "bin" goto fail
"%CSC%" /nologo /target:winexe /platform:x64 /codepage:65001 /optimize+ /win32icon:"assets\SessionLaunch.ico" /out:"bin\SessionLaunch.exe" "src\SessionLaunch.cs"
if errorlevel 1 goto fail
echo Built bin\SessionLaunch.exe
popd
exit /b 0
:fail
popd
exit /b 1
