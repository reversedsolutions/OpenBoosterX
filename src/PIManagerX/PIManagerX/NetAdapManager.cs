using System;
using System.Runtime.InteropServices;
using System.Text;

namespace PIManagerX;

public class NetAdapManager
{
	public struct SP_DEVINFO_DATA
	{
		public uint cbSize;

		public Guid ClassGuid;

		public uint DevInst;

		public IntPtr Reserved;
	}

	public struct SP_CLASSINSTALL_HEADER
	{
		public uint cbSize;

		public uint InstallFunction;
	}

	public struct SP_PROPCHANGE_PARAMS
	{
		public SP_CLASSINSTALL_HEADER ClassInstallHeader;

		public uint StateChange;

		public uint Scope;

		public uint HwProfile;
	}

	public const uint SPDRP_FRIENDLYNAME = 12u;

	public const uint SPDRP_DEVICEDESC = 0u;

	public const uint SPDRP_DRIVER = 9u;

	public static Guid GUID_DEVCLASS_NET = new Guid("4d36e972-e325-11ce-bfc1-08002be10318");

	public const uint DIGCF_PRESENT = 2u;

	public const uint DIGCF_PROFILE = 8u;

	public const uint DIF_PROPERTYCHANGE = 18u;

	public const uint DICS_FLAG_GLOBAL = 1u;

	public const uint DICS_DISABLE = 2u;

	public const uint DICS_ENABLE = 1u;

	[DllImport("setupapi.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	public static extern IntPtr SetupDiGetClassDevs(ref Guid ClassGuid, IntPtr Enumerator, IntPtr hwndParent, uint Flags);

	[DllImport("setupapi.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	public static extern bool SetupDiEnumDeviceInfo(IntPtr DeviceInfoSet, uint MemberIndex, ref SP_DEVINFO_DATA DeviceInfoData);

	[DllImport("setupapi.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	public static extern bool SetupDiGetDeviceInstanceId(IntPtr DeviceInfoSet, ref SP_DEVINFO_DATA DeviceInfoData, StringBuilder DeviceInstanceId, int DeviceInstanceIdSize, out int RequiredSize);

	[DllImport("setupapi.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	public static extern bool SetupDiGetDeviceRegistryProperty(IntPtr DeviceInfoSet, ref SP_DEVINFO_DATA DeviceInfoData, uint Property, out uint PropertyRegDataType, byte[] PropertyBuffer, uint PropertyBufferSize, out uint RequiredSize);

	[DllImport("setupapi.dll", SetLastError = true)]
	public static extern bool SetupDiDestroyDeviceInfoList(IntPtr DeviceInfoSet);

	[DllImport("setupapi.dll", SetLastError = true)]
	public static extern bool SetupDiSetClassInstallParams(IntPtr hDevInfo, ref SP_DEVINFO_DATA data, ref SP_PROPCHANGE_PARAMS param, int size);

	[DllImport("setupapi.dll", SetLastError = true)]
	public static extern bool SetupDiCallClassInstaller(uint installFunction, IntPtr hDevInfo, ref SP_DEVINFO_DATA data);

	[DllImport("iphlpapi.dll", SetLastError = true)]
	public static extern uint GetBestInterface(uint dwDestAddr, out int pdwBestIfIndex);
}
