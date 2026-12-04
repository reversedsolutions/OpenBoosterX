using System;
using System.Runtime.InteropServices;
using System.Text;

namespace PIManagerX;

public static class BoosterXWin32
{
	public struct ProcessPowerThrottlingState
	{
		public uint Version;

		public uint ControlMask;

		public uint StateMask;
	}

	public struct NativeSystemInfo
	{
		public ushort ProcessorArchitecture;

		public ushort Reserved;

		public uint PageSize;

		public IntPtr MinimumApplicationAddress;

		public IntPtr MaximumApplicationAddress;

		public UIntPtr ActiveProcessorMask;

		public uint NumberOfProcessors;

		public uint ProcessorType;

		public uint AllocationGranularity;

		public ushort ProcessorLevel;

		public ushort ProcessorRevision;
	}

	public struct SystemPowerStatus
	{
		public byte AcLineStatus;

		public byte BatteryFlag;

		public byte BatteryLifePercent;

		public byte SystemStatusFlag;

		public uint BatteryLifeTime;

		public uint BatteryFullLifeTime;
	}

	public struct FileTime
	{
		public uint LowDateTime;

		public uint HighDateTime;
	}

	public struct GroupAffinity
	{
		public UIntPtr Mask;

		public ushort Group;

		public ushort Reserved0;

		public ushort Reserved1;

		public ushort Reserved2;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	public struct StartupInfo
	{
		public int Cb;

		public string Reserved;

		public string Desktop;

		public string Title;

		public int X;

		public int Y;

		public int XSize;

		public int YSize;

		public int XCountChars;

		public int YCountChars;

		public int FillAttribute;

		public int Flags;

		public short ShowWindow;

		public short Reserved2;

		public IntPtr ReservedPointer;

		public IntPtr StdInput;

		public IntPtr StdOutput;

		public IntPtr StdError;
	}

	public struct ProcessInformation
	{
		public IntPtr Process;

		public IntPtr Thread;

		public uint ProcessId;

		public uint ThreadId;
	}

	public struct JobObjectBasicLimitInformation
	{
		public long PerProcessUserTimeLimit;

		public long PerJobUserTimeLimit;

		public uint LimitFlags;

		public UIntPtr MinimumWorkingSetSize;

		public UIntPtr MaximumWorkingSetSize;

		public uint ActiveProcessLimit;

		public UIntPtr Affinity;

		public uint PriorityClass;

		public uint SchedulingClass;
	}

	public struct IoCounters
	{
		public ulong ReadOperationCount;

		public ulong WriteOperationCount;

		public ulong OtherOperationCount;

		public ulong ReadTransferCount;

		public ulong WriteTransferCount;

		public ulong OtherTransferCount;
	}

	public struct JobObjectExtendedLimitInformation
	{
		public JobObjectBasicLimitInformation BasicLimitInformation;

		public IoCounters IoInfo;

		public UIntPtr ProcessMemoryLimit;

		public UIntPtr JobMemoryLimit;

		public UIntPtr PeakProcessMemoryUsed;

		public UIntPtr PeakJobMemoryUsed;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	public struct OsVersionInfoEx
	{
		public int Size;

		public int Major;

		public int Minor;

		public int Build;

		public int PlatformId;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
		public string ServicePack;

		public ushort ServicePackMajor;

		public ushort ServicePackMinor;

		public ushort SuiteMask;

		public byte ProductType;

		public byte Reserved;
	}

	public struct SpDevinfoData
	{
		public uint Size;

		public Guid ClassGuid;

		public uint DevInst;

		public IntPtr Reserved;
	}

	public struct NativeRect
	{
		public int Left;

		public int Top;

		public int Right;

		public int Bottom;
	}

	public static readonly IntPtr InvalidHandleValue = new IntPtr(-1);

	[DllImport("kernel32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool GetProcessInformation(IntPtr process, int processInformationClass, ref ProcessPowerThrottlingState processInformation, uint processInformationLength);

	[DllImport("kernel32.dll", SetLastError = true)]
	public static extern IntPtr VirtualAlloc(IntPtr address, UIntPtr size, uint allocationType, uint protection);

	[DllImport("kernel32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool VirtualProtect(IntPtr address, UIntPtr size, uint newProtection, out uint oldProtection);

	[DllImport("kernel32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool VirtualFree(IntPtr address, UIntPtr size, uint freeType);

	[DllImport("kernel32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool FlushInstructionCache(IntPtr process, IntPtr address, UIntPtr size);

	[DllImport("kernel32.dll")]
	public static extern void GetSystemInfo(out NativeSystemInfo systemInfo);

	[DllImport("kernel32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool GetSystemCpuSetInformation(IntPtr information, uint bufferLength, out uint returnedLength, IntPtr process, uint flags);

	[DllImport("kernel32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool GetSystemPowerStatus(out SystemPowerStatus systemPowerStatus);

	[DllImport("kernel32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool GetSystemTimes(out FileTime idleTime, out FileTime kernelTime, out FileTime userTime);

	[DllImport("kernel32.dll")]
	public static extern uint GetActiveProcessorCount(ushort groupNumber);

	[DllImport("kernel32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool GetLogicalProcessorInformationEx(int relationshipType, IntPtr buffer, ref int returnedLength);

	[DllImport("kernel32.dll")]
	public static extern IntPtr GetCurrentThread();

	[DllImport("kernel32.dll")]
	public static extern IntPtr GetCurrentProcess();

	[DllImport("kernel32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool SetThreadGroupAffinity(IntPtr thread, ref GroupAffinity groupAffinity, out GroupAffinity previousGroupAffinity);

	[DllImport("kernel32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool GetExitCodeProcess(IntPtr process, out uint exitCode);

	[DllImport("kernel32.dll", SetLastError = true)]
	public static extern uint ResumeThread(IntPtr thread);

	[DllImport("kernel32.dll", SetLastError = true)]
	public static extern uint WaitForSingleObject(IntPtr handle, uint milliseconds);

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool CreateProcessW(string applicationName, StringBuilder commandLine, IntPtr processAttributes, IntPtr threadAttributes, bool inheritHandles, uint creationFlags, IntPtr environment, string currentDirectory, ref StartupInfo startupInfo, out ProcessInformation processInformation);

	[DllImport("kernel32.dll", SetLastError = true)]
	public static extern IntPtr CreateJobObject(IntPtr jobAttributes, string name);

	[DllImport("kernel32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool SetInformationJobObject(IntPtr job, uint informationClass, IntPtr jobObjectInformation, uint jobObjectInformationLength);

	[DllImport("kernel32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool AssignProcessToJobObject(IntPtr job, IntPtr process);

	[DllImport("kernel32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool TerminateJobObject(IntPtr job, uint exitCode);

	[DllImport("advapi32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool OpenProcessToken(IntPtr processHandle, uint desiredAccess, out IntPtr tokenHandle);

	[DllImport("advapi32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool GetTokenInformation(IntPtr tokenHandle, int tokenInformationClass, IntPtr tokenInformation, int tokenInformationLength, out int returnLength);

	[DllImport("advapi32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool DuplicateTokenEx(IntPtr existingToken, uint desiredAccess, IntPtr tokenAttributes, int impersonationLevel, int tokenType, out IntPtr newToken);

	[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool CreateProcessWithTokenW(IntPtr token, uint logonFlags, string applicationName, StringBuilder commandLine, uint creationFlags, IntPtr environment, string currentDirectory, ref StartupInfo startupInfo, out ProcessInformation processInformation);

	[DllImport("ntdll.dll", CharSet = CharSet.Unicode)]
	public static extern int RtlGetVersion(ref OsVersionInfoEx versionInfo);

	[DllImport("powrprof.dll")]
	public static extern uint CallNtPowerInformation(int informationLevel, IntPtr inputBuffer, uint inputBufferLength, IntPtr outputBuffer, uint outputBufferLength);

	[DllImport("powrprof.dll")]
	public static extern uint PowerEnumerate(IntPtr rootPowerKey, ref Guid schemeGuid, ref Guid subgroupGuid, uint accessFlags, uint index, ref Guid buffer, ref uint bufferSize);

	[DllImport("powrprof.dll")]
	public static extern uint PowerReadACDefaultIndex(IntPtr rootPowerKey, ref Guid schemePersonalityGuid, ref Guid subgroupGuid, ref Guid settingGuid, out uint value);

	[DllImport("powrprof.dll")]
	public static extern uint PowerReadDCDefaultIndex(IntPtr rootPowerKey, ref Guid schemePersonalityGuid, ref Guid subgroupGuid, ref Guid settingGuid, out uint value);

	[DllImport("powrprof.dll")]
	public static extern uint PowerSettingAccessCheck(uint accessFlags, ref Guid powerGuid);

	[DllImport("powrprof.dll")]
	public static extern uint PowerWriteACValueIndex(IntPtr rootPowerKey, ref Guid schemeGuid, ref Guid subgroupGuid, ref Guid settingGuid, uint value);

	[DllImport("powrprof.dll")]
	public static extern uint PowerWriteDCValueIndex(IntPtr rootPowerKey, ref Guid schemeGuid, ref Guid subgroupGuid, ref Guid settingGuid, uint value);

	[DllImport("powrprof.dll")]
	public static extern uint PowerReadValueMin(IntPtr rootPowerKey, ref Guid subgroupGuid, ref Guid settingGuid, out uint value);

	[DllImport("powrprof.dll")]
	public static extern uint PowerReadValueMax(IntPtr rootPowerKey, ref Guid subgroupGuid, ref Guid settingGuid, out uint value);

	[DllImport("powrprof.dll")]
	public static extern uint PowerDuplicateScheme(IntPtr rootPowerKey, ref Guid sourceSchemeGuid, ref IntPtr destinationSchemeGuid);

	[DllImport("powrprof.dll")]
	public static extern uint PowerDeleteScheme(IntPtr rootPowerKey, ref Guid schemeGuid);

	[DllImport("powrprof.dll")]
	public static extern uint PowerSetActiveScheme(IntPtr rootPowerKey, ref Guid schemeGuid);

	[DllImport("setupapi.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	public static extern IntPtr SetupDiGetClassDevsW(IntPtr classGuid, string enumerator, IntPtr hwndParent, uint flags);

	[DllImport("setupapi.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool SetupDiEnumDeviceInfo(IntPtr deviceInfoSet, uint memberIndex, ref SpDevinfoData deviceInfoData);

	[DllImport("setupapi.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool SetupDiGetDeviceRegistryPropertyW(IntPtr deviceInfoSet, ref SpDevinfoData deviceInfoData, uint property, out uint propertyRegDataType, byte[] propertyBuffer, uint propertyBufferSize, out uint requiredSize);

	[DllImport("setupapi.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool SetupDiGetDeviceInstanceIdW(IntPtr deviceInfoSet, ref SpDevinfoData deviceInfoData, StringBuilder deviceInstanceId, int deviceInstanceIdSize, out int requiredSize);

	[DllImport("setupapi.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool SetupDiDestroyDeviceInfoList(IntPtr deviceInfoSet);

	[DllImport("cfgmgr32.dll")]
	public static extern int CM_Get_DevNode_Status(out uint status, out uint problemNumber, uint deviceInstance, uint flags);

	[DllImport("user32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool GetWindowRect(IntPtr windowHandle, out NativeRect windowRect);

	[DllImport("user32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool IsIconic(IntPtr windowHandle);

	[DllImport("user32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool ShowWindowAsync(IntPtr windowHandle, int command);

	[DllImport("user32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool SetForegroundWindow(IntPtr windowHandle);

	[DllImport("user32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool AllowSetForegroundWindow(uint processId);

	[DllImport("kernel32.dll")]
	public static extern ulong GetTickCount64();
}
