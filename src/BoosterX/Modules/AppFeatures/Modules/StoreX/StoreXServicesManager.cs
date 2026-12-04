using System.Collections.Generic;
using BoosterX.Modules.Tweaking.Modules.WinServices;
using Material.Icons;

namespace BoosterX.Modules.AppFeatures.Modules.StoreX;

public sealed class StoreXServicesManager
{
	public static readonly WinServicesCatalog.IsRedItem IsRedItem;

	public static readonly WinServicesCatalog.IsRedItem IsRedItem2;

	public static readonly WinServicesCatalog.IsRedItem IsRedItem3;

	public static readonly WinServicesCatalog.IsRedItem IsRedItem4;

	public static readonly WinServicesCatalog.IsRedItem IsRedItem5;

	public static readonly WinServicesCatalog.IsRedItem IsRedItem6;

	public static readonly WinServicesCatalog.IsRedItem IsRedItem7;

	public static readonly WinServicesCatalog.IsRedItem IsRedItem8;

	public static readonly WinServicesCatalog.IsRedItem IsRedItem9;

	public static readonly WinServicesCatalog.IsRedItem IsRedItem10;

	public static readonly WinServicesCatalog.IsRedItem IsRedItem11;

	public static readonly WinServicesCatalog.IsRedItem IsRedItem12;

	public static readonly WinServicesCatalog.IsRedItem IsRedItem13;

	public static readonly WinServicesCatalog.IsRedItem IsRedItem14;

	public static readonly WinServicesCatalog.IsRedItem IsRedItem15;

	public static readonly WinServicesCatalog.IsRedItem IsRedItem16;

	public static readonly WinServicesCatalog.IsRedItem IsRedItem17;

	public static readonly WinServicesCatalog.IsRedItem IsRedItem18;

	public static readonly WinServicesCatalog.IsRedItem IsRedItem19;

	public static readonly WinServicesCatalog.IsRedItem IsRedItem20;

	public static readonly WinServicesCatalog.IsRedItem IsRedItem21;

	public static readonly WinServicesCatalog.IsRedItem IsRedItem22;

	public static readonly WinServicesCatalog.IsRedItem IsRedItem23;

	public static readonly WinServicesCatalog.IsRedItem IsRedItem24;

	public static readonly WinServicesCatalog.IsRedItem IsRedItem25;

	public static readonly WinServicesCatalog.IsRedItem IsRedItem26;

	public static readonly WinServicesCatalog.IsRedItem IsRedItem27;

	public static readonly WinServicesCatalog.IsRedItem IsRedItem28;

	public static readonly WinServicesCatalog.IsRedItem IsRedItem29;

	public static readonly WinServicesCatalog.IsRedItem IsRedItem30;

	public static readonly WinServicesCatalog.IsRedItem IsRedItem31;

	public static readonly WinServicesCatalog.IsRedItem IsRedItem32;

	public static readonly WinServicesCatalog.IsRedItem IsRedItem33;

	public static readonly WinServicesCatalog.IsRedItem IsRedItem34;

	public static readonly WinServicesCatalog.IsRedItem IsRedItem35;

	public static readonly WinServicesCatalog.IsRedItem IsRedItem36;

	public static readonly WinServicesCatalog.IsRedItem IsRedItem37;

	public static readonly WinServicesCatalog.IsRedItem IsRedItem38;

	static StoreXServicesManager()
	{
		WinServicesCatalog.IsRedItem isRedItem = new WinServicesCatalog.IsRedItem();
		isRedItem.Icon = MaterialIconKind.Apps;
		isRedItem.SetText("storeXRequiredServices");
		isRedItem.Services = new List<string> { "ClipSVC", "BFE", "mpssvc", "LicenseManager" };
		IsRedItem = isRedItem;
		WinServicesCatalog.IsRedItem isRedItem2 = new WinServicesCatalog.IsRedItem();
		isRedItem2.Icon = MaterialIconKind.Printer;
		isRedItem2.IsRed = false;
		isRedItem2.SetText("printAndScannerServices");
		isRedItem2.Services = new List<string> { "PrintNotify", "Spooler", "PrintWorkflowUserSvc", "McpManagementService", "stisvc", "WiaRpc", "Fax", "TapiSrv", "WBPrinter", "PrintScanBrokerService" };
		IsRedItem2 = isRedItem2;
		WinServicesCatalog.IsRedItem isRedItem3 = new WinServicesCatalog.IsRedItem();
		isRedItem3.Icon = MaterialIconKind.DesktopClassic;
		isRedItem3.IsRed = false;
		isRedItem3.SetText("hypervServices");
		isRedItem3.Services = new List<string> { "HvHost", "vmicguestinterface", "vmicheartbeat", "vmickvpexchange", "vmicrdv", "vmicshutdown", "vmictimesync", "vmicvmsession", "vmicvss" };
		IsRedItem3 = isRedItem3;
		WinServicesCatalog.IsRedItem isRedItem4 = new WinServicesCatalog.IsRedItem();
		isRedItem4.Icon = MaterialIconKind.Wifi;
		isRedItem4.IsRed = true;
		isRedItem4.SetText("wifiServices");
		isRedItem4.Services = new List<string> { "WlanSvc", "vwifibus", "wdiwifi", "WinHttpAutoProxySvc", "Wcmsvc" };
		IsRedItem4 = isRedItem4;
		WinServicesCatalog.IsRedItem isRedItem5 = new WinServicesCatalog.IsRedItem();
		isRedItem5.Icon = MaterialIconKind.Bluetooth;
		isRedItem5.IsRed = false;
		isRedItem5.SetText("bluetoothServices");
		isRedItem5.Services = new List<string> { "BluetoothUserService", "BthAvctpSvc", "bthserv", "BTAGService", "NcbService", "DeviceAssociationService", "DsmSvc" };
		IsRedItem5 = isRedItem5;
		WinServicesCatalog.IsRedItem isRedItem6 = new WinServicesCatalog.IsRedItem();
		isRedItem6.Icon = MaterialIconKind.LockOutline;
		isRedItem6.IsRed = false;
		isRedItem6.SetText("encryptServices");
		isRedItem6.Services = new List<string> { "BDESVC", "EFS" };
		IsRedItem6 = isRedItem6;
		WinServicesCatalog.IsRedItem isRedItem7 = new WinServicesCatalog.IsRedItem();
		isRedItem7.Icon = MaterialIconKind.LockOutline;
		isRedItem7.IsRed = false;
		isRedItem7.SetText("bufferServices");
		isRedItem7.Services = new List<string> { "cbdhsvc", "TokenBroker", "EFS" };
		IsRedItem7 = isRedItem7;
		WinServicesCatalog.IsRedItem isRedItem8 = new WinServicesCatalog.IsRedItem();
		isRedItem8.Icon = MaterialIconKind.Apps;
		isRedItem8.IsRed = false;
		isRedItem8.SetText("storeServices");
		isRedItem8.Services = new List<string>
		{
			"ClipSVC", "BFE", "mpssvc", "InstallService", "PushToInstall", "VaultSvc", "StorSvc", "TokenBroker", "wlidsvc", "UserDataSvc",
			"UnistoreSvc"
		};
		IsRedItem8 = isRedItem8;
		WinServicesCatalog.IsRedItem isRedItem9 = new WinServicesCatalog.IsRedItem();
		isRedItem9.Icon = MaterialIconKind.MicrosoftWindows;
		isRedItem9.IsRed = false;
		isRedItem9.SetText("microsoftAccountServices");
		isRedItem9.Services = new List<string> { "VaultSvc", "wlidsvc", "TokenBroker" };
		IsRedItem9 = isRedItem9;
		WinServicesCatalog.IsRedItem isRedItem10 = new WinServicesCatalog.IsRedItem();
		isRedItem10.Icon = MaterialIconKind.DeleteOutline;
		isRedItem10.IsRed = false;
		isRedItem10.SetText("uselessServices");
		isRedItem10.Services = new List<string>
		{
			"AssignedAccessManagerSvc", "AppReadiness", "ScDeviceEnum", "RetailDemo", "TrkWks", "ALG", "AxInstSV", "CertPropSvc", "DevQueryBroker", "FontCache",
			"FontCache3.0.0.0", "IpxlatCfgSvc", "MapsBroker", "perceptionsimulation", "spectrum", "PhoneSvc", "PNRPAutoReg", "RmSvc", "WpnUserService", "RpcLocator",
			"SCPolicySvc", "SmsRouter", "SNMPTRAP", "TieringEngineService", "wcncsvc", "WEPHOSTSVC", "wercplsupport", "WpcMonSvc", "WpnService", "CDPUserSvc",
			"PimIndexMaintenanceSvc", "SEMgrSvc", "autotimesvc", "KtmRm", "SensorDataService", "SensorService", "SensrSvc", "WalletService", "Beep", "tcpipreg",
			"PCManager Service Store", "NahimicService", "lfsvc"
		};
		IsRedItem10 = isRedItem10;
		WinServicesCatalog.IsRedItem isRedItem11 = new WinServicesCatalog.IsRedItem();
		isRedItem11.Icon = MaterialIconKind.SecurityNetwork;
		isRedItem11.IsRed = false;
		isRedItem11.SetText("firewallServices");
		isRedItem11.Services = new List<string> { "BFE", "mpssvc" };
		IsRedItem11 = isRedItem11;
		WinServicesCatalog.IsRedItem isRedItem12 = new WinServicesCatalog.IsRedItem();
		isRedItem12.Icon = MaterialIconKind.Vpn;
		isRedItem12.IsRed = false;
		isRedItem12.SetText("vpnOrProxyServices");
		isRedItem12.Services = new List<string> { "SstpSvc", "IKEEXT", "RasMan", "PolicyAgent", "WinHttpAutoProxySvc" };
		IsRedItem12 = isRedItem12;
		WinServicesCatalog.IsRedItem isRedItem13 = new WinServicesCatalog.IsRedItem();
		isRedItem13.Icon = MaterialIconKind.VirtualReality;
		isRedItem13.IsRed = false;
		isRedItem13.SetText("virtualRealityServices");
		isRedItem13.Services = new List<string> { "MixedRealityOpenXRSvc", "SharedRealitySvc", "VacSvc" };
		IsRedItem13 = isRedItem13;
		WinServicesCatalog.IsRedItem isRedItem14 = new WinServicesCatalog.IsRedItem();
		isRedItem14.Icon = MaterialIconKind.Lan;
		isRedItem14.IsRed = false;
		isRedItem14.SetText("localNetworkServices");
		isRedItem14.Services = new List<string>
		{
			"LanmanServer", "lmhosts", "workfolderssvc", "fdPHost", "AppMgmt", "CscService", "dot3svc", "lltdsvc", "MSDTC", "p2pimsvc",
			"p2psvc", "PeerDistSvc", "QWAVE", "SEMgrSvc", "SharedAccess", "SSDPSRV", "Browser", "upnphost", "Wecsvc", "WinRM",
			"WMPNetworkSvc", "AJRouter", "NetBT"
		};
		IsRedItem14 = isRedItem14;
		WinServicesCatalog.IsRedItem isRedItem15 = new WinServicesCatalog.IsRedItem();
		isRedItem15.Icon = MaterialIconKind.LanConnect;
		isRedItem15.IsRed = false;
		isRedItem15.SetText("remoteControlServices");
		isRedItem15.Services = new List<string> { "UmRdpService", "RasAuto", "EntAppSvc", "SessionEnv", "Eaphost", "WebClient" };
		IsRedItem15 = isRedItem15;
		WinServicesCatalog.IsRedItem isRedItem16 = new WinServicesCatalog.IsRedItem();
		isRedItem16.Icon = MaterialIconKind.CogPlay;
		isRedItem16.IsRed = false;
		isRedItem16.SetText("diagnosisServices");
		isRedItem16.Services = new List<string>
		{
			"pla", "TroubleshootingSvc", "WerSvc", "DPS", "diagnosticshub.standardcollector.service", "CDPSvc", "WdiServiceHost", "WdiSystemHost", "wmiApSrv", "SgrmBroker",
			"dam", "GpuEnergyDrv"
		};
		IsRedItem16 = isRedItem16;
		WinServicesCatalog.IsRedItem isRedItem17 = new WinServicesCatalog.IsRedItem();
		isRedItem17.Icon = MaterialIconKind.ArchiveArrowDownOutline;
		isRedItem17.IsRed = false;
		isRedItem17.SetText("archiveAndRestoreWindowsServices");
		isRedItem17.Services = new List<string> { "SDRSVC", "swprv", "VSS", "wbengine", "fhsvc" };
		IsRedItem17 = isRedItem17;
		WinServicesCatalog.IsRedItem isRedItem18 = new WinServicesCatalog.IsRedItem();
		isRedItem18.Icon = MaterialIconKind.Fingerprint;
		isRedItem18.IsRed = true;
		isRedItem18.SetText("passwordBiometryServices");
		isRedItem18.Services = new List<string> { "NgcSvc", "KeyIso", "NgcCtnrSvc", "NaturalAuthentication", "WbioSrvc" };
		IsRedItem18 = isRedItem18;
		WinServicesCatalog.IsRedItem isRedItem19 = new WinServicesCatalog.IsRedItem();
		isRedItem19.Icon = MaterialIconKind.Fingerprint;
		isRedItem19.IsRed = true;
		isRedItem19.SetText("passwordBiometryServices");
		isRedItem19.Services = new List<string> { "NgcSvc", "NgcCtnrSvc", "NaturalAuthentication", "WbioSrvc" };
		IsRedItem19 = isRedItem19;
		WinServicesCatalog.IsRedItem isRedItem20 = new WinServicesCatalog.IsRedItem();
		isRedItem20.Icon = MaterialIconKind.MicrosoftXbox;
		isRedItem20.IsRed = false;
		isRedItem20.SetText("xboxServices");
		isRedItem20.Services = new List<string> { "IKEEXT", "iphlpsvc", "DeviceAssociationBrokerSvc", "XblAuthManager", "XblGameSave", "XboxNetApiSvc", "xbgm", "XboxGipSvc", "TokenBroker" };
		IsRedItem20 = isRedItem20;
		WinServicesCatalog.IsRedItem isRedItem21 = new WinServicesCatalog.IsRedItem();
		isRedItem21.Icon = MaterialIconKind.FolderMultipleImage;
		isRedItem21.IsRed = false;
		isRedItem21.SetText("windowsMediaPlayerServices");
		isRedItem21.Services = new List<string> { "WMPNetworkSvc", "WPDBusEnum" };
		IsRedItem21 = isRedItem21;
		WinServicesCatalog.IsRedItem isRedItem22 = new WinServicesCatalog.IsRedItem();
		isRedItem22.Icon = MaterialIconKind.Compare;
		isRedItem22.IsRed = false;
		isRedItem22.SetText("themesService");
		isRedItem22.Services = new List<string> { "Themes" };
		IsRedItem22 = isRedItem22;
		WinServicesCatalog.IsRedItem isRedItem23 = new WinServicesCatalog.IsRedItem();
		isRedItem23.Icon = MaterialIconKind.Harddisk;
		isRedItem23.IsRed = false;
		isRedItem23.SetText("sysmainServices");
		isRedItem23.Services = new List<string> { "SysMain", "svsvc" };
		IsRedItem23 = isRedItem23;
		WinServicesCatalog.IsRedItem isRedItem24 = new WinServicesCatalog.IsRedItem();
		isRedItem24.Icon = MaterialIconKind.FileCertificate;
		isRedItem24.IsRed = false;
		isRedItem24.SetText("indexServices");
		isRedItem24.Services = new List<string> { "WSearch" };
		IsRedItem24 = isRedItem24;
		WinServicesCatalog.IsRedItem isRedItem25 = new WinServicesCatalog.IsRedItem();
		isRedItem25.Icon = MaterialIconKind.TimerSyncOutline;
		isRedItem25.IsRed = false;
		isRedItem25.SetText("wisvcService");
		isRedItem25.Services = new List<string> { "wisvc" };
		IsRedItem25 = isRedItem25;
		WinServicesCatalog.IsRedItem isRedItem26 = new WinServicesCatalog.IsRedItem();
		isRedItem26.Icon = MaterialIconKind.UsbPort;
		isRedItem26.IsRed = false;
		isRedItem26.SetText("shellHWDetectionService");
		isRedItem26.Services = new List<string> { "ShellHWDetection" };
		IsRedItem26 = isRedItem26;
		WinServicesCatalog.IsRedItem isRedItem27 = new WinServicesCatalog.IsRedItem();
		isRedItem27.Icon = MaterialIconKind.UsbFlashDriveOutline;
		isRedItem27.IsRed = false;
		isRedItem27.SetText("WwanSvcService");
		isRedItem27.Services = new List<string> { "WwanSvc" };
		IsRedItem27 = isRedItem27;
		WinServicesCatalog.IsRedItem isRedItem28 = new WinServicesCatalog.IsRedItem();
		isRedItem28.Icon = MaterialIconKind.FileCompare;
		isRedItem28.IsRed = false;
		isRedItem28.SetText("PcaSvcService");
		isRedItem28.Services = new List<string> { "PcaSvc" };
		IsRedItem28 = isRedItem28;
		WinServicesCatalog.IsRedItem isRedItem29 = new WinServicesCatalog.IsRedItem();
		isRedItem29.Icon = MaterialIconKind.WifiArrowUpDown;
		isRedItem29.IsRed = false;
		isRedItem29.SetText("DusmSvcService");
		isRedItem29.Services = new List<string> { "DusmSvc" };
		IsRedItem29 = isRedItem29;
		WinServicesCatalog.IsRedItem isRedItem30 = new WinServicesCatalog.IsRedItem();
		isRedItem30.Icon = MaterialIconKind.HarddiskPlus;
		isRedItem30.IsRed = false;
		isRedItem30.SetText("defragsvcService");
		isRedItem30.Services = new List<string> { "defragsvc" };
		IsRedItem30 = isRedItem30;
		WinServicesCatalog.IsRedItem isRedItem31 = new WinServicesCatalog.IsRedItem();
		isRedItem31.Icon = MaterialIconKind.WeatherCloudyClock;
		isRedItem31.IsRed = false;
		isRedItem31.SetText("W32TimeService");
		isRedItem31.Services = new List<string> { "W32Time" };
		IsRedItem31 = isRedItem31;
		WinServicesCatalog.IsRedItem isRedItem32 = new WinServicesCatalog.IsRedItem();
		isRedItem32.Icon = MaterialIconKind.CellphoneLink;
		isRedItem32.IsRed = false;
		isRedItem32.SetText("DeviceAssociationService");
		isRedItem32.Services = new List<string> { "DeviceAssociationService" };
		IsRedItem32 = isRedItem32;
		WinServicesCatalog.IsRedItem isRedItem33 = new WinServicesCatalog.IsRedItem();
		isRedItem33.Icon = MaterialIconKind.WeatherSunsetUp;
		isRedItem33.IsRed = false;
		isRedItem33.SetText("DisplayEnhancementService");
		isRedItem33.Services = new List<string> { "DisplayEnhancementService" };
		IsRedItem33 = isRedItem33;
		WinServicesCatalog.IsRedItem isRedItem34 = new WinServicesCatalog.IsRedItem();
		isRedItem34.Icon = MaterialIconKind.CloudDownloadOutline;
		isRedItem34.IsRed = false;
		isRedItem34.SetText("DsmSvcService");
		isRedItem34.Services = new List<string> { "DsmSvc" };
		IsRedItem34 = isRedItem34;
		WinServicesCatalog.IsRedItem isRedItem35 = new WinServicesCatalog.IsRedItem();
		isRedItem35.Icon = MaterialIconKind.Webcam;
		isRedItem35.IsRed = false;
		isRedItem35.SetText("FrameServerService");
		isRedItem35.Services = new List<string> { "FrameServer" };
		IsRedItem35 = isRedItem35;
		WinServicesCatalog.IsRedItem isRedItem36 = new WinServicesCatalog.IsRedItem();
		isRedItem36.Icon = MaterialIconKind.KeyboardSettingsOutline;
		isRedItem36.IsRed = true;
		isRedItem36.SetText("hidservService");
		isRedItem36.Services = new List<string> { "hidserv" };
		IsRedItem36 = isRedItem36;
		WinServicesCatalog.IsRedItem isRedItem37 = new WinServicesCatalog.IsRedItem();
		isRedItem37.Icon = MaterialIconKind.TranslateVariant;
		isRedItem37.IsRed = false;
		isRedItem37.SetText("LxpSvcService");
		isRedItem37.Services = new List<string> { "LxpSvc" };
		IsRedItem37 = isRedItem37;
		WinServicesCatalog.IsRedItem isRedItem38 = new WinServicesCatalog.IsRedItem();
		isRedItem38.Icon = MaterialIconKind.ContentSaveAll;
		isRedItem38.IsRed = false;
		isRedItem38.SetText("smphostService");
		isRedItem38.Services = new List<string> { "smphost" };
		IsRedItem38 = isRedItem38;
	}
}
