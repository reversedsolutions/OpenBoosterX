:: ======================================================
:: PowerShell Command
:: ======================================================
PowerShell Set-MpPreference -DisableRealtimeMonitoring 1

:: ======================================================
:: Scheduled Tasks (Windows Defender maintenance/scheduled scans)
:: ======================================================
schtasks /change /tn "Microsoft\Windows\Windows Defender\Windows Defender Cache Maintenance" /disable
schtasks /change /tn "Microsoft\Windows\Windows Defender\Windows Defender Cleanup" /disable
schtasks /change /tn "Microsoft\Windows\Windows Defender\Windows Defender Scheduled Scan" /disable
schtasks /change /tn "Microsoft\Windows\Windows Defender\Windows Defender Verification" /disable

:: ======================================================
:: Services and Drivers (start values for Defender‐related services)
:: ======================================================
Reg.exe add "HKLM\SYSTEM\CurrentControlSet\Services\Sense" /v "Start" /t REG_DWORD /d "4" /f
Reg.exe add "HKLM\SYSTEM\CurrentControlSet\Services\MsSecCore" /v "Start" /t REG_DWORD /d "4" /f
Reg.exe add "HKLM\SYSTEM\CurrentControlSet\Services\MsSecFlt" /v "Start" /t REG_DWORD /d "4" /f
Reg.exe add "HKLM\SYSTEM\CurrentControlSet\Services\wscsvc" /v "Start" /t REG_DWORD /d "4" /f
Reg.exe add "HKLM\SYSTEM\CurrentControlSet\Services\SgrmAgent" /v "Start" /t REG_DWORD /d "4" /f
Reg.exe add "HKLM\SYSTEM\CurrentControlSet\Services\SgrmBroker" /v "Start" /t REG_DWORD /d "4" /f
sc stop MDCoreSvc
Reg.exe add "HKLM\SYSTEM\CurrentControlSet\Services\MDCoreSvc" /v "Start" /t REG_DWORD /d "4" /f
sc stop WinDefend
Reg.exe add "HKLM\SYSTEM\CurrentControlSet\Services\WinDefend" /v "Start" /t REG_DWORD /d "4" /f

:: -- WebThreatDefense services/drivers --
for /f %%i in ('reg query "HKLM\SYSTEM\CurrentControlSet\Services" /k /f "webthreatdefsvc" ^| find /i "webthreatdefsvc"') do (reg add "%%i" /v "Start" /t reg_dword /d 4 /f)  > NUL 2>&1
for /f %%i in ('reg query "HKLM\SYSTEM\CurrentControlSet\Services" /k /f "webthreatdefusersvc" ^| find /i "webthreatdefusersvc"') do (reg add "%%i" /v "Start" /t reg_dword /d 4 /f)  > NUL 2>&1

Reg.exe add "HKLM\SOFTWARE\Microsoft\Windows NT\CurrentVersion\Svchost\WebThreatDefense" /v "Start" /t REG_DWORD /d "4" /f

:: ======================================================
:: Run/Startup modifications
:: ======================================================
Reg.exe delete "HKCU\SOFTWARE\Microsoft\Windows\CurrentVersion\Run" /v "Windows Defender" /f
Reg.exe delete "HKLM\SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\StartupApproved\Run" /v "Windows Defender" /f
Reg.exe delete "HKLM\SOFTWARE\Microsoft\Windows\CurrentVersion\Run" /v "WindowsDefender" /f
Reg.exe delete "HKCU\Software\Classes\ms-cxh" /f

:: ======================================================
:: Windows Defender Features
:: ======================================================
Reg.exe add "HKLM\SOFTWARE\Microsoft\Windows Defender\Features" /v "MpPlatformKillbitsFromEngine" /t REG_BINARY /d "0000000000000000" /f
Reg.exe add "HKLM\SOFTWARE\Microsoft\Windows Defender\Features" /v "TamperProtectionSource"            /t REG_DWORD  /d "0" /f
Reg.exe add "HKLM\SOFTWARE\Microsoft\Windows Defender\Features" /v "MpCapability"                     /t REG_BINARY /d "0000000000000000" /f

:: ======================================================
:: Windows Defender Policies (traditional Policies key)
:: ======================================================
Reg.exe add "HKLM\SOFTWARE\Policies\Microsoft\Windows Defender" /v "PUAProtection"                /t REG_DWORD /d "0" /f
Reg.exe add "HKLM\SOFTWARE\Policies\Microsoft\Windows Defender" /v "DisableRoutinelyTakingAction" /t REG_DWORD /d "1" /f
Reg.exe add "HKLM\SOFTWARE\Policies\Microsoft\Windows Defender" /v "ServiceKeepAlive"           /t REG_DWORD /d "0" /f
Reg.exe add "HKLM\SOFTWARE\Policies\Microsoft\Windows Defender" /v "DisableLocalAdminMerge"       /t REG_DWORD /d "1" /f
Reg.exe add "HKLM\SOFTWARE\Policies\Microsoft\Windows Defender" /v "DisableAntiSpyware"           /t REG_DWORD /d "1" /f
Reg.exe add "HKLM\SOFTWARE\Policies\Microsoft\Windows Defender" /v "RandomizeScheduleTaskTimes"   /t REG_DWORD /d "0" /f

:: ======================================================
:: Biometrics
:: ======================================================
Reg.exe add "HKLM\SOFTWARE\Policies\Microsoft\Biometrics\FacialFeatures" /v "EnhancedAntiSpoofing" /t REG_DWORD /d "1" /f

:: ======================================================
:: PolicyManager Default Settings: Defender (HKLM\SOFTWARE\Microsoft\PolicyManager\default\Defender)
:: ======================================================
Reg.exe add "HKLM\SOFTWARE\Microsoft\PolicyManager\default\Defender\AllowIOAVProtection"                   /v "value" /t REG_DWORD /d "0"  /f
Reg.exe add "HKLM\SOFTWARE\Microsoft\PolicyManager\default\Defender\AllowArchiveScanning"                   /v "value" /t REG_DWORD /d "0"  /f
Reg.exe add "HKLM\SOFTWARE\Microsoft\PolicyManager\default\Defender\AllowBehaviorMonitoring"                /v "value" /t REG_DWORD /d "0"  /f
Reg.exe add "HKLM\SOFTWARE\Microsoft\PolicyManager\default\Defender\AllowCloudProtection"                   /v "value" /t REG_DWORD /d "0"  /f
Reg.exe add "HKLM\SOFTWARE\Microsoft\PolicyManager\default\Defender\AllowEmailScanning"                     /v "value" /t REG_DWORD /d "0"  /f
Reg.exe add "HKLM\SOFTWARE\Microsoft\PolicyManager\default\Defender\AllowFullScanOnMappedNetworkDrives"     /v "value" /t REG_DWORD /d "0"  /f
Reg.exe add "HKLM\SOFTWARE\Microsoft\PolicyManager\default\Defender\AllowFullScanRemovableDriveScanning"    /v "value" /t REG_DWORD /d "0"  /f
Reg.exe add "HKLM\SOFTWARE\Microsoft\PolicyManager\default\Defender\AllowIntrusionPreventionSystem"         /v "value" /t REG_DWORD /d "0"  /f
Reg.exe add "HKLM\SOFTWARE\Microsoft\PolicyManager\default\Defender\AllowOnAccessProtection"                /v "value" /t REG_DWORD /d "0"  /f
Reg.exe add "HKLM\SOFTWARE\Microsoft\PolicyManager\default\Defender\AllowRealtimeMonitoring"                /v "value" /t REG_DWORD /d "0"  /f
Reg.exe add "HKLM\SOFTWARE\Microsoft\PolicyManager\default\Defender\AllowScanningNetworkFiles"              /v "value" /t REG_DWORD /d "0"  /f
Reg.exe add "HKLM\SOFTWARE\Microsoft\PolicyManager\default\Defender\AllowScriptScanning"                    /v "value" /t REG_DWORD /d "0"  /f
Reg.exe add "HKLM\SOFTWARE\Microsoft\PolicyManager\default\Defender\AllowUserUIAccess"                      /v "value" /t REG_DWORD /d "0"  /f
Reg.exe add "HKLM\SOFTWARE\Microsoft\PolicyManager\default\Defender\AvgCPULoadFactor"                      /v "value" /t REG_DWORD /d "50" /f
Reg.exe add "HKLM\SOFTWARE\Microsoft\PolicyManager\default\Defender\CheckForSignaturesBeforeRunningScan"   /v "value" /t REG_DWORD /d "0"  /f
Reg.exe add "HKLM\SOFTWARE\Microsoft\PolicyManager\default\Defender\CloudBlockLevel"                     /v "value" /t REG_DWORD /d "0"  /f
Reg.exe add "HKLM\SOFTWARE\Microsoft\PolicyManager\default\Defender\CloudExtendedTimeout"                /v "value" /t REG_DWORD /d "0"  /f
Reg.exe add "HKLM\SOFTWARE\Microsoft\PolicyManager\default\Defender\DaysToRetainCleanedMalware"          /v "value" /t REG_DWORD /d "0"  /f
Reg.exe add "HKLM\SOFTWARE\Microsoft\PolicyManager\default\Defender\DisableCatchupFullScan"              /v "value" /t REG_DWORD /d "1"  /f
Reg.exe add "HKLM\SOFTWARE\Microsoft\PolicyManager\default\Defender\DisableCatchupQuickScan"             /v "value" /t REG_DWORD /d "1"  /f
Reg.exe add "HKLM\SOFTWARE\Microsoft\PolicyManager\default\Defender\EnableControlledFolderAccess"         /v "value" /t REG_DWORD /d "0"  /f
Reg.exe add "HKLM\SOFTWARE\Microsoft\PolicyManager\default\Defender\EnableLowCPUPriority"                 /v "value" /t REG_DWORD /d "1"  /f
Reg.exe add "HKLM\SOFTWARE\Microsoft\PolicyManager\default\Defender\EnableNetworkProtection"              /v "value" /t REG_DWORD /d "0"  /f
Reg.exe add "HKLM\SOFTWARE\Microsoft\PolicyManager\default\Defender\PUAProtection"                       /v "value" /t REG_DWORD /d "0"  /f
Reg.exe add "HKLM\SOFTWARE\Microsoft\PolicyManager\default\Defender\RealTimeScanDirection"               /v "value" /t REG_DWORD /d "0"  /f
Reg.exe add "HKLM\SOFTWARE\Microsoft\PolicyManager\default\Defender\ScanParameter"                       /v "value" /t REG_DWORD /d "2"  /f
Reg.exe add "HKLM\SOFTWARE\Microsoft\PolicyManager\default\Defender\ScheduleScanDay"                     /v "value" /t REG_DWORD /d "0"  /f
Reg.exe add "HKLM\SOFTWARE\Microsoft\PolicyManager\default\Defender\ScheduleScanTime"                    /v "value" /t REG_DWORD /d "0"  /f
Reg.exe add "HKLM\SOFTWARE\Microsoft\PolicyManager\default\Defender\SignatureUpdateInterval"            /v "value" /t REG_DWORD /d "24" /f
Reg.exe add "HKLM\SOFTWARE\Microsoft\PolicyManager\default\Defender\SubmitSamplesConsent"               /v "value" /t REG_DWORD /d "0"  /f


:: ======================================================
:: PolicyManager Default Settings: WebThreatDefense
:: ======================================================
Reg.exe add "HKLM\SOFTWARE\Microsoft\PolicyManager\default\WebThreatDefense\AuditMode"                  /v "value" /t REG_DWORD /d "0" /f
Reg.exe add "HKLM\SOFTWARE\Microsoft\PolicyManager\default\WebThreatDefense\NotifyUnsafeOrReusedPassword" /v "value" /t REG_DWORD /d "0" /f
Reg.exe add "HKLM\SOFTWARE\Microsoft\PolicyManager\default\WebThreatDefense\ServiceEnabled"              /v "value" /t REG_DWORD /d "0" /f

:: ======================================================
:: PolicyManager Default Settings: Security
:: ======================================================
Reg.exe add "HKLM\SOFTWARE\Microsoft\PolicyManager\default\Security\AntiTheftMode"                         /v "value" /t REG_DWORD /d "0" /f
Reg.exe add "HKLM\SOFTWARE\Microsoft\PolicyManager\default\Security\ClearTPMIfNotReady"                    /v "value" /t REG_DWORD /d "0" /f
Reg.exe add "HKLM\SOFTWARE\Microsoft\PolicyManager\default\Security\PreventAutomaticDeviceEncryptionForAzureADJoinedDevices" /v "value" /t REG_DWORD /d "1" /f
Reg.exe add "HKLM\SOFTWARE\Microsoft\PolicyManager\default\Security\RecoveryEnvironmentAuthentication"        /v "value" /t REG_DWORD /d "0" /f
Reg.exe add "HKLM\SOFTWARE\Microsoft\PolicyManager\default\Security\RequireDeviceEncryption"                /v "value" /t REG_DWORD /d "0" /f
Reg.exe add "HKLM\SOFTWARE\Microsoft\PolicyManager\default\Security\RequireProvisioningPackageSignature"      /v "value" /t REG_DWORD /d "0" /f
Reg.exe add "HKLM\SOFTWARE\Microsoft\PolicyManager\default\Security\RequireRetrieveHealthCertificateOnBoot"   /v "value" /t REG_DWORD /d "0" /f

:: ======================================================
:: Microsoft Antimalware settings
:: ======================================================
Reg.exe add "HKLM\SOFTWARE\Policies\Microsoft\Microsoft Antimalware" /v "ServiceKeepAlive"           /t REG_DWORD /d "0" /f
Reg.exe add "HKLM\SOFTWARE\Policies\Microsoft\Microsoft Antimalware" /v "AllowFastServiceStartup"       /t REG_DWORD /d "0" /f
Reg.exe add "HKLM\SOFTWARE\Policies\Microsoft\Microsoft Antimalware" /v "DisableRoutinelyTakingAction"   /t REG_DWORD /d "1" /f
Reg.exe add "HKLM\SOFTWARE\Policies\Microsoft\Microsoft Antimalware" /v "DisableAntiSpyware"           /t REG_DWORD /d "1" /f
Reg.exe add "HKLM\SOFTWARE\Policies\Microsoft\Microsoft Antimalware" /v "DisableAntiVirus"             /t REG_DWORD /d "1" /f
Reg.exe add "HKLM\SOFTWARE\Policies\Microsoft\Microsoft Antimalware\SpyNet" /v "SpyNetReporting"            /t REG_DWORD /d "0" /f
Reg.exe add "HKLM\SOFTWARE\Policies\Microsoft\Microsoft Antimalware\SpyNet" /v "LocalSettingOverrideSpyNetReporting" /t REG_DWORD /d "0" /f

:: ======================================================
:: Windows Defender Reporting (legacy Policies key)
:: ======================================================
Reg.exe add "HKLM\SOFTWARE\Policies\Microsoft\Windows Defender\Reporting" /v "DisableEnhancedNotifications" /t REG_DWORD /d "1" /f
Reg.exe add "HKLM\SOFTWARE\Policies\Microsoft\Windows Defender\Reporting" /v "DisableGenericRePorts"          /t REG_DWORD /d "1" /f
Reg.exe add "HKLM\SOFTWARE\Policies\Microsoft\Windows Defender\Reporting" /v "WppTracingLevel"                /t REG_DWORD /d "0" /f
Reg.exe add "HKLM\SOFTWARE\Policies\Microsoft\Windows Defender\Reporting" /v "WppTracingComponents"           /t REG_DWORD /d "0" /f

:: ======================================================
:: Windows Defender Security Center (Policies branch)
:: ======================================================
Reg.exe add "HKLM\SOFTWARE\Policies\Microsoft\Windows Defender Security Center\App and Browser protection" /v "UILockdown" /t REG_DWORD /d "1" /f
Reg.exe add "HKLM\SOFTWARE\Policies\Microsoft\Windows Defender Security Center\Virus and threat protection" /v "UILockdown" /t REG_DWORD /d "1" /f

Reg.exe add "HKLM\SOFTWARE\Policies\Microsoft\Windows Defender Security Center\Notifications"                   /v "DisableEnhancedNotifications" /t REG_DWORD /d "1" /f
Reg.exe add "HKLM\SOFTWARE\Policies\Microsoft\Windows Defender Security Center\Notifications"                   /v "DisableNotifications"         /t REG_DWORD /d "1" /f
Reg.exe add "HKCU\Software\Microsoft\Windows Defender Security Center\Account protection"                       /v "DisableNotifications"         /t REG_DWORD /d "1" /f
Reg.exe add "HKLM\SOFTWARE\Policies\Microsoft\Windows Defender Security Center\App and Browser protection"      /v "DisallowExploitProtectionOverride" /t REG_DWORD /d "1" /f

:: ======================================================
:: Windows Security Center (Microsoft Security Center)
:: ======================================================
Reg.exe add "HKLM\SOFTWARE\Microsoft\Security Center" /v "FirewallDisableNotify" /t REG_DWORD /d "1" /f
Reg.exe add "HKLM\SOFTWARE\Microsoft\Security Center" /v "UpdatesDisableNotify"    /t REG_DWORD /d "1" /f


sc stop MDCoreSvc
Reg.exe add "HKLM\SYSTEM\CurrentControlSet\Services\MDCoreSvc" /v "Start" /t REG_DWORD /d "4" /f
sc stop WinDefend
Reg.exe add "HKLM\SYSTEM\CurrentControlSet\Services\WinDefend" /v "Start" /t REG_DWORD /d "4" /f
