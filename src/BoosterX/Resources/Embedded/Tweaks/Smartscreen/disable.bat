TASKKILL /IM smartscreen.exe /F
REN C:\Windows\System32\smartscreen.exe smartscreenx.exe
TASKKILL /IM smartscreen.exe /F
REN C:\Windows\SysWOW64\smartscreen.exe smartscreenx.exe
TASKKILL /IM smartscreen.exe /F
REN C:\Windows\System32\smartscreen.dll smartscreenx.dll
TASKKILL /IM smartscreen.exe /F
REN C:\Windows\SysWOW64\smartscreen.dll smartscreenx.dll
TASKKILL /IM smartscreen.exe /F

del /f C:\Windows\SysWOW64\smartscreen.exe
del /f C:\Windows\SysWOW64\smartscreen.dll
del /f C:\Windows\System32\smartscreen.exe
del /f C:\Windows\System32\smartscreen.dll

reg add "HKLM\Software\Policies\Microsoft\MicrosoftEdge\PhishingFilter" /v "EnabledV9" /t REG_DWORD /d 0 /f
Reg.exe add "HKLM\SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer" /v "SmartScreenEnabled" /t REG_SZ /d "Off" /f
Reg.exe add "HKEY_CURRENT_USER\Software\Microsoft\Edge\SmartScreenEnabled" /v "SmartScreenEnabled" /t REG_SZ /d "Off" /f
Reg.exe add "HKCU\Software\Microsoft\Edge\SmartScreenEnabled" /v "(Default)" /t REG_SZ /d "0" /f