using System;
using System.Runtime.InteropServices;
using System.Text;

namespace DevicesHelper;

public class Native
{
	public struct DEV_BROADCAST_HANDLE
	{
		public int dbch_size;

		public int dbch_devicetype;

		public int dbch_reserved;

		public IntPtr dbch_handle;

		public IntPtr dbch_hdevnotify;

		public Guid dbch_eventguid;

		public long dbch_nameoffset;

		public byte dbch_data;

		public byte dbch_data1;
	}

	[StructLayout(LayoutKind.Sequential)]
	public class DEV_BROADCAST_DEVICEINTERFACE
	{
		public int dbcc_size;

		public int dbcc_devicetype;

		public int dbcc_reserved;
	}

	[StructLayout(LayoutKind.Sequential)]
	public class SP_DEVINFO_DATA
	{
		public int cbSize;

		public Guid classGuid;

		public uint devInst;

		public ulong reserved;
	}

	[StructLayout(LayoutKind.Sequential)]
	public class SP_DEVINSTALL_PARAMS
	{
		public int cbSize;

		public int Flags;

		public int FlagsEx;

		public IntPtr hwndParent;

		public IntPtr InstallMsgHandler;

		public IntPtr InstallMsgHandlerContext;

		public IntPtr FileQueue;

		public IntPtr ClassInstallReserved;

		public int Reserved;

		[MarshalAs(UnmanagedType.LPTStr)]
		public string DriverPath;
	}

	[StructLayout(LayoutKind.Sequential)]
	public class SP_PROPCHANGE_PARAMS
	{
		public SP_CLASSINSTALL_HEADER ClassInstallHeader = new SP_CLASSINSTALL_HEADER();

		public int StateChange;

		public int Scope;

		public int HwProfile;
	}

	[StructLayout(LayoutKind.Sequential)]
	public class SP_CLASSINSTALL_HEADER
	{
		public int cbSize;

		public int InstallFunction;
	}

	public const int DIGCF_ALLCLASSES = 4;

	public const int DIGCF_PRESENT = 2;

	public const int INVALID_HANDLE_VALUE = -1;

	public const int SPDRP_DEVICEDESC = 0;

	public const int SPDRP_HARDWAREID = 1;

	public const int SPDRP_FRIENDLYNAME = 12;

	public const int SPDRP_CLASS = 7;

	public const int SPDRP_CLASSGUID = 8;

	public const int SPDRP_DRIVER = 9;

	public const int SPDRP_MFG = 11;

	public const int MAX_DEV_LEN = 1000;

	public const int DEVICE_NOTIFY_WINDOW_HANDLE = 0;

	public const int DEVICE_NOTIFY_SERVICE_HANDLE = 1;

	public const int DEVICE_NOTIFY_ALL_INTERFACE_CLASSES = 4;

	public const int DBT_DEVTYP_DEVICEINTERFACE = 5;

	public const int DBT_DEVNODES_CHANGED = 7;

	public const int WM_DEVICECHANGE = 537;

	public const int DIF_PROPERTYCHANGE = 18;

	public const int DICS_FLAG_GLOBAL = 1;

	public const int DICS_FLAG_CONFIGSPECIFIC = 2;

	public const int DICS_ENABLE = 1;

	public const int DICS_DISABLE = 2;

	public const int DN_ROOT_ENUMERATED = 1;

	public const int DN_DRIVER_LOADED = 2;

	public const int DN_ENUM_LOADED = 4;

	public const int DN_STARTED = 8;

	public const int DN_MANUAL = 16;

	public const int DN_NEED_TO_ENUM = 32;

	public const int DN_NOT_FIRST_TIME = 64;

	public const int DN_HARDWARE_ENUM = 128;

	public const int DN_LIAR = 256;

	public const int DN_HAS_MARK = 512;

	public const int DN_HAS_PROBLEM = 1024;

	public const int DN_FILTERED = 2048;

	public const int DN_MOVED = 4096;

	public const int DN_DISABLEABLE = 8192;

	public const int DN_REMOVABLE = 16384;

	public const int DN_PRIVATE_PROBLEM = 32768;

	public const int DN_MF_PARENT = 65536;

	public const int DN_MF_CHILD = 131072;

	public const int DN_WILL_BE_REMOVED = 262144;

	public const int CR_SUCCESS = 0;

	[DllImport("user32.dll", CharSet = CharSet.Auto)]
	public static extern IntPtr RegisterDeviceNotification(IntPtr hRecipient, DEV_BROADCAST_DEVICEINTERFACE NotificationFilter, uint Flags);

	[DllImport("user32.dll", CharSet = CharSet.Auto)]
	public static extern uint UnregisterDeviceNotification(IntPtr hHandle);

	[DllImport("setupapi.dll", SetLastError = true)]
	public static extern IntPtr SetupDiGetClassDevs(ref Guid gClass, uint iEnumerator, IntPtr hParent, uint nFlags);

	[DllImport("setupapi.dll", SetLastError = true)]
	public static extern int SetupDiDestroyDeviceInfoList(IntPtr lpInfoSet);

	[DllImport("setupapi.dll", SetLastError = true)]
	public static extern bool SetupDiEnumDeviceInfo(IntPtr lpInfoSet, uint dwIndex, SP_DEVINFO_DATA devInfoData);

	[DllImport("setupapi.dll", SetLastError = true)]
	public static extern bool SetupDiGetDeviceRegistryProperty(IntPtr lpInfoSet, SP_DEVINFO_DATA DeviceInfoData, uint Property, uint PropertyRegDataType, StringBuilder PropertyBuffer, uint PropertyBufferSize, IntPtr RequiredSize);

	[DllImport("setupapi.dll", CharSet = CharSet.Auto, SetLastError = true)]
	public static extern bool SetupDiSetClassInstallParams(IntPtr DeviceInfoSet, IntPtr DeviceInfoData, IntPtr ClassInstallParams, int ClassInstallParamsSize);

	[DllImport("setupapi.dll", CharSet = CharSet.Auto)]
	public static extern bool SetupDiCallClassInstaller(uint InstallFunction, IntPtr DeviceInfoSet, IntPtr DeviceInfoData);

	[DllImport("setupapi.dll", SetLastError = true)]
	public static extern int CM_Get_DevNode_Status(out uint status, out uint probNum, uint devInst, int flags);

	[DllImport("setupapi.dll", SetLastError = true)]
	public static extern bool SetupDiChangeState(IntPtr deviceInfoSet, [In] ref SP_DEVINFO_DATA deviceInfoData);

	[DllImport("setupapi.dll", CharSet = CharSet.Auto, SetLastError = true)]
	public static extern bool SetupDiGetDeviceInstanceId(IntPtr DeviceInfoSet, SP_DEVINFO_DATA DeviceInfoData, StringBuilder DeviceInstanceId, int DeviceInstanceIdSize, out int RequiredSize);
}
