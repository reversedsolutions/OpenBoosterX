using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Management;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Win32.SafeHandles;

namespace PIManagerX;

public class PManagerX
{
	public enum DismPackageIdentifier
	{
		None,
		Name,
		Path
	}

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate IntPtr WineVersion();

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate void WineHostVersion(out IntPtr system, out IntPtr release);

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	public struct ShellFileInfo
	{
		public IntPtr Icon;

		public int IconIndex;

		public uint Attributes;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
		public string DisplayName;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 80)]
		public string TypeName;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	public struct MenuItemInfo
	{
		public uint Size;

		public uint Mask;

		public uint Type;

		public uint State;

		public uint CommandId;

		public IntPtr Submenu;

		public IntPtr CheckedBitmap;

		public IntPtr UncheckedBitmap;

		public UIntPtr ItemData;

		public IntPtr TypeData;

		public uint CharacterCount;

		public IntPtr ItemBitmap;
	}

	[ComImport]
	[Guid("000214E6-0000-0000-C000-000000000046")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	public interface IShellFolder
	{
		[PreserveSig]
		int ParseDisplayName(IntPtr hwnd, IntPtr bindContext, IntPtr displayName, ref uint eaten, out IntPtr itemIdList, ref uint attributes);

		[PreserveSig]
		int EnumObjects(IntPtr hwnd, uint flags, out IntPtr enumIdList);

		[PreserveSig]
		int BindToObject(IntPtr itemIdList, IntPtr bindContext, ref Guid interfaceId, out IntPtr result);

		[PreserveSig]
		int BindToStorage(IntPtr itemIdList, IntPtr bindContext, ref Guid interfaceId, out IntPtr result);

		[PreserveSig]
		int CompareIDs(IntPtr lParam, IntPtr firstItemIdList, IntPtr secondItemIdList);

		[PreserveSig]
		int CreateViewObject(IntPtr hwndOwner, ref Guid interfaceId, out IntPtr result);

		[PreserveSig]
		int GetAttributesOf(uint itemCount, IntPtr itemIdLists, ref uint attributes);

		[PreserveSig]
		int GetUIObjectOf(IntPtr hwndOwner, uint itemCount, IntPtr itemIdLists, ref Guid interfaceId, IntPtr reserved, out IntPtr result);

		[PreserveSig]
		int GetDisplayNameOf(IntPtr itemIdList, uint flags, out IntPtr name);

		[PreserveSig]
		int SetNameOf(IntPtr hwnd, IntPtr itemIdList, IntPtr name, uint flags, out IntPtr newItemIdList);
	}

	[ComImport]
	[Guid("000214E4-0000-0000-C000-000000000046")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	public interface IContextMenu
	{
		[PreserveSig]
		int QueryContextMenu(IntPtr menu, uint indexMenu, uint firstCommandId, uint lastCommandId, uint flags);

		[PreserveSig]
		int InvokeCommand(IntPtr commandInfo);

		[PreserveSig]
		int GetCommandString(UIntPtr commandOffset, uint flags, IntPtr reserved, [Out][MarshalAs(UnmanagedType.LPWStr)] StringBuilder name, uint characterCount);
	}

	[ComImport]
	[Guid("000214F4-0000-0000-C000-000000000046")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	public interface IContextMenu2 : IContextMenu
	{
		[PreserveSig]
		int HandleMenuMsg(uint message, IntPtr wParam, IntPtr lParam);
	}

	[ComImport]
	[Guid("BCFCE0A0-EC17-11D0-8D10-00A0C90F2719")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	public interface IContextMenu3 : IContextMenu2, IContextMenu
	{
		[PreserveSig]
		int HandleMenuMsg2(uint message, IntPtr wParam, IntPtr lParam, out IntPtr result);
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	private struct StockIconInfo
	{
		public uint Size;

		public IntPtr Icon;

		public int SystemImageIndex;

		public int IconIndex;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
		public string Path;
	}

	private struct SystemInfo
	{
		public ushort ProcessorArchitecture;

		public ushort Reserved;

		public uint PageSize;

		public IntPtr MinimumApplicationAddress;

		public IntPtr MaximumApplicationAddress;

		public IntPtr ActiveProcessorMask;

		public uint NumberOfProcessors;

		public uint ProcessorType;

		public uint AllocationGranularity;

		public ushort ProcessorLevel;

		public ushort ProcessorRevision;
	}

	[UnmanagedFunctionPointer(CallingConvention.Winapi)]
	private delegate uint RemoveRestorePointDelegate(uint sequenceNumber);

	[ComImport]
	[Guid("00021401-0000-0000-C000-000000000046")]
	public class ShellLink
	{
	}

	[Flags]
	public enum SLGP_FLAGS
	{
		SLGP_SHORTPATH = 1,
		SLGP_UNCPRIORITY = 2,
		SLGP_RAWPATH = 4
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	public struct WIN32_FIND_DATAW
	{
		public uint dwFileAttributes;

		public BoosterXWin32.FileTime ftCreationTime;

		public BoosterXWin32.FileTime ftLastAccessTime;

		public BoosterXWin32.FileTime ftLastWriteTime;

		public uint nFileSizeHigh;

		public uint nFileSizeLow;

		public uint dwReserved0;

		public uint dwReserved1;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
		public string cFileName;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 14)]
		public string cAlternateFileName;
	}

	[Flags]
	public enum SLR_FLAGS
	{
		SLR_NO_UI = 1,
		SLR_ANY_MATCH = 2,
		SLR_UPDATE = 4,
		SLR_NOUPDATE = 8,
		SLR_NOSEARCH = 0x10,
		SLR_NOTRACK = 0x20,
		SLR_NOLINKINFO = 0x40,
		SLR_INVOKE_MSI = 0x80
	}

	[ComImport]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("000214F9-0000-0000-C000-000000000046")]
	public interface IShellLink
	{
		void GetPath([Out][MarshalAs(UnmanagedType.LPWStr)] StringBuilder pszFile, int cchMaxPath, out WIN32_FIND_DATAW pfd, SLGP_FLAGS fFlags);

		void GetIDList(out IntPtr ppidl);

		void SetIDList(IntPtr pidl);

		void GetDescription([Out][MarshalAs(UnmanagedType.LPWStr)] StringBuilder pszName, int cchMaxName);

		void SetDescription([MarshalAs(UnmanagedType.LPWStr)] string pszName);

		void GetWorkingDirectory([Out][MarshalAs(UnmanagedType.LPWStr)] StringBuilder pszDir, int cchMaxPath);

		void SetWorkingDirectory([MarshalAs(UnmanagedType.LPWStr)] string pszDir);

		void GetArguments([Out][MarshalAs(UnmanagedType.LPWStr)] StringBuilder pszArgs, int cchMaxPath);

		void SetArguments([MarshalAs(UnmanagedType.LPWStr)] string pszArgs);

		void GetHotkey(out short pwHotkey);

		void SetHotkey(short wHotkey);

		void GetShowCmd(out int piShowCmd);

		void SetShowCmd(int iShowCmd);

		void GetIconLocation([Out][MarshalAs(UnmanagedType.LPWStr)] StringBuilder pszIconPath, int cchIconPath, out int piIcon);

		void SetIconLocation([MarshalAs(UnmanagedType.LPWStr)] string pszIconPath, int iIcon);

		void SetRelativePath([MarshalAs(UnmanagedType.LPWStr)] string pszPathRel, int dwReserved);

		void Resolve(IntPtr hwnd, SLR_FLAGS fFlags);

		void SetPath([MarshalAs(UnmanagedType.LPWStr)] string pszFile);
	}

	[ComImport]
	[Guid("0000010c-0000-0000-c000-000000000046")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	public interface IPersist
	{
		[PreserveSig]
		void GetClassID(out Guid pClassID);
	}

	[ComImport]
	[Guid("0000010b-0000-0000-C000-000000000046")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	public interface IPersistFile : IPersist
	{
		new void GetClassID(out Guid pClassID);

		[PreserveSig]
		int IsDirty();

		[PreserveSig]
		void Load([In][MarshalAs(UnmanagedType.LPWStr)] string pszFileName, uint dwMode);

		[PreserveSig]
		void Save([In][MarshalAs(UnmanagedType.LPWStr)] string pszFileName, [In][MarshalAs(UnmanagedType.Bool)] bool fRemember);

		[PreserveSig]
		void SaveCompleted([In][MarshalAs(UnmanagedType.LPWStr)] string pszFileName);

		[PreserveSig]
		void GetCurFile([In][MarshalAs(UnmanagedType.LPWStr)] string ppszFileName);
	}

	[ComImport]
	[Guid("EA502722-A23D-11d1-A7D3-0000F87571E3")]
	public class GPClass
	{
	}

	[ComImport]
	[Guid("EA502723-A23D-11d1-A7D3-0000F87571E3")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	public interface IGroupPolicyObject
	{
		uint New([MarshalAs(UnmanagedType.LPWStr)] string domainName, [MarshalAs(UnmanagedType.LPWStr)] string displayName, uint flags);

		uint OpenDSGPO([MarshalAs(UnmanagedType.LPWStr)] string path, uint flags);

		uint OpenLocalMachineGPO(uint flags);

		uint OpenRemoteMachineGPO([MarshalAs(UnmanagedType.LPWStr)] string computerName, uint flags);

		uint Save([MarshalAs(UnmanagedType.Bool)] bool machine, [MarshalAs(UnmanagedType.Bool)] bool add, [MarshalAs(UnmanagedType.LPStruct)] Guid extension, [MarshalAs(UnmanagedType.LPStruct)] Guid app);

		uint Delete();

		uint GetName([MarshalAs(UnmanagedType.LPWStr)] StringBuilder name, int maxLength);

		uint GetDisplayName([MarshalAs(UnmanagedType.LPWStr)] StringBuilder name, int maxLength);

		uint SetDisplayName([MarshalAs(UnmanagedType.LPWStr)] string name);

		uint GetPath([MarshalAs(UnmanagedType.LPWStr)] StringBuilder path, int maxPath);

		uint GetDSPath(uint section, [MarshalAs(UnmanagedType.LPWStr)] StringBuilder path, int maxPath);

		uint GetFileSysPath(uint section, [MarshalAs(UnmanagedType.LPWStr)] StringBuilder path, int maxPath);

		uint GetRegistryKey(uint section, out IntPtr key);

		uint GetOptions(out uint options);

		uint SetOptions(uint options, uint mask);

		uint GetType(out IntPtr gpoType);

		uint GetMachineName([MarshalAs(UnmanagedType.LPWStr)] StringBuilder name, int maxLength);

		uint GetPropertySheetPages(out IntPtr pages);
	}

	[ComImport]
	[Guid("A08CE4D0-FA25-44AB-B57C-C7B1C323E0B9")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	public interface IExplorerCommandTitleProvider
	{
		[PreserveSig]
		int GetTitle([MarshalAs(UnmanagedType.IUnknown)] object shellItemArray, out IntPtr titlePointer);
	}

	[ComImport]
	[Guid("A08CE4D0-FA25-44AB-B57C-C7B1C323E0B9")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	public interface IExplorerCommandStateProvider
	{
		[PreserveSig]
		int GetTitle([MarshalAs(UnmanagedType.IUnknown)] object shellItemArray, out IntPtr titlePointer);

		[PreserveSig]
		int GetIcon([MarshalAs(UnmanagedType.IUnknown)] object shellItemArray, out IntPtr iconPointer);

		[PreserveSig]
		int GetToolTip([MarshalAs(UnmanagedType.IUnknown)] object shellItemArray, out IntPtr infoTipPointer);

		[PreserveSig]
		int GetCanonicalName(out Guid commandName);

		[PreserveSig]
		int GetState([MarshalAs(UnmanagedType.IUnknown)] object shellItemArray, [MarshalAs(UnmanagedType.Bool)] bool okToBeSlow, out int commandState);
	}

	public enum MonitorConnectionType
	{
		Unknown,
		Hdmi,
		DisplayPort,
		Dvi,
		Vga,
		UsbC,
		Other
	}

	public class MonitorModel
	{
		public string DeviceName { get; set; }

		public int Width { get; set; }

		public int Height { get; set; }

		public int CurrentRefreshRate { get; set; }

		public int MaxRefreshRate { get; set; }

		public int BitsPerPel { get; set; }

		public int MaxWidth { get; set; }

		public int MaxHeight { get; set; }

		public float DpiX { get; set; }

		public float DpiY { get; set; }

		public int Orientation { get; set; }

		public string VendorId { get; set; }

		public string ProductCode { get; set; }

		public string SerialNumber { get; set; }

		public (int WidthMm, int HeightMm) PhysicalSizeMm { get; set; }

		public MonitorConnectionType ConnectionType { get; set; }

		public bool SupportsHdr { get; set; }

		public byte CurrentBrightness { get; set; }

		public byte CurrentContrast { get; set; }

		public List<(int Width, int Height, int RefreshRate, int BitsPerPel)> AvailableModes { get; set; }
	}

	private enum Monitor_DPI_Type
	{
		Effective,
		Angular,
		Raw
	}

	private struct BasicDisplayParams
	{
		public int HorzSize;

		public int VertSize;

		public bool SupportsHDR;
	}

	private struct MonitorId
	{
		public string VendorId;

		public string ProductCode;

		public string SerialNumber;
	}

	[Flags]
	private enum DisplayDeviceStateFlags
	{
		AttachedToDesktop = 1
	}

	private struct DISPLAY_DEVICE
	{
		public int cb;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
		public string DeviceName;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
		public string DeviceString;

		public DisplayDeviceStateFlags StateFlags;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
		public string DeviceID;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
		public string DeviceKey;
	}

	private struct DEVMODE
	{
		private const int CCHDEVICENAME = 32;

		private const int CCHFORMNAME = 32;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
		public string dmDeviceName;

		public ushort dmSpecVersion;

		public ushort dmDriverVersion;

		public ushort dmSize;

		public ushort dmDriverExtra;

		public uint dmFields;

		public int dmPositionX;

		public int dmPositionY;

		public uint dmDisplayOrientation;

		public uint dmDisplayFixedOutput;

		public short dmColor;

		public short dmDuplex;

		public short dmYResolution;

		public short dmTTOption;

		public short dmCollate;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
		public string dmFormName;

		public ushort dmLogPixels;

		public uint dmBitsPerPel;

		public uint dmPelsWidth;

		public uint dmPelsHeight;

		public uint dmDisplayFlags;

		public uint dmDisplayFrequency;

		public uint dmICMMethod;

		public uint dmICMIntent;

		public uint dmMediaType;

		public uint dmDitherType;

		public uint dmReserved1;

		public uint dmReserved2;

		public uint dmPanningWidth;

		public uint dmPanningHeight;
	}

	public enum SYSTEM_INFORMATION_CLASS : uint
	{
		SystemSpeculationControlInformation = 201u,
		SystemKernelVaShadowInformation = 196u
	}

	public struct SYSTEM_SPECULATION_CONTROL_INFORMATION
	{
		public ulong Flags;
	}

	public struct SYSTEM_KERNEL_VA_SHADOW_INFORMATION
	{
		public byte KvaShadowEnabled;

		public byte KvaShadowUserGlobal;

		public byte KvaShadowRequired;

		public byte Reserved;
	}

	public struct SpecFlags
	{
		public bool BpbEnabled;

		public bool RetpolineEnabled;

		public bool ImportOptEnabled;

		public SpecFlags(bool bpb, bool retp, bool imp)
		{
			BpbEnabled = bpb;
			RetpolineEnabled = retp;
			ImportOptEnabled = imp;
		}
	}

	public struct KvaFlags
	{
		public bool Required;

		public bool Enabled;

		public KvaFlags(bool req, bool en)
		{
			Required = req;
			Enabled = en;
		}
	}

	public struct PerformanceInformation
	{
		public int Size;

		public IntPtr CommitTotal;

		public IntPtr CommitLimit;

		public IntPtr CommitPeak;

		public IntPtr PhysicalTotal;

		public IntPtr PhysicalAvailable;

		public IntPtr SystemCache;

		public IntPtr KernelTotal;

		public IntPtr KernelPaged;

		public IntPtr KernelNonPaged;

		public IntPtr PageSize;

		public int HandlesCount;

		public int ProcessCount;

		public int ThreadCount;
	}

	public enum MouseMessages
	{
		WM_LBUTTONDOWN = 513
	}

	public delegate IntPtr LowLevelMouseProc(int nCode, IntPtr wParam, IntPtr lParam);

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	public struct WinTrustFileInfo
	{
		public uint cbStruct;

		public IntPtr pcwszFilePath;

		public IntPtr hFile;

		public IntPtr pgKnownSubject;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	public struct WinTrustData
	{
		public uint cbStruct;

		public IntPtr pPolicyCallbackData;

		public IntPtr pSIPClientData;

		public uint dwUIChoice;

		public uint fdwRevocationChecks;

		public uint dwUnionChoice;

		public IntPtr pFile;

		public uint dwStateAction;

		public IntPtr hWVTStateData;

		public IntPtr pwszURLReference;

		public uint dwProvFlags;

		public uint dwUIContext;
	}

	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	public struct TokPriv1Luid
	{
		public int Count;

		public long Luid;

		public int Attr;
	}

	public struct ANIMATIONINFO
	{
		public uint cbSize;

		public int iMinAnimate;

		public ANIMATIONINFO(int iMinAnimate)
		{
			cbSize = (uint)Marshal.SizeOf(typeof(ANIMATIONINFO));
			this.iMinAnimate = iMinAnimate;
		}
	}

	[Flags]
	public enum ThreadAccess
	{
		TERMINATE = 1,
		SUSPEND_RESUME = 2,
		GET_CONTEXT = 8,
		SET_CONTEXT = 0x10,
		SET_INFORMATION = 0x20,
		QUERY_INFORMATION = 0x40,
		SET_THREAD_TOKEN = 0x80,
		IMPERSONATE = 0x100,
		DIRECT_IMPERSONATION = 0x200
	}

	public struct RECT
	{
		public int Left;

		public int Top;

		public int Right;

		public int Bottom;
	}

	public struct AUDIT_POLICY_INFORMATION
	{
		public Guid AuditSubCategoryGuid;

		public uint AuditingInformation;

		public Guid AuditCategoryGuid;
	}

	private const int ENUM_CURRENT_SETTINGS = -1;

	private const int CDS_UPDATEREGISTRY = 1;

	private const int CDS_GLOBAL = 8;

	private const int DISP_CHANGE_SUCCESSFUL = 0;

	private const int DM_PELSWIDTH = 524288;

	private const int DM_PELSHEIGHT = 1048576;

	private const int DM_BITSPERPEL = 4194304;

	private const int DM_DISPLAYFREQUENCY = 8388608;

	public static readonly Guid AuditSubcategory_ProcessCreation = new Guid("0CCE922B-69AE-11D9-BED3-505054503030");

	public static readonly Guid AuditSubcategory_ProcessTermination = new Guid("0CCE922C-69AE-11D9-BED3-505054503030");

	public const uint POLICY_AUDIT_EVENT_SUCCESS = 1u;

	public const uint POLICY_AUDIT_EVENT_FAILURE = 2u;

	[DllImport("DismApi.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
	public static extern int DismEnableFeature(SafeHandle session, string featureName, string identifier, DismPackageIdentifier packageIdentifier, [MarshalAs(UnmanagedType.Bool)] bool limitAccess, IntPtr sourcePaths, uint sourcePathCount, [MarshalAs(UnmanagedType.Bool)] bool enableAll, SafeWaitHandle cancelEvent, IntPtr progress, IntPtr userData);

	[DllImport("DismApi.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
	public static extern int DismDisableFeature(SafeHandle session, string featureName, string packageName, [MarshalAs(UnmanagedType.Bool)] bool removePayload, SafeWaitHandle cancelEvent, IntPtr progress, IntPtr userData);

	public static bool TryReadWineRuntime(out string version, out string host)
	{
		version = null;
		host = null;
		IntPtr moduleHandle = GetModuleHandle("ntdll.dll");
		if (moduleHandle == IntPtr.Zero)
		{
			return false;
		}
		IntPtr procAddress = GetProcAddress(moduleHandle, "wine_get_version");
		if (procAddress == IntPtr.Zero)
		{
			return false;
		}
		version = Marshal.PtrToStringAnsi(Marshal.GetDelegateForFunctionPointer<WineVersion>(procAddress)());
		IntPtr procAddress2 = GetProcAddress(moduleHandle, "wine_get_host_version");
		if (procAddress2 != IntPtr.Zero)
		{
			Marshal.GetDelegateForFunctionPointer<WineHostVersion>(procAddress2)(out var system, out var _);
			host = Marshal.PtrToStringAnsi(system);
		}
		return true;
	}

	[DllImport("mdmlocalmanagement.dll", ExactSpelling = true)]
	public static extern int RegisterDeviceWithLocalManagement(out int alreadyRegistered);

	[DllImport("mdmlocalmanagement.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
	public static extern int ApplyLocalManagementSyncML(string request, out IntPtr result);

	public static string[] GetDosDeviceTargets(string deviceName)
	{
		StringBuilder stringBuilder = new StringBuilder(32768);
		if (QueryDosDevice(deviceName, stringBuilder, stringBuilder.Capacity) == 0)
		{
			return Array.Empty<string>();
		}
		return stringBuilder.ToString().Split(new char[1], StringSplitOptions.RemoveEmptyEntries);
	}

	public static bool DeleteGdiObject(IntPtr handle)
	{
		return DeleteObject(handle);
	}

	public static int GetStockIconHandle(uint stockIconId, uint flags, out IntPtr icon)
	{
		StockIconInfo stockIconInfo = default(StockIconInfo);
		stockIconInfo.Size = (uint)Marshal.SizeOf(typeof(StockIconInfo));
		StockIconInfo stockIconInfo2 = stockIconInfo;
		int result = SHGetStockIconInfo(stockIconId, flags, ref stockIconInfo2);
		icon = stockIconInfo2.Icon;
		return result;
	}

	public static ushort GetNativeProcessorArchitecture()
	{
		GetNativeSystemInfo(out var systemInfo);
		return systemInfo.ProcessorArchitecture;
	}

	public static string GetStagedPackagePath(string packageFullName)
	{
		uint pathLength = 0u;
		if (GetStagedPackagePathByFullName(packageFullName, ref pathLength, null) != 122 || pathLength == 0)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder((int)pathLength);
		if (GetStagedPackagePathByFullName(packageFullName, ref pathLength, stringBuilder) != 0)
		{
			return string.Empty;
		}
		return stringBuilder.ToString();
	}

	[DllImport("shlwapi.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	public static extern int SHLoadIndirectString(string pszSource, [Out] char[] pszOutBuf, int cchOutBuf, IntPtr ppvReserved);

	[DllImport("kernel32.dll")]
	public static extern ushort GetUserDefaultUILanguage();

	[DllImport("shell32.dll", CharSet = CharSet.Unicode)]
	public static extern IntPtr SHGetFileInfo(string pszPath, uint dwFileAttributes, out ShellFileInfo psfi, uint cbFileInfo, uint uFlags);

	[DllImport("shell32.dll", CharSet = CharSet.Unicode)]
	public static extern uint ExtractIconEx(string lpszFile, int nIconIndex, IntPtr[] phiconLarge, IntPtr[] phiconSmall, uint nIcons);

	[DllImport("shell32.dll")]
	public static extern void SHChangeNotify(uint wEventId, uint uFlags, IntPtr dwItem1, IntPtr dwItem2);

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	public static extern IntPtr LoadLibrary(string fileName);

	[DllImport("kernel32.dll", CharSet = CharSet.Ansi, SetLastError = true)]
	public static extern IntPtr GetProcAddress(IntPtr module, string procedureName);

	[DllImport("kernel32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool FreeLibrary(IntPtr module);

	public static uint RemoveRestorePoint(uint sequenceNumber)
	{
		IntPtr intPtr = LoadLibrary("srclient.dll");
		if (intPtr == IntPtr.Zero)
		{
			return (uint)Marshal.GetLastWin32Error();
		}
		try
		{
			IntPtr procAddress = GetProcAddress(intPtr, "SRRemoveRestorePoint");
			if (procAddress == IntPtr.Zero)
			{
				return (uint)Marshal.GetLastWin32Error();
			}
			return Marshal.GetDelegateForFunctionPointer<RemoveRestorePointDelegate>(procAddress)(sequenceNumber);
		}
		finally
		{
			FreeLibrary(intPtr);
		}
	}

	[DllImport("kernel32.dll", SetLastError = true)]
	public static extern IntPtr OpenProcess(uint desiredAccess, bool inheritHandle, int processId);

	[DllImport("iphlpapi.dll", SetLastError = true)]
	public static extern uint GetExtendedTcpTable(IntPtr pTcpTable, ref int dwOutBufLen, bool sort, int ipVersion, int tblClass, int reserved);

	[DllImport("iphlpapi.dll", SetLastError = true)]
	public static extern uint GetExtendedUdpTable(IntPtr pUdpTable, ref int dwOutBufLen, bool sort, int ipVersion, int tblClass, int reserved);

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern uint QueryDosDevice(string deviceName, StringBuilder targetPath, int maximumLength);

	[DllImport("gdi32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool DeleteObject(IntPtr handle);

	[DllImport("shell32.dll", CharSet = CharSet.Unicode)]
	private static extern int SHGetStockIconInfo(uint stockIconId, uint flags, ref StockIconInfo stockIconInfo);

	[DllImport("kernel32.dll")]
	private static extern void GetNativeSystemInfo(out SystemInfo systemInfo);

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
	private static extern int GetStagedPackagePathByFullName(string packageFullName, ref uint pathLength, StringBuilder path);

	[DllImport("shell32.dll", CharSet = CharSet.Unicode)]
	public static extern int SHParseDisplayName(string name, IntPtr bindContext, out IntPtr itemIdList, uint attributesIn, out uint attributesOut);

	[DllImport("shell32.dll")]
	public static extern int SHBindToParent(IntPtr itemIdList, ref Guid interfaceId, [MarshalAs(UnmanagedType.Interface)] out IShellFolder parent, out IntPtr childItemIdList);

	[DllImport("user32.dll", SetLastError = true)]
	public static extern IntPtr CreatePopupMenu();

	[DllImport("user32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool DestroyMenu(IntPtr menu);

	[DllImport("user32.dll", SetLastError = true)]
	public static extern int GetMenuItemCount(IntPtr menu);

	[DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool GetMenuItemInfo(IntPtr menu, uint item, [MarshalAs(UnmanagedType.Bool)] bool byPosition, ref MenuItemInfo itemInfo);

	public static List<MonitorModel> GetMonitors()
	{
		List<MonitorModel> list = new List<MonitorModel>();
		uint num = 0u;
		DISPLAY_DEVICE dISPLAY_DEVICE = default(DISPLAY_DEVICE);
		dISPLAY_DEVICE.cb = Marshal.SizeOf<DISPLAY_DEVICE>();
		DISPLAY_DEVICE lpDisplayDevice = dISPLAY_DEVICE;
		while (EnumDisplayDevices(null, num, ref lpDisplayDevice, 0u))
		{
			if ((lpDisplayDevice.StateFlags & DisplayDeviceStateFlags.AttachedToDesktop) != 0)
			{
				MonitorModel monitorModel = new MonitorModel
				{
					DeviceName = lpDisplayDevice.DeviceName
				};
				DEVMODE dEVMODE = default(DEVMODE);
				dEVMODE.dmSize = (ushort)Marshal.SizeOf<DEVMODE>();
				DEVMODE devMode = dEVMODE;
				if (EnumDisplaySettings(lpDisplayDevice.DeviceName, -1, ref devMode))
				{
					monitorModel.Width = (int)devMode.dmPelsWidth;
					monitorModel.Height = (int)devMode.dmPelsHeight;
					monitorModel.CurrentRefreshRate = (int)devMode.dmDisplayFrequency;
					monitorModel.BitsPerPel = (int)devMode.dmBitsPerPel;
					monitorModel.Orientation = (int)(devMode.dmDisplayOrientation * 90);
				}
				monitorModel.AvailableModes = new List<(int, int, int, int)>();
				dEVMODE = default(DEVMODE);
				dEVMODE.dmSize = (ushort)Marshal.SizeOf<DEVMODE>();
				DEVMODE devMode2 = dEVMODE;
				int num2 = 0;
				while (EnumDisplaySettings(lpDisplayDevice.DeviceName, num2++, ref devMode2))
				{
					monitorModel.AvailableModes.Add(((int)devMode2.dmPelsWidth, (int)devMode2.dmPelsHeight, (int)devMode2.dmDisplayFrequency, (int)devMode2.dmBitsPerPel));
				}
				if (monitorModel.AvailableModes.Count > 0)
				{
					(monitorModel.MaxWidth, monitorModel.MaxHeight, monitorModel.MaxRefreshRate, _) = (from m in monitorModel.AvailableModes
						orderby m.Width * m.Height, m.RefreshRate
						select m).Last();
				}
				else
				{
					monitorModel.MaxRefreshRate = monitorModel.CurrentRefreshRate;
					monitorModel.MaxWidth = monitorModel.Width;
					monitorModel.MaxHeight = monitorModel.Height;
				}
				GetMonitorDpi(lpDisplayDevice.DeviceName, out var dpiX, out var dpiY);
				monitorModel.DpiX = dpiX;
				monitorModel.DpiY = dpiY;
				string wmiInstanceName = GetWmiInstanceName(lpDisplayDevice.DeviceName);
				if (!string.IsNullOrEmpty(wmiInstanceName))
				{
					BasicDisplayParams monitorBasicDisplayParams = GetMonitorBasicDisplayParams(wmiInstanceName);
					monitorModel.PhysicalSizeMm = (monitorBasicDisplayParams.HorzSize, monitorBasicDisplayParams.VertSize);
					monitorModel.SupportsHdr = monitorBasicDisplayParams.SupportsHDR;
					MonitorId monitorId = GetMonitorId(wmiInstanceName);
					monitorModel.VendorId = monitorId.VendorId;
					monitorModel.ProductCode = monitorId.ProductCode;
					monitorModel.SerialNumber = monitorId.SerialNumber;
					monitorModel.ConnectionType = GetMonitorConnectionType(wmiInstanceName);
					monitorModel.CurrentBrightness = GetMonitorBrightness(wmiInstanceName);
					monitorModel.CurrentContrast = GetMonitorContrast(wmiInstanceName);
				}
				list.Add(monitorModel);
			}
			num++;
			lpDisplayDevice.cb = Marshal.SizeOf<DISPLAY_DEVICE>();
		}
		return list;
	}

	public static bool SetMonitorResolutionToMax(string deviceName)
	{
		MonitorModel monitorModel = GetMonitors().FirstOrDefault((MonitorModel x) => x.DeviceName.Equals(deviceName, StringComparison.OrdinalIgnoreCase));
		if (monitorModel == null || (monitorModel.Width == monitorModel.MaxWidth && monitorModel.Height == monitorModel.MaxHeight))
		{
			return false;
		}
		int currentRefreshRate = monitorModel.CurrentRefreshRate;
		int bitsPerPel = monitorModel.BitsPerPel;
		return ChangeDisplayMode(deviceName, monitorModel.MaxWidth, monitorModel.MaxHeight, bitsPerPel, currentRefreshRate) == 0;
	}

	public static bool SetMonitorRefreshRateToMax(string deviceName)
	{
		MonitorModel monitorModel = GetMonitors().FirstOrDefault((MonitorModel x) => x.DeviceName.Equals(deviceName, StringComparison.OrdinalIgnoreCase));
		if (monitorModel == null || monitorModel.MaxRefreshRate <= monitorModel.CurrentRefreshRate)
		{
			return false;
		}
		int width = monitorModel.Width;
		int height = monitorModel.Height;
		int bitsPerPel = monitorModel.BitsPerPel;
		return ChangeDisplayMode(deviceName, width, height, bitsPerPel, monitorModel.MaxRefreshRate) == 0;
	}

	[DllImport("kernel32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool QueryProcessCycleTime(IntPtr hProc, out ulong cycles);

	public static ulong GetCpuCycles(Process p)
	{
		if (!QueryProcessCycleTime(p.Handle, out var cycles))
		{
			return 0uL;
		}
		return cycles;
	}

	public static bool SetMonitorToMax(string deviceName)
	{
		MonitorModel monitorModel = GetMonitors().FirstOrDefault((MonitorModel x) => x.DeviceName.Equals(deviceName, StringComparison.OrdinalIgnoreCase));
		if (monitorModel == null || (monitorModel.MaxRefreshRate <= monitorModel.CurrentRefreshRate && monitorModel.Width == monitorModel.MaxWidth && monitorModel.Height == monitorModel.MaxHeight))
		{
			return false;
		}
		int bitsPerPel = monitorModel.BitsPerPel;
		return ChangeDisplayMode(deviceName, monitorModel.MaxWidth, monitorModel.MaxHeight, bitsPerPel, monitorModel.MaxRefreshRate) == 0;
	}

	[DllImport("shcore.dll")]
	private static extern int GetDpiForMonitor(IntPtr hmonitor, Monitor_DPI_Type dpiType, out uint dpiX, out uint dpiY);

	private static void GetMonitorDpi(string deviceName, out float dpiX, out float dpiY)
	{
		dpiX = (dpiY = 96f);
	}

	private static string GetWmiInstanceName(string deviceName)
	{
		return null;
	}

	private static BasicDisplayParams GetMonitorBasicDisplayParams(string instanceName)
	{
		BasicDisplayParams result = default(BasicDisplayParams);
		foreach (ManagementObject item in new ManagementObjectSearcher("root\\wmi", "SELECT * FROM WmiMonitorBasicDisplayParams WHERE InstanceName='" + instanceName + "'").Get())
		{
			result.HorzSize = Convert.ToInt32(item["MaxHorizontalImageSize"]);
			result.VertSize = Convert.ToInt32(item["MaxVerticalImageSize"]);
			result.SupportsHDR = Convert.ToBoolean(item["SupportsHDR"]);
		}
		return result;
	}

	private static MonitorId GetMonitorId(string instanceName)
	{
		MonitorId result = default(MonitorId);
		foreach (ManagementObject item in new ManagementObjectSearcher("root\\wmi", "SELECT * FROM WmiMonitorID WHERE InstanceName='" + instanceName + "'").Get())
		{
			result.VendorId = Encoding.ASCII.GetString(Array.ConvertAll((ushort[])item["ManufacturerName"], Convert.ToByte)).Trim();
			result.ProductCode = Encoding.ASCII.GetString(Array.ConvertAll((ushort[])item["ProductCodeID"], Convert.ToByte)).Trim();
			result.SerialNumber = Encoding.ASCII.GetString(Array.ConvertAll((ushort[])item["SerialNumberID"], Convert.ToByte)).Trim();
		}
		return result;
	}

	private static MonitorConnectionType GetMonitorConnectionType(string instanceName)
	{
		using (ManagementObjectCollection.ManagementObjectEnumerator managementObjectEnumerator = new ManagementObjectSearcher("root\\wmi", "SELECT * FROM WmiMonitorConnectionParams WHERE InstanceName='" + instanceName + "'").Get().GetEnumerator())
		{
			if (managementObjectEnumerator.MoveNext())
			{
				return Convert.ToInt32(((ManagementObject)managementObjectEnumerator.Current)["VideoOutputTechnology"]) switch
				{
					5 => MonitorConnectionType.Hdmi, 
					10 => MonitorConnectionType.DisplayPort, 
					2 => MonitorConnectionType.Dvi, 
					0 => MonitorConnectionType.Vga, 
					15 => MonitorConnectionType.UsbC, 
					_ => MonitorConnectionType.Other, 
				};
			}
		}
		return MonitorConnectionType.Unknown;
	}

	private static byte GetMonitorBrightness(string instanceName)
	{
		using (ManagementObjectCollection.ManagementObjectEnumerator managementObjectEnumerator = new ManagementObjectSearcher("root\\wmi", "SELECT CurrentBrightness FROM WmiMonitorBrightness WHERE InstanceName='" + instanceName + "'").Get().GetEnumerator())
		{
			if (managementObjectEnumerator.MoveNext())
			{
				return Convert.ToByte(((ManagementObject)managementObjectEnumerator.Current)["CurrentBrightness"]);
			}
		}
		return 0;
	}

	private static byte GetMonitorContrast(string instanceName)
	{
		using (ManagementObjectCollection.ManagementObjectEnumerator managementObjectEnumerator = new ManagementObjectSearcher("root\\wmi", "SELECT CurrentContrast FROM WmiMonitorContrast WHERE InstanceName='" + instanceName + "'").Get().GetEnumerator())
		{
			if (managementObjectEnumerator.MoveNext())
			{
				return Convert.ToByte(((ManagementObject)managementObjectEnumerator.Current)["CurrentContrast"]);
			}
		}
		return 0;
	}

	[DllImport("user32.dll", CharSet = CharSet.Ansi)]
	private static extern bool EnumDisplayDevices(string lpDevice, uint iDevNum, ref DISPLAY_DEVICE lpDisplayDevice, uint dwFlags);

	[DllImport("user32.dll", CharSet = CharSet.Ansi)]
	private static extern bool EnumDisplaySettings(string deviceName, int modeNum, ref DEVMODE devMode);

	[DllImport("user32.dll", CharSet = CharSet.Ansi)]
	private static extern int ChangeDisplaySettingsEx(string lpszDeviceName, ref DEVMODE lpDevMode, IntPtr hwnd, uint dwFlags, IntPtr lParam);

	public static int ChangeDisplayMode(string deviceName, int width, int height, int bitsPerPel, int frequency)
	{
		DEVMODE dEVMODE = default(DEVMODE);
		dEVMODE.dmSize = (ushort)Marshal.SizeOf<DEVMODE>();
		DEVMODE lpDevMode = dEVMODE;
		lpDevMode.dmPelsWidth = (uint)width;
		lpDevMode.dmPelsHeight = (uint)height;
		lpDevMode.dmBitsPerPel = (uint)bitsPerPel;
		lpDevMode.dmDisplayFrequency = (uint)frequency;
		lpDevMode.dmFields = 14155776u;
		return ChangeDisplaySettingsEx(deviceName, ref lpDevMode, IntPtr.Zero, 9u, IntPtr.Zero);
	}

	[DllImport("ntdll.dll")]
	public static extern int NtQuerySystemInformation(SYSTEM_INFORMATION_CLASS sysInfoClass, IntPtr systemInfo, uint systemInfoLength, out uint returnLength);

	[DllImport("psapi.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool GetPerformanceInfo(out PerformanceInformation PerformanceInformation, [In] int Size);

	[DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	public static extern IntPtr SetWindowsHookEx(int idHook, LowLevelMouseProc lpfn, IntPtr hMod, uint dwThreadId);

	[DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool UnhookWindowsHookEx(IntPtr hhk);

	[DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	public static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);

	[DllImport("Wintrust.dll")]
	public static extern uint WinVerifyTrust(IntPtr hWnd, IntPtr pgActionID, IntPtr pWinTrustData);

	[DllImport("shfolder.dll", CharSet = CharSet.Auto)]
	public static extern int SHGetFolderPath(IntPtr hwndOwner, int nFolder, IntPtr hToken, int dwFlags, StringBuilder lpszPath);

	[DllImport("setupapi", CharSet = CharSet.Unicode)]
	public static extern int SetupDiGetClassDescription([MarshalAs(UnmanagedType.LPStruct)] Guid ClassGuid, StringBuilder ClassDescription, int ClassDescriptionSize, ref int RequiredSize);

	[DllImport("setupapi")]
	public static extern bool SetupDiLoadClassIcon([MarshalAs(UnmanagedType.LPStruct)] Guid ClassGuid, out IntPtr LargeIcon, IntPtr MiniIconIndex);

	[DllImport("user32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool DestroyIcon(IntPtr handle);

	[DllImport("shlwapi", CharSet = CharSet.Unicode)]
	public static extern int PathParseIconLocation(string pszIconFile);

	[DllImport("user32", CharSet = CharSet.Unicode)]
	public static extern IntPtr LoadImage(IntPtr hInst, IntPtr name, int type, int cx, int cy, int fuLoad);

	[DllImport("advapi32.dll", SetLastError = true)]
	public static extern bool LookupPrivilegeValue(string host, string name, ref long pluid);

	[DllImport("advapi32.dll", SetLastError = true)]
	public static extern bool AdjustTokenPrivileges(IntPtr htok, bool disall, ref TokPriv1Luid newst, int len, IntPtr prev, IntPtr relen);

	[DllImport("ntdll.dll", SetLastError = true)]
	public static extern uint NtSetSystemInformation(int InfoClass, ref int Info, int Length);

	[DllImport("psapi.dll")]
	public static extern int EmptyWorkingSet(IntPtr hwProc);

	[DllImport("PowrProf.dll")]
	public static extern uint PowerEnumerate(IntPtr RootPowerKey, IntPtr SchemeGuid, IntPtr SubGroupOfPowerSettingGuid, uint AcessFlags, uint Index, ref Guid Buffer, ref uint BufferSize);

	[DllImport("PowrProf.dll")]
	public static extern uint PowerReadFriendlyName(IntPtr RootPowerKey, ref Guid SchemeGuid, IntPtr SubGroupOfPowerSettingGuid, IntPtr PowerSettingGuid, IntPtr Buffer, ref uint BufferSize);

	[DllImport("user32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool SystemParametersInfo(uint uiAction, uint uiParam, bool pvParam, uint fWinIni);

	[DllImport("user32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool SystemParametersInfo(uint uiAction, uint uiParam, ref ANIMATIONINFO pvParam, uint fWinIni);

	[DllImport("user32.dll", SetLastError = true)]
	public static extern bool SystemParametersInfo(uint uiAction, uint uiParam, uint pvParam, uint fWinIni);

	[DllImport("gdi32.dll")]
	public static extern uint GetPixel(IntPtr hdc, int nXPos, int nYPos);

	[DllImport("user32.dll")]
	public static extern IntPtr GetDC(IntPtr hWnd);

	[DllImport("user32.dll")]
	public static extern IntPtr GetWindowDC(IntPtr hWnd);

	[DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	public static extern IntPtr GetModuleHandle(string lpModuleName);

	[DllImport("kernel32.dll")]
	public static extern IntPtr OpenThread(ThreadAccess dwDesiredAccess, bool bInheritHandle, uint dwThreadId);

	[DllImport("kernel32.dll")]
	public static extern uint SuspendThread(IntPtr hThread);

	[DllImport("kernel32.dll")]
	public static extern int ResumeThread(IntPtr hThread);

	[DllImport("kernel32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool CloseHandle(IntPtr handle);

	[DllImport("user32.dll")]
	public static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

	[DllImport("ntdll.dll")]
	public static extern int NtQueryInformationProcess(IntPtr processHandle, int processInformationClass, out int processInformation, int processInformationLength, out int returnLength);

	[DllImport("ntdll.dll")]
	public static extern int NtQueryInformationProcess(IntPtr processHandle, int processInformationClass, out uint processInformation, int processInformationLength, out int returnLength);

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
	public static extern bool GetVolumeInformationW(string rootPathName, StringBuilder? volumeNameBuffer, int volumeNameSize, out uint volumeSerialNumber, out uint maximumComponentLength, out uint fileSystemFlags, StringBuilder? fileSystemNameBuffer, int nFileSystemNameSize);

	[DllImport("advapi32.dll", SetLastError = true)]
	public static extern bool AuditQuerySystemPolicy([In] Guid[] pSubCategoryGuids, uint dwPolicyCount, out IntPtr ppAuditPolicy);

	[DllImport("advapi32.dll")]
	public static extern void AuditFree(IntPtr buffer);
}
