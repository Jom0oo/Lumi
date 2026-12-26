@echo off
cd /d "%~dp0"
set F=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319
set W=%WINDIR%\System32\WinMetadata
taskkill /im Lumi.exe /f >nul 2>&1
"%F%\csc.exe" /nologo /target:winexe /codepage:65001 /out:Lumi.exe /lib:"%F%\WPF" /r:PresentationFramework.dll /r:PresentationCore.dll /r:WindowsBase.dll /r:UIAutomationClient.dll /r:UIAutomationTypes.dll /r:System.Xaml.dll /r:"%W%\Windows.Foundation.winmd" /r:"%W%\Windows.Media.winmd" /r:"%W%\Windows.Storage.winmd" /r:"%F%\System.Runtime.dll" /r:"%F%\System.Runtime.InteropServices.WindowsRuntime.dll" Lumi.cs
if errorlevel 1 (echo Fehler beim Bauen. Schick mir die Meldung.) else (start "" Lumi.exe)
pause
