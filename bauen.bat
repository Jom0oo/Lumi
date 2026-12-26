@echo off
setlocal
cd /d "%~dp0"
set "F=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319"
set "W=%WINDIR%\System32\WinMetadata"
"%F%\csc.exe" /nologo /target:winexe /codepage:65001 /out:Lumi.exe /lib:"%F%\WPF" /r:PresentationFramework.dll /r:PresentationCore.dll /r:WindowsBase.dll /r:UIAutomationClient.dll /r:UIAutomationTypes.dll /r:System.Xaml.dll /r:"%W%\Windows.Foundation.winmd" /r:"%W%\Windows.Media.winmd" /r:"%W%\Windows.Storage.winmd" /r:"%F%\System.Runtime.dll" /r:"%F%\System.Runtime.InteropServices.WindowsRuntime.dll" /r:System.Net.Http.dll /r:System.Web.dll /r:System.Web.Extensions.dll /r:System.Security.dll /r:System.Management.dll Lumi.cs Dashboard.cs Gmail.cs Glass.cs Features.cs
if errorlevel 1 exit /b 1
if /I "%~1"=="test" (
 start "" /wait Lumi.exe --test
 exit /b
)
if /I not "%~1"=="build" start "" Lumi.exe
