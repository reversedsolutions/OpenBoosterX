Reg.exe add "HKLM\SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\StartupApproved\Run" /v "SecurityHealth" /t REG_BINARY /d "040000000000000000000000" /f
Reg.exe add "HKLM\SOFTWARE\Microsoft\Windows\CurrentVersion\Run"             /v "SecurityHealth" /t REG_EXPAND_SZ /d "%%windir%%\system32\SecurityHealthSystray.exe" /f
Reg.exe add "HKLM\SYSTEM\CurrentControlSet\Services\SecurityHealthService" /v "Start" /t REG_DWORD /d "2" /f

set "folder=C:\Windows\System32\SecurityHealth"

set "latestVersion="

for /d %%D in ("%folder%\*") do (
    set "currentVersion=%%~nxD"
    if "!latestVersion!" == "" (
        set "latestVersion=!currentVersion!"
    ) else (
        if "!currentVersion!" GTR "!latestVersion!" (
            set "latestVersion=!currentVersion!"
        )
    )
)

if defined latestVersion (
    reg.exe add "HKLM\SOFTWARE\Microsoft\Windows Security Health\Platform" /v "CoreLocation" /t REG_SZ /d "%folder%\!latestVersion!" /f