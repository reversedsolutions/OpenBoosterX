REN C:\Windows\System32\smartscreenx.exe smartscreen.exe
REN C:\Windows\SysWOW64\smartscreenx.exe smartscreen.exe

REN C:\Windows\System32\smartscreenx.dll smartscreen.dll
REN C:\Windows\SysWOW64\smartscreenx.dll smartscreen.dll

del /f C:\Windows\SysWOW64\smartscreenx.exe
del /f C:\Windows\SysWOW64\smartscreenx.dll
del /f C:\Windows\System32\smartscreenx.exe
del /f C:\Windows\System32\smartscreenx.dll

Reg.exe add "HKCU\Software\Microsoft\Edge\SmartScreenEnabled" /v "(Default)" /t REG_SZ /d "1" /f
reg delete "HKLM\SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer" /v "SmartScreenEnabled" /f
reg delete "HKLM\Software\Policies\Microsoft\MicrosoftEdge\PhishingFilter" /v "EnabledV9" /f
reg delete "HKLM\SOFTWARE\Microsoft\Windows NT\CurrentVersion\Image File Execution Options\smartscreen.exe" /f
reg delete "HKLM\SOFTWARE\Microsoft\Windows NT\CurrentVersion\Image File Execution Options\'smartscreen'.exe" /f
