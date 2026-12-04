using System;
using System.Collections.Generic;
using System.Windows.Media;
using BoosterX.Modules.Common.Utils.UI;
using Material.Icons;

namespace BoosterX.Core;

public sealed class CoreItem19
{
	public sealed class NameItem : ObservableViewModelBase
	{
		public string Name { get; }

		public MaterialIconKind Icon { get; }

		public SolidColorBrush Color { get; }

		public string CategoryName { get; }

		public KeyItem Category { get; private set; }

		public string CategoryKey
		{
			get
			{
				KeyItem category = Category;
				string text;
				if (category != null)
				{
					text = category.Key;
					if (text != null)
					{
						goto IL_001c;
					}
				}
				text = CategoryName;
				goto IL_001c;
				IL_001c:
				return text;
			}
		}

		public NameItem(string value, MaterialIconKind materialIconKind, SolidColorBrush brush, string text3 = null)
		{
			Name = value;
			Icon = materialIconKind;
			Color = brush;
			CategoryName = text3;
		}

		internal void SetCategory(KeyItem keyItem)
		{
			Category = keyItem;
			OnPropertyChanged("Category");
			OnPropertyChanged("CategoryKey");
		}
	}

	public sealed class CategoriesItem
	{
		private readonly Dictionary<string, KeyItem> _categories = new Dictionary<string, KeyItem>(StringComparer.OrdinalIgnoreCase)
		{
			["ProblemCategorySystem"] = new KeyItem("ProblemCategorySystem", MaterialIconKind.MicrosoftWindows),
			["ProblemCategorySecurity"] = new KeyItem("ProblemCategorySecurity", MaterialIconKind.ShieldCheck),
			["ProblemCategoryNetworking"] = new KeyItem("ProblemCategoryNetworking", MaterialIconKind.AccessPointNetwork),
			["ProblemCategoryUpdates"] = new KeyItem("ProblemCategoryUpdates", MaterialIconKind.Update),
			["ProblemCategoryStorage"] = new KeyItem("ProblemCategoryStorage", MaterialIconKind.Harddisk),
			["ProblemCategoryDisplay"] = new KeyItem("ProblemCategoryDisplay", MaterialIconKind.Monitor),
			["ProblemCategoryAudio"] = new KeyItem("ProblemCategoryAudio", MaterialIconKind.VolumeHigh),
			["ProblemCategoryGaming"] = new KeyItem("ProblemCategoryGaming", MaterialIconKind.GamepadVariant),
			["ProblemCategoryApplications"] = new KeyItem("ProblemCategoryApplications", MaterialIconKind.ApplicationCog),
			["ProblemCategoryVirtualization"] = new KeyItem("ProblemCategoryVirtualization", MaterialIconKind.VirtualReality),
			["ProblemCategoryDevices"] = new KeyItem("ProblemCategoryDevices", MaterialIconKind.UsbPort),
			["ProblemCategoryOther"] = new KeyItem("ProblemCategoryOther", MaterialIconKind.CubeOutline)
		};

		private readonly Dictionary<string, NameItem> _cache = new Dictionary<string, NameItem>(StringComparer.OrdinalIgnoreCase);

		private readonly List<NameItem> _list = new List<NameItem>
		{
			new NameItem("WBOneDriveDesktop", MaterialIconKind.FolderAlert, VisualUtils.redColor, "ProblemCategoryStorage")
		};

		private readonly List<NameItem> _list2 = new List<NameItem>(204)
		{
			new NameItem("WBWebThreatDefense", MaterialIconKind.ShieldCheck, VisualUtils.mainColor, "ProblemCategorySecurity"),
			new NameItem("WBZeroTrustDns", MaterialIconKind.ServerSecurity, VisualUtils.mainColor, "ProblemCategoryNetworking"),
			new NameItem("WBHotpatchMonitoring", MaterialIconKind.Update, VisualUtils.mainColor, "ProblemCategoryUpdates"),
			new NameItem("WBDeclaredConfiguration", MaterialIconKind.ApplicationCog, VisualUtils.mainColor, "ProblemCategorySystem"),
			new NameItem("WBNetworkState", MaterialIconKind.Network, VisualUtils.mainColor, "ProblemCategoryNetworking"),
			new NameItem("WBNetworkFiles", MaterialIconKind.FolderSync, VisualUtils.mainColor, "ProblemCategoryNetworking"),
			new NameItem("WBHttpServices", MaterialIconKind.Web, VisualUtils.mainColor, "ProblemCategoryNetworking"),
			new NameItem("WBBackgroundTasks", MaterialIconKind.ApplicationCog, VisualUtils.yellowColor, "ProblemCategoryApplications"),
			new NameItem("WBScheduledTasks", MaterialIconKind.ClockFast, VisualUtils.yellowColor, "ProblemCategorySystem"),
			new NameItem("WBUsbControllers", MaterialIconKind.UsbPort, VisualUtils.redColor, "ProblemCategoryDevices"),
			new NameItem("WBIsolatedEnvironments", MaterialIconKind.CubeOutline, VisualUtils.mainColor, "ProblemCategoryVirtualization"),
			new NameItem("WBEapAuthentication", MaterialIconKind.LockOutline, VisualUtils.mainColor, "ProblemCategorySecurity"),
			new NameItem("WBWired8021X", MaterialIconKind.ServerNetwork, VisualUtils.mainColor, "ProblemCategoryNetworking"),
			new NameItem("WBSmbSharing", MaterialIconKind.ServerNetwork, VisualUtils.mainColor, "ProblemCategoryNetworking"),
			new NameItem("WBNetbiosNames", MaterialIconKind.Network, VisualUtils.mainColor, "ProblemCategoryNetworking"),
			new NameItem("WBInternetSharing", MaterialIconKind.AccessPointNetwork, VisualUtils.mainColor, "ProblemCategoryNetworking"),
			new NameItem("WBDistributedTransactions", MaterialIconKind.DatabaseSync, VisualUtils.mainColor, "ProblemCategoryApplications"),
			new NameItem("WBIpsec", MaterialIconKind.ShieldKey, VisualUtils.mainColor, "ProblemCategoryNetworking"),
			new NameItem("WBRemoteAccessConnections", MaterialIconKind.RemoteDesktop, VisualUtils.mainColor, "ProblemCategoryNetworking"),
			new NameItem("WB25022503", MaterialIconKind.FileDocumentAlert, VisualUtils.redColor, "ProblemCategorySystem"),
			new NameItem("WB25022503Desc", MaterialIconKind.FileDocumentAlert, VisualUtils.redColor, "ProblemCategorySystem"),
			new NameItem("WB0x80004002", MaterialIconKind.FileDocumentAlert, VisualUtils.mainColor, "ProblemCategorySystem"),
			new NameItem("WBBluetoothHandsFree", MaterialIconKind.BluetoothAudio, VisualUtils.mainColor, "ProblemCategoryDevices"),
			new NameItem("WBDiskIcons", MaterialIconKind.MicrosoftWindows, VisualUtils.mainColor, "ProblemCategorySystem"),
			new NameItem("WBOneDriveDesktop", MaterialIconKind.FolderAlert, VisualUtils.redColor, "ProblemCategoryApplications"),
			new NameItem("WBAllJoyn (virtual network for smart devices)", MaterialIconKind.AccessPointNetwork, VisualUtils.mainColor, "ProblemCategoryNetworking"),
			new NameItem("WBAboutProgramInSettings", MaterialIconKind.SyncCircle, VisualUtils.mainColor, "ProblemCategorySystem"),
			new NameItem("WBUpdatesFull", MaterialIconKind.Information, VisualUtils.mainColor, "ProblemCategoryUpdates"),
			new NameItem("WBMicrosoftStoreFullRepair", MaterialIconKind.Store, VisualUtils.mainColor, "ProblemCategoryApplications"),
			new NameItem("WBMicrosoftStoreInstall", MaterialIconKind.Store, VisualUtils.mainColor, "ProblemCategoryApplications"),
			new NameItem("WBInternetShortCut", MaterialIconKind.GamepadCircle, VisualUtils.mainColor, "ProblemCategoryNetworking"),
			new NameItem("WBMetaLink", MaterialIconKind.Link, VisualUtils.mainColor, "ProblemCategoryNetworking"),
			new NameItem("WBEAGamesLaunch", MaterialIconKind.AlertCircleOutline, VisualUtils.redColor, "ProblemCategoryGaming"),
			new NameItem("WBWSL2", MaterialIconKind.Ubuntu, VisualUtils.yellowColor, "ProblemCategoryVirtualization"),
			new NameItem("WBWSL3", MaterialIconKind.Ubuntu, VisualUtils.yellowColor, "ProblemCategoryVirtualization"),
			new NameItem("WBPatchedWindowsLoaderEAC", MaterialIconKind.AlertCircle, VisualUtils.redColor, "ProblemCategoryGaming"),
			new NameItem("WBNotificationsWindows10", MaterialIconKind.Bell, VisualUtils.redColor, "ProblemCategorySystem"),
			new NameItem("WBNvidia3DAccessError", MaterialIconKind.ExpansionCard, VisualUtils.mainColor, "ProblemCategoryDisplay"),
			new NameItem("WBBatteryInSettings", MaterialIconKind.Battery, VisualUtils.mainColor, "ProblemCategorySystem"),
			new NameItem("WBMailWindows", MaterialIconKind.Mail, VisualUtils.mainColor, "ProblemCategoryApplications"),
			new NameItem("WBNvidiaApp", MaterialIconKind.ExpansionCard, VisualUtils.yellowColor, "ProblemCategoryApplications"),
			new NameItem("WBRDPWrapper", MaterialIconKind.AccessPoint, VisualUtils.mainColor, "ProblemCategoryNetworking"),
			new NameItem("WBMSTSC", MaterialIconKind.RemoteDesktop, VisualUtils.mainColor, "ProblemCategoryNetworking"),
			new NameItem("WBWindows11DragAndDrop", MaterialIconKind.Mouse, VisualUtils.mainColor, "ProblemCategorySystem"),
			new NameItem("WBAntiZapret", MaterialIconKind.NetworkPos, VisualUtils.redColor, "ProblemCategoryNetworking"),
			new NameItem("WBLocation", MaterialIconKind.MapMarkerAccount, VisualUtils.mainColor, "ProblemCategorySystem"),
			new NameItem("WBISOMounting", MaterialIconKind.HarddiskPlus, VisualUtils.mainColor, "ProblemCategoryStorage"),
			new NameItem("WBSecuityUI", MaterialIconKind.ShieldAccountOutline, VisualUtils.mainColor, "ProblemCategorySecurity"),
			new NameItem("WBSecuityUI2", MaterialIconKind.ShieldAccountOutline, VisualUtils.mainColor, "ProblemCategorySecurity"),
			new NameItem("WBFaceItAc", MaterialIconKind.AlertCircle, VisualUtils.mainColor, "ProblemCategorySecurity"),
			new NameItem("WBEffinciencyModeTB", MaterialIconKind.Leaf, VisualUtils.mainColor, "ProblemCategorySystem"),
			new NameItem("WBPrinter", MaterialIconKind.Printer, VisualUtils.yellowColor, "ProblemCategoryDevices"),
			new NameItem("WBWindows Backup", MaterialIconKind.BackupRestore, VisualUtils.mainColor, "ProblemCategoryStorage"),
			new NameItem("WBRestrict software startup rights", MaterialIconKind.SecurityNetwork, VisualUtils.mainColor, "ProblemCategorySystem"),
			new NameItem("WBInstalling PC applications on a local area network", MaterialIconKind.ServerNetwork, VisualUtils.mainColor, "ProblemCategoryNetworking"),
			new NameItem("WBLocal network", MaterialIconKind.Network, VisualUtils.mainColor, "ProblemCategoryNetworking"),
			new NameItem("WBWindows Updates", MaterialIconKind.Update, VisualUtils.mainColor, "ProblemCategoryUpdates"),
			new NameItem("WBMicrosoft Store", MaterialIconKind.Microsoft, VisualUtils.yellowColor, "ProblemCategoryApplications"),
			new NameItem("WBBoosterX applications", MaterialIconKind.Rocket, VisualUtils.mainColor, "ProblemCategoryApplications"),
			new NameItem("WBStoreX", MaterialIconKind.Store, VisualUtils.mainColor, "ProblemCategoryApplications"),
			new NameItem("WBWindows Kiosk", MaterialIconKind.MicrosoftWindows, VisualUtils.mainColor, "ProblemCategorySystem"),
			new NameItem("WBAll sound", MaterialIconKind.VolumeHigh, VisualUtils.redColor, "ProblemCategoryAudio"),
			new NameItem("WBAutomatic time setting via phone", MaterialIconKind.PhoneClock, VisualUtils.mainColor, "ProblemCategoryApplications"),
			new NameItem("WBBitLocker", MaterialIconKind.ShieldKey, VisualUtils.mainColor, "ProblemCategorySecurity"),
			new NameItem("WBData Encryption", MaterialIconKind.Vpn, VisualUtils.mainColor, "ProblemCategorySecurity"),
			new NameItem("WBFirewall", MaterialIconKind.WallFire, VisualUtils.mainColor, "ProblemCategorySecurity"),
			new NameItem("WBRadeon Software", MaterialIconKind.ApplicationOutline, VisualUtils.mainColor, "ProblemCategorySystem"),
			new NameItem("WBSMB1 Component", MaterialIconKind.Network, VisualUtils.mainColor, "ProblemCategoryApplications"),
			new NameItem("WBBluetooth", MaterialIconKind.Bluetooth, VisualUtils.yellowColor, "ProblemCategoryDevices"),
			new NameItem("WBMicrophone", MaterialIconKind.Microphone, VisualUtils.mainColor, "ProblemCategoryAudio"),
			new NameItem("WBNight Light", MaterialIconKind.LightbulbOn, VisualUtils.yellowColor, "ProblemCategoryDisplay"),
			new NameItem("WBVirtual Desktops", MaterialIconKind.DesktopClassic, VisualUtils.mainColor, "ProblemCategoryDisplay"),
			new NameItem("WBYour Phone", MaterialIconKind.Cellphone, VisualUtils.mainColor, "ProblemCategoryApplications"),
			new NameItem("WBSmart Cards", MaterialIconKind.CreditCard, VisualUtils.mainColor, "ProblemCategorySystem"),
			new NameItem("WBCOM+", MaterialIconKind.CodeBraces, VisualUtils.mainColor, "ProblemCategorySystem"),
			new NameItem("WB.NET Framework", MaterialIconKind.DotNet, VisualUtils.mainColor, "ProblemCategoryNetworking"),
			new NameItem("WBActiveX", MaterialIconKind.AlphaXCircle, VisualUtils.mainColor, "ProblemCategorySystem"),
			new NameItem("WBDirectX", MaterialIconKind.MicrosoftXboxController, VisualUtils.mainColor, "ProblemCategorySystem"),
			new NameItem("WBLastActivityView", MaterialIconKind.ClockFast, VisualUtils.mainColor, "ProblemCategorySystem"),
			new NameItem("WBCaching of files in public folders", MaterialIconKind.FolderSync, VisualUtils.mainColor, "ProblemCategoryStorage"),
			new NameItem("WBHDD Defragmentation", MaterialIconKind.Harddisk, VisualUtils.mainColor, "ProblemCategoryStorage"),
			new NameItem("WBSSD Optimization", MaterialIconKind.ContentSave, VisualUtils.mainColor, "ProblemCategoryUpdates"),
			new NameItem("WBDevice Pairing", MaterialIconKind.Sync, VisualUtils.mainColor, "ProblemCategoryDevices"),
			new NameItem("WBPhoneLink", MaterialIconKind.Phone, VisualUtils.redColor, "ProblemCategoryDevices"),
			new NameItem("WBDevices in Settings", MaterialIconKind.Cog, VisualUtils.mainColor, "ProblemCategoryDevices"),
			new NameItem("WBDevices with background support", MaterialIconKind.DesktopClassic, VisualUtils.mainColor, "ProblemCategoryDevices"),
			new NameItem("WBInternet", MaterialIconKind.Earth, VisualUtils.redColor, "ProblemCategoryNetworking"),
			new NameItem("WBRemote monitor management", MaterialIconKind.RemoteDesktop, VisualUtils.mainColor, "ProblemCategoryNetworking"),
			new NameItem("WBAdjusting monitor brightness via keys", MaterialIconKind.Brightness5, VisualUtils.mainColor, "ProblemCategoryDisplay"),
			new NameItem("WBOffline Windows updates", MaterialIconKind.Update, VisualUtils.mainColor, "ProblemCategoryUpdates"),
			new NameItem("WBVPN", MaterialIconKind.Vpn, VisualUtils.yellowColor, "ProblemCategoryNetworking"),
			new NameItem("WBWARP", MaterialIconKind.Vpn, VisualUtils.yellowColor, "ProblemCategoryNetworking"),
			new NameItem("WBWARPWarning", MaterialIconKind.Vpn, VisualUtils.yellowColor, "ProblemCategoryNetworking"),
			new NameItem("WBRemote control", MaterialIconKind.Remote, VisualUtils.mainColor, "ProblemCategoryNetworking"),
			new NameItem("WBWindows updates (delivery optimization)", MaterialIconKind.Update, VisualUtils.mainColor, "ProblemCategoryUpdates"),
			new NameItem("WBLocal network restriction", MaterialIconKind.ServerNetwork, VisualUtils.mainColor, "ProblemCategoryNetworking"),
			new NameItem("WBNetwork usage in Task Manager", MaterialIconKind.NetworkStrength2, VisualUtils.mainColor, "ProblemCategoryNetworking"),
			new NameItem("WBInternetUsage", MaterialIconKind.NetworkStrength2, VisualUtils.mainColor, "ProblemCategoryNetworking"),
			new NameItem("WBOnline auto driver selection", MaterialIconKind.CloudCheckVariantOutline, VisualUtils.mainColor, "ProblemCategoryNetworking"),
			new NameItem("WBAdding new Bluetooth devices", MaterialIconKind.BluetoothConnect, VisualUtils.yellowColor, "ProblemCategoryDevices"),
			new NameItem("WBRemoving Bluetooth devices", MaterialIconKind.BluetoothOff, VisualUtils.yellowColor, "ProblemCategoryDevices"),
			new NameItem("WBWIN+SHIFT+S2", MaterialIconKind.Keyboard, VisualUtils.yellowColor, "ProblemCategorySystem"),
			new NameItem("WBTrimming in Movies and TV", MaterialIconKind.VideoCheckOutline, VisualUtils.mainColor, "ProblemCategorySystem"),
			new NameItem("WBNetwork and Internet option", MaterialIconKind.NetworkOutline, VisualUtils.mainColor, "ProblemCategoryNetworking"),
			new NameItem("WBRemote access by password", MaterialIconKind.LockOutline, VisualUtils.mainColor, "ProblemCategorySecurity"),
			new NameItem("WBExtended buffer WIN+V", MaterialIconKind.ClipboardTextOutline, VisualUtils.mainColor, "ProblemCategorySystem"),
			new NameItem("WBWindows Event Log", MaterialIconKind.FileDocument, VisualUtils.mainColor, "ProblemCategorySystem"),
			new NameItem("WBFax", MaterialIconKind.Fax, VisualUtils.mainColor, "ProblemCategorySystem"),
			new NameItem("WBFile history", MaterialIconKind.FolderClockOutline, VisualUtils.mainColor, "ProblemCategoryStorage"),
			new NameItem("WBMicrosoft Office", MaterialIconKind.MicrosoftOffice, VisualUtils.yellowColor, "ProblemCategoryApplications"),
			new NameItem("WBWebcam", MaterialIconKind.Webcam, VisualUtils.mainColor, "ProblemCategoryNetworking"),
			new NameItem("WBAdditional buttons on devices (scripts)", MaterialIconKind.Keyboard, VisualUtils.mainColor, "ProblemCategoryNetworking"),
			new NameItem("WBGHUB", MaterialIconKind.Server, VisualUtils.mainColor, "ProblemCategoryApplications"),
			new NameItem("WBOnboardMemoryManager", MaterialIconKind.Memory, VisualUtils.mainColor, "ProblemCategoryStorage"),
			new NameItem("WBRazer Synapse", MaterialIconKind.Mouse, VisualUtils.mainColor, "ProblemCategoryApplications"),
			new NameItem("WBBloody Software", MaterialIconKind.KnifeMilitary, VisualUtils.mainColor, "ProblemCategoryApplications"),
			new NameItem("WBMicrosoft Virtual Machines", MaterialIconKind.DesktopClassic, VisualUtils.mainColor, "ProblemCategoryVirtualization"),
			new NameItem("WBXBOX", MaterialIconKind.MicrosoftXbox, VisualUtils.redColor, "ProblemCategoryGaming"),
			new NameItem("WBIPv6", MaterialIconKind.ServerSecurity, VisualUtils.mainColor, "ProblemCategoryNetworking"),
			new NameItem("WBIPv4 IPv6 Conversion", MaterialIconKind.Sync, VisualUtils.mainColor, "ProblemCategoryNetworking"),
			new NameItem("WBVisual Studio Installation", MaterialIconKind.MicrosoftVisualStudio, VisualUtils.mainColor, "ProblemCategoryDisplay"),
			new NameItem("WBMicrosoft Office Installation", MaterialIconKind.MicrosoftOffice, VisualUtils.mainColor, "ProblemCategoryApplications"),
			new NameItem("WBPin code login", MaterialIconKind.Lock, VisualUtils.redColor, "ProblemCategoryDevices"),
			new NameItem("WBFingerprint login", MaterialIconKind.Fingerprint, VisualUtils.redColor, "ProblemCategoryDevices"),
			new NameItem("WBFace recognition login", MaterialIconKind.AccountBoxOutline, VisualUtils.redColor, "ProblemCategoryDevices"),
			new NameItem("WBLogitech GHUB Drivers Installation", MaterialIconKind.Server, VisualUtils.mainColor, "ProblemCategoryStorage"),
			new NameItem("WBSaving data when canceling movement in the local network", MaterialIconKind.DatabaseSync, VisualUtils.mainColor, "ProblemCategoryNetworking"),
			new NameItem("WBGTA", MaterialIconKind.GamepadVariantOutline, VisualUtils.mainColor, "ProblemCategoryGaming"),
			new NameItem("WBRockstar Launcher", MaterialIconKind.RocketLaunchOutline, VisualUtils.mainColor, "ProblemCategoryGaming"),
			new NameItem("WBWindows Archiving", MaterialIconKind.Archive, VisualUtils.mainColor, "ProblemCategoryStorage"),
			new NameItem("WBSystem Protection", MaterialIconKind.ShieldCheck, VisualUtils.mainColor, "ProblemCategorySecurity"),
			new NameItem("WBAMD Ryzen Master", MaterialIconKind.Chip, VisualUtils.mainColor, "ProblemCategoryApplications"),
			new NameItem("WBDownloading other system languages", MaterialIconKind.Translate, VisualUtils.mainColor, "ProblemCategoryNetworking"),
			new NameItem("WBMaps", MaterialIconKind.Map, VisualUtils.mainColor, "ProblemCategoryApplications"),
			new NameItem("WBMixed reality", MaterialIconKind.ViewDashboardVariant, VisualUtils.mainColor, "ProblemCategoryVirtualization"),
			new NameItem("WBVirtual reality", MaterialIconKind.VirtualReality, VisualUtils.mainColor, "ProblemCategoryVirtualization"),
			new NameItem("WBAugmented reality", MaterialIconKind.Matrix, VisualUtils.mainColor, "ProblemCategoryVirtualization"),
			new NameItem("WBExternal device login", MaterialIconKind.Login, VisualUtils.mainColor, "ProblemCategoryDevices"),
			new NameItem("WBPassword login", MaterialIconKind.Lock, VisualUtils.redColor, "ProblemCategorySecurity"),
			new NameItem("WBProgram compatibility", MaterialIconKind.MusicAccidentalDoubleFlat, VisualUtils.mainColor, "ProblemCategoryStorage"),
			new NameItem("WBHolograms", MaterialIconKind.Hololens, VisualUtils.mainColor, "ProblemCategoryStorage"),
			new NameItem("WBAirplane mode", MaterialIconKind.Airplane, VisualUtils.mainColor, "ProblemCategoryNetworking"),
			new NameItem("WBRadio", MaterialIconKind.Radio, VisualUtils.mainColor, "ProblemCategorySystem"),
			new NameItem("WBRealtek Audio Console", MaterialIconKind.VolumeHigh, VisualUtils.mainColor, "ProblemCategoryAudio"),
			new NameItem("WBWindows Recovery", MaterialIconKind.Restore, VisualUtils.mainColor, "ProblemCategorySystem"),
			new NameItem("WBNFC", MaterialIconKind.Nfc, VisualUtils.mainColor, "ProblemCategoryDevices"),
			new NameItem("WBTablet sensors", MaterialIconKind.TabletDashboard, VisualUtils.mainColor, "ProblemCategoryDevices"),
			new NameItem("WBSystem integrity check", MaterialIconKind.CheckDecagram, VisualUtils.mainColor, "ProblemCategorySystem"),
			new NameItem("WBRAID", MaterialIconKind.Harddisk, VisualUtils.mainColor, "ProblemCategorySystem"),
			new NameItem("WBPowerShell command Get-PhysicalDisk", MaterialIconKind.Powershell, VisualUtils.mainColor, "ProblemCategoryStorage"),
			new NameItem("WBDisk Management", MaterialIconKind.HarddiskPlus, VisualUtils.mainColor, "ProblemCategoryStorage"),
			new NameItem("WBWi-Fi Direct", MaterialIconKind.WifiStar, VisualUtils.mainColor, "ProblemCategorySystem"),
			new NameItem("WBCheck HDD bad sectors", MaterialIconKind.AlertDecagram, VisualUtils.mainColor, "ProblemCategoryStorage"),
			new NameItem("WBSystem Restore", MaterialIconKind.BackupRestore, VisualUtils.mainColor, "ProblemCategoryStorage"),
			new NameItem("WBPen", MaterialIconKind.Pen, VisualUtils.mainColor, "ProblemCategoryDevices"),
			new NameItem("WBTouch Keyboard", MaterialIconKind.Keyboard, VisualUtils.mainColor, "ProblemCategoryDevices"),
			new NameItem("WBMicrosoft IME (Chinese, Japanese, etc. keyboards)", MaterialIconKind.KeyboardVariant, VisualUtils.mainColor, "ProblemCategoryDevices"),
			new NameItem("WBStorage Tiering Management for Windows Server", MaterialIconKind.ServerNetwork, VisualUtils.mainColor, "ProblemCategoryStorage"),
			new NameItem("WBSign in with Microsoft", MaterialIconKind.MicrosoftAzure, VisualUtils.mainColor, "ProblemCategorySystem"),
			new NameItem("WBOnline Time Synchronization", MaterialIconKind.CloudSyncOutline, VisualUtils.mainColor, "ProblemCategoryNetworking"),
			new NameItem("WBWindows Update Troubleshooter", MaterialIconKind.ProgressWrench, VisualUtils.mainColor, "ProblemCategoryUpdates"),
			new NameItem("WBWallet", MaterialIconKind.Wallet, VisualUtils.mainColor, "ProblemCategoryApplications"),
			new NameItem("WBEDGE Protection", MaterialIconKind.MicrosoftEdge, VisualUtils.mainColor, "ProblemCategorySecurity"),
			new NameItem("WBRouter setup", MaterialIconKind.RouterWirelessSettings, VisualUtils.mainColor, "ProblemCategoryNetworking"),
			new NameItem("WBSystem Diagnostics", MaterialIconKind.Stethoscope, VisualUtils.mainColor, "ProblemCategoryApplications"),
			new NameItem("WBWebDAV Public Access", MaterialIconKind.Web, VisualUtils.mainColor, "ProblemCategoryNetworking"),
			new NameItem("WBSystem Stability Monitor", MaterialIconKind.SourceCommitEndLocal, VisualUtils.mainColor, "ProblemCategoryDisplay"),
			new NameItem("WBVolume on Windows 11", MaterialIconKind.VolumeHigh, VisualUtils.mainColor, "ProblemCategoryStorage"),
			new NameItem("WBNew devices adding on Windows 11", MaterialIconKind.PlusNetworkOutline, VisualUtils.mainColor, "ProblemCategoryDevices"),
			new NameItem("WBBluetooth on Windows 11", MaterialIconKind.Bluetooth, VisualUtils.mainColor, "ProblemCategoryDevices"),
			new NameItem("WBScanner", MaterialIconKind.Scanner, VisualUtils.mainColor, "ProblemCategoryDevices"),
			new NameItem("WBProxy", MaterialIconKind.ServerNetwork, VisualUtils.mainColor, "ProblemCategoryNetworking"),
			new NameItem("WBWindows Preinstallation Environment", MaterialIconKind.MicrosoftWindowsClassic, VisualUtils.mainColor, "ProblemCategoryApplications"),
			new NameItem("WBPerformance Analysis", MaterialIconKind.ChartTimelineVariant, VisualUtils.mainColor, "ProblemCategoryApplications"),
			new NameItem("WBWindows Media Player", MaterialIconKind.CastConnected, VisualUtils.mainColor, "ProblemCategoryApplications"),
			new NameItem("WBITunes", MaterialIconKind.Apple, VisualUtils.mainColor, "ProblemCategoryApplications"),
			new NameItem("WBUSB Modem", MaterialIconKind.UsbPort, VisualUtils.mainColor, "ProblemCategoryDevices"),
			new NameItem("WBTimeline", MaterialIconKind.Timeline, VisualUtils.mainColor, "ProblemCategoryApplications"),
			new NameItem("WBContacts", MaterialIconKind.Contacts, VisualUtils.mainColor, "ProblemCategoryApplications"),
			new NameItem("WBRAGEMP", MaterialIconKind.GamepadVariantOutline, VisualUtils.mainColor, "ProblemCategoryGaming"),
			new NameItem("WBALTAB", MaterialIconKind.SwapHorizontal, VisualUtils.mainColor, "ProblemCategorySystem"),
			new NameItem("WBSMOOTHFONT", MaterialIconKind.FormatLetterCaseLower, VisualUtils.redColor, "ProblemCategorySystem"),
			new NameItem("WBFaceItAC", MaterialIconKind.ShieldLock, VisualUtils.yellowColor, "ProblemCategoryApplications"),
			new NameItem("WBBlueStacks", MaterialIconKind.CheckboxMultipleBlank, VisualUtils.mainColor, "ProblemCategoryGaming"),
			new NameItem("WBAppxIncorrect", MaterialIconKind.ApplicationCogOutline, VisualUtils.mainColor, "ProblemCategoryApplications"),
			new NameItem("WBDefenderFix", MaterialIconKind.Shield, VisualUtils.mainColor, "ProblemCategorySecurity"),
			new NameItem("WBNightLightFix", MaterialIconKind.WeatherSunny, VisualUtils.mainColor, "ProblemCategoryDisplay"),
			new NameItem("WBNightLightFix2", MaterialIconKind.WeatherSunnyAlert, VisualUtils.mainColor, "ProblemCategoryDisplay"),
			new NameItem("WBUpdates", MaterialIconKind.Update, VisualUtils.mainColor, "ProblemCategoryUpdates"),
			new NameItem("WBDefender", MaterialIconKind.ShieldAccountOutline, VisualUtils.mainColor, "ProblemCategorySecurity"),
			new NameItem("WBMinecraftLauncher", MaterialIconKind.CubeUnfolded, VisualUtils.mainColor, "ProblemCategoryGaming"),
			new NameItem("WBMonitorSettings", MaterialIconKind.Monitor, VisualUtils.mainColor, "ProblemCategoryDisplay"),
			new NameItem("WBAllElements", MaterialIconKind.MicrosoftWindows, VisualUtils.mainColor, "ProblemCategorySystem"),
			new NameItem("WBSendToMonitorPanel", MaterialIconKind.MonitorShare, VisualUtils.mainColor, "ProblemCategoryDisplay"),
			new NameItem("WBNetworkSettings", MaterialIconKind.NetworkStrength4Cog, VisualUtils.mainColor, "ProblemCategoryNetworking"),
			new NameItem("WBNetworkAndInternetInSettings", MaterialIconKind.NetworkStrength4Cog, VisualUtils.yellowColor, "ProblemCategoryNetworking"),
			new NameItem("WBWindows11Panel", MaterialIconKind.AppsBox, VisualUtils.mainColor, "ProblemCategorySystem"),
			new NameItem("WBSecondMonitor", MaterialIconKind.MonitorMultiple, VisualUtils.mainColor, "ProblemCategoryDisplay"),
			new NameItem("WBVirtualDesktop", MaterialIconKind.MonitorArrowDownVariant, VisualUtils.mainColor, "ProblemCategoryDisplay"),
			new NameItem("WBPC Manager", MaterialIconKind.AppleKeyboardCommand, VisualUtils.mainColor, "ProblemCategorySystem"),
			new NameItem("WBNahimic", MaterialIconKind.SurroundSound, VisualUtils.mainColor, "ProblemCategoryAudio"),
			new NameItem("WBPhoto", MaterialIconKind.ImageAlbum, VisualUtils.mainColor, "ProblemCategoryApplications"),
			new NameItem("WBAppxMicrosoftApps", MaterialIconKind.Apps, VisualUtils.yellowColor, "ProblemCategoryApplications"),
			new NameItem("WBWIFI", MaterialIconKind.Wifi, VisualUtils.redColor, "ProblemCategoryNetworking")
		};

		public IReadOnlyCollection<KeyItem> Categories => _categories.Values;

		public CategoriesItem()
		{
			CleanupResources(_list);
			CleanupResources(_list2);
		}

		private void CleanupResources(IEnumerable<NameItem> items)
		{
			foreach (NameItem item in items)
			{
				string value = (string.IsNullOrWhiteSpace(item.CategoryName) ? "ProblemCategoryOther" : item.CategoryName);
				KeyItem category = ResolveKeyItem(value);
				item.SetCategory(category);
				_cache[item.Name] = item;
			}
		}

		public KeyItem ResolveKeyItem(string value)
		{
			if (string.IsNullOrWhiteSpace(value))
			{
				return _categories["ProblemCategoryOther"];
			}
			if (_categories.TryGetValue(value, out var value2))
			{
				return value2;
			}
			return _categories["ProblemCategoryOther"];
		}

		public KeyItem ResolveKeyItemString(string value, string text)
		{
			if (!string.IsNullOrWhiteSpace(text))
			{
				return ResolveKeyItem(text);
			}
			if (!string.IsNullOrWhiteSpace(value) && _cache.TryGetValue(value, out var value2))
			{
				return value2.Category ?? ResolveKeyItem(value2.CategoryName);
			}
			return ResolveKeyItem("ProblemCategoryOther");
		}

		public string FormatText(string value, string text)
		{
			return ResolveKeyItemString(value, text).Key;
		}

		internal bool TryGetValue(string value, out MaterialIconKind materialIconKind)
		{
			if (!string.IsNullOrWhiteSpace(value) && _cache.TryGetValue(value, out var value2))
			{
				materialIconKind = value2.Icon;
				return true;
			}
			materialIconKind = MaterialIconKind.Abacus;
			return false;
		}

		internal bool TryGetValueString(string value, out SolidColorBrush brush)
		{
			if (!string.IsNullOrWhiteSpace(value) && _cache.TryGetValue(value, out var value2))
			{
				brush = value2.Color;
				return true;
			}
			brush = null;
			return false;
		}
	}

	public sealed class KeyItem : ObservableViewModelBase
	{
		public string Key { get; }

		public MaterialIconKind Icon { get; }

		public string DisplayName => LocalizationService.GetString(Key);

		public KeyItem(string value, MaterialIconKind materialIconKind)
		{
			Key = value;
			Icon = materialIconKind;
		}
	}

	public static CategoriesItem CategoriesItem2 = new CategoriesItem();
}
