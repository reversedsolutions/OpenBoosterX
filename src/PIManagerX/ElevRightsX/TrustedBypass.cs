using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.ServiceProcess;
using System.Text.RegularExpressions;
using Microsoft.Win32;

namespace ElevRightsX;

public class TrustedBypass
{
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	private struct STARTUPINFOEX
	{
		public STARTUPINFO StartupInfo;

		public IntPtr lpAttributeList;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	private struct STARTUPINFO
	{
		public int cb;

		public string lpReserved;

		public string lpDesktop;

		public string lpTitle;

		public int dwX;

		public int dwY;

		public int dwXSize;

		public int dwYSize;

		public int dwXCountChars;

		public int dwYCountChars;

		public int dwFillAttribute;

		public int dwFlags;

		public short wShowWindow;

		public short cbReserved2;

		public IntPtr lpReserved2;

		public IntPtr hStdInput;

		public IntPtr hStdOutput;

		public IntPtr hStdError;
	}

	internal struct PROCESS_INFORMATION
	{
		public IntPtr hProcess;

		public IntPtr hThread;

		public int dwProcessId;

		public int dwThreadId;
	}

	public struct SECURITY_ATTRIBUTES
	{
		public int nLength;

		public IntPtr lpSecurityDescriptor;

		[MarshalAs(UnmanagedType.Bool)]
		public bool bInheritHandle;
	}

	private struct LUID
	{
		public uint LowPart;

		public int HighPart;
	}

	private struct LUID_AND_ATTRIBUTES
	{
		public LUID Luid;

		public uint Attributes;
	}

	private struct TOKEN_PRIVILEGES
	{
		public uint PrivilegeCount;

		public LUID_AND_ATTRIBUTES Privileges;
	}

	private enum TOKEN_INFORMATION_CLASS
	{
		TokenUser = 1,
		TokenGroups,
		TokenPrivileges,
		TokenOwner,
		TokenPrimaryGroup,
		TokenDefaultDacl,
		TokenSource,
		TokenType,
		TokenImpersonationLevel,
		TokenStatistics,
		TokenRestrictedSids,
		TokenSessionId
	}

	[Flags]
	public enum ProcessAccessFlags : uint
	{
		All = 0x1F0FFFu,
		Terminate = 1u,
		CreateThread = 2u,
		VirtualMemoryOperation = 8u,
		VirtualMemoryRead = 0x10u,
		VirtualMemoryWrite = 0x20u,
		DuplicateHandle = 0x40u,
		CreateProcess = 0x80u,
		SetQuota = 0x100u,
		SetInformation = 0x200u,
		QueryInformation = 0x400u,
		QueryLimitedInformation = 0x1000u,
		Synchronize = 0x100000u
	}

	[Flags]
	private enum HANDLE_FLAGS : uint
	{
		None = 0u,
		INHERIT = 1u,
		PROTECT_FROM_CLOSE = 2u
	}

	private enum SECURITY_IMPERSONATION_LEVEL
	{
		SecurityAnonymous,
		SecurityIdentification,
		SecurityImpersonation,
		SecurityDelegation
	}

	private enum TOKEN_TYPE
	{
		TokenPrimary = 1,
		TokenImpersonation
	}

	private const uint TOKEN_ADJUST_PRIVILEGES = 32u;

	private const uint TOKEN_QUERY_ACCESS = 8u;

	private const uint SE_PRIVILEGE_ENABLED = 2u;

	private const string SE_INCREASE_QUOTA_NAME = "SeIncreaseQuotaPrivilege";

	private const string SE_ASSIGN_PRIMARY_NAME = "SeAssignPrimaryTokenPrivilege";

	private const string SE_IMPERSONATE_NAME = "SeImpersonatePrivilege";

	public static string TrustedCrack(string args, bool visible)
	{
		ServiceController serviceController = new ServiceController
		{
			ServiceName = "TrustedInstaller"
		};
		try
		{
			if (serviceController.StartType == ServiceStartMode.Disabled)
			{
				Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Services\\TrustedInstaller", writable: true).SetValue("Start", 3);
			}
			if (serviceController.Status != ServiceControllerStatus.Running)
			{
				serviceController.Start();
			}
		}
		catch
		{
		}
		return Run(Process.GetProcessesByName("TrustedInstaller")[0].Id, args, visible);
	}

	[DllImport("kernel32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool CreateProcess(string lpApplicationName, string lpCommandLine, ref SECURITY_ATTRIBUTES lpProcessAttributes, ref SECURITY_ATTRIBUTES lpThreadAttributes, bool bInheritHandles, uint dwCreationFlags, IntPtr lpEnvironment, string lpCurrentDirectory, [In] ref STARTUPINFOEX lpStartupInfo, out PROCESS_INFORMATION lpProcessInformation);

	[DllImport("kernel32.dll", SetLastError = true)]
	public static extern IntPtr OpenProcess(ProcessAccessFlags processAccess, bool bInheritHandle, int processId);

	[DllImport("kernel32.dll", SetLastError = true)]
	public static extern uint WaitForSingleObject(IntPtr handle, uint milliseconds);

	[DllImport("kernel32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool UpdateProcThreadAttribute(IntPtr lpAttributeList, uint dwFlags, IntPtr Attribute, IntPtr lpValue, IntPtr cbSize, IntPtr lpPreviousValue, IntPtr lpReturnSize);

	[DllImport("kernel32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool InitializeProcThreadAttributeList(IntPtr lpAttributeList, int dwAttributeCount, int dwFlags, ref IntPtr lpSize);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool SetHandleInformation(IntPtr hObject, HANDLE_FLAGS dwMask, HANDLE_FLAGS dwFlags);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool CloseHandle(IntPtr hObject);

	[DllImport("kernel32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool DuplicateHandle(IntPtr hSourceProcessHandle, IntPtr hSourceHandle, IntPtr hTargetProcessHandle, ref IntPtr lpTargetHandle, uint dwDesiredAccess, [MarshalAs(UnmanagedType.Bool)] bool bInheritHandle, uint dwOptions);

	[DllImport("advapi32.dll", SetLastError = true)]
	private static extern bool OpenProcessToken(IntPtr processHandle, uint desiredAccess, out IntPtr tokenHandle);

	[DllImport("advapi32.dll", SetLastError = true)]
	private static extern bool DuplicateTokenEx(IntPtr hExistingToken, uint dwDesiredAccess, IntPtr lpTokenAttributes, SECURITY_IMPERSONATION_LEVEL impersonationLevel, TOKEN_TYPE tokenType, out IntPtr phNewToken);

	[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool CreateProcessAsUser(IntPtr hToken, string lpApplicationName, string lpCommandLine, ref SECURITY_ATTRIBUTES lpProcessAttributes, ref SECURITY_ATTRIBUTES lpThreadAttributes, bool bInheritHandles, uint dwCreationFlags, IntPtr lpEnvironment, string lpCurrentDirectory, [In] ref STARTUPINFO lpStartupInfo, out PROCESS_INFORMATION lpProcessInformation);

	[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern bool SetTokenInformation(IntPtr TokenHandle, TOKEN_INFORMATION_CLASS TokenInformationClass, ref uint TokenInformation, int TokenInformationLength);

	[DllImport("advapi32.dll", SetLastError = true)]
	private static extern bool LookupPrivilegeValue(string lpSystemName, string lpName, out LUID lpLuid);

	[DllImport("advapi32.dll", SetLastError = true)]
	private static extern bool AdjustTokenPrivileges(IntPtr TokenHandle, bool DisableAllPrivileges, ref TOKEN_PRIVILEGES NewState, int BufferLength, IntPtr PreviousState, IntPtr ReturnLength);

	[DllImport("userenv.dll", SetLastError = true)]
	private static extern bool CreateEnvironmentBlock(out IntPtr lpEnvironment, IntPtr hToken, bool bInherit);

	[DllImport("userenv.dll", SetLastError = true)]
	private static extern bool DestroyEnvironmentBlock(IntPtr lpEnvironment);

	[DllImport("kernel32.dll")]
	private static extern IntPtr GetCurrentProcess();

	[DllImport("wtsapi32.dll", SetLastError = true)]
	private static extern bool WTSQueryUserToken(uint sessionId, out IntPtr Token);

	[DllImport("kernel32.dll")]
	private static extern uint WTSGetActiveConsoleSessionId();

	public static string Run(int parentProcessId, string binaryPath, bool visible)
	{
		PROCESS_INFORMATION lpProcessInformation = default(PROCESS_INFORMATION);
		STARTUPINFOEX lpStartupInfo = default(STARTUPINFOEX);
		IntPtr zero = IntPtr.Zero;
		_ = IntPtr.Zero;
		IntPtr lpSize = IntPtr.Zero;
		InitializeProcThreadAttributeList(IntPtr.Zero, 1, 0, ref lpSize);
		lpStartupInfo.lpAttributeList = Marshal.AllocHGlobal(lpSize);
		InitializeProcThreadAttributeList(lpStartupInfo.lpAttributeList, 1, 0, ref lpSize);
		IntPtr val = OpenProcess(ProcessAccessFlags.DuplicateHandle | ProcessAccessFlags.CreateProcess, bInheritHandle: false, parentProcessId);
		zero = Marshal.AllocHGlobal(IntPtr.Size);
		Marshal.WriteIntPtr(zero, val);
		UpdateProcThreadAttribute(lpStartupInfo.lpAttributeList, 0u, (IntPtr)131072, zero, (IntPtr)IntPtr.Size, IntPtr.Zero, IntPtr.Zero);
		SECURITY_ATTRIBUTES lpProcessAttributes = default(SECURITY_ATTRIBUTES);
		SECURITY_ATTRIBUTES lpThreadAttributes = default(SECURITY_ATTRIBUTES);
		lpProcessAttributes.nLength = Marshal.SizeOf(lpProcessAttributes);
		lpThreadAttributes.nLength = Marshal.SizeOf(lpThreadAttributes);
		CreateProcess(null, binaryPath, ref lpProcessAttributes, ref lpThreadAttributes, bInheritHandles: true, 0x80000u | (visible ? 16u : 134217728u), IntPtr.Zero, null, ref lpStartupInfo, out lpProcessInformation);
		return lpProcessInformation.dwProcessId.ToString();
	}

	public static string RunAsUser(string binaryPath, bool visible)
	{
		IntPtr token = IntPtr.Zero;
		IntPtr phNewToken = IntPtr.Zero;
		IntPtr lpEnvironment = IntPtr.Zero;
		EnsurePrivilegesForCreateProcessAsUser();
		try
		{
			uint TokenInformation = WTSGetActiveConsoleSessionId();
			if (!TryGetUserToken(TokenInformation, out token))
			{
				return string.Empty;
			}
			if (!DuplicateTokenEx(token, 427u, IntPtr.Zero, SECURITY_IMPERSONATION_LEVEL.SecurityImpersonation, TOKEN_TYPE.TokenPrimary, out phNewToken))
			{
				return string.Empty;
			}
			if (!SetTokenInformation(phNewToken, TOKEN_INFORMATION_CLASS.TokenSessionId, ref TokenInformation, 4))
			{
				return string.Empty;
			}
			uint num = (visible ? 16u : 134217728u);
			if (CreateEnvironmentBlock(out lpEnvironment, phNewToken, bInherit: false))
			{
				num |= 0x400u;
			}
			else
			{
				lpEnvironment = IntPtr.Zero;
			}
			num |= 0x1000000u;
			string lpCurrentDirectory = TryInferWorkingDirectory(binaryPath) ?? Environment.CurrentDirectory;
			SECURITY_ATTRIBUTES lpProcessAttributes = default(SECURITY_ATTRIBUTES);
			SECURITY_ATTRIBUTES lpThreadAttributes = default(SECURITY_ATTRIBUTES);
			lpProcessAttributes.nLength = Marshal.SizeOf(lpProcessAttributes);
			lpThreadAttributes.nLength = Marshal.SizeOf(lpThreadAttributes);
			STARTUPINFO lpStartupInfo = default(STARTUPINFO);
			lpStartupInfo.cb = Marshal.SizeOf(lpStartupInfo);
			lpStartupInfo.lpDesktop = "winsta0\\default";
			if (!CreateProcessAsUser(phNewToken, null, binaryPath, ref lpProcessAttributes, ref lpThreadAttributes, bInheritHandles: false, num, lpEnvironment, lpCurrentDirectory, ref lpStartupInfo, out var lpProcessInformation))
			{
				return string.Empty;
			}
			CloseHandle(lpProcessInformation.hThread);
			CloseHandle(lpProcessInformation.hProcess);
			return lpProcessInformation.dwProcessId.ToString();
		}
		catch
		{
			return string.Empty;
		}
		finally
		{
			if (lpEnvironment != IntPtr.Zero)
			{
				DestroyEnvironmentBlock(lpEnvironment);
			}
			if (phNewToken != IntPtr.Zero)
			{
				CloseHandle(phNewToken);
			}
			if (token != IntPtr.Zero)
			{
				CloseHandle(token);
			}
		}
	}

	private static bool TryGetUserToken(uint sessionId, out IntPtr token)
	{
		token = IntPtr.Zero;
		try
		{
			if (sessionId != uint.MaxValue && WTSQueryUserToken(sessionId, out token) && token != IntPtr.Zero)
			{
				return true;
			}
		}
		catch
		{
		}
		try
		{
			Process[] processesByName = Process.GetProcessesByName("explorer");
			foreach (Process process in processesByName)
			{
				if (sessionId != uint.MaxValue && process.SessionId != (int)sessionId)
				{
					continue;
				}
				IntPtr intPtr = OpenProcess(ProcessAccessFlags.QueryInformation, bInheritHandle: false, process.Id);
				if (!(intPtr == IntPtr.Zero))
				{
					IntPtr tokenHandle;
					bool flag = OpenProcessToken(intPtr, 11u, out tokenHandle);
					CloseHandle(intPtr);
					if (flag && tokenHandle != IntPtr.Zero)
					{
						token = tokenHandle;
						return true;
					}
				}
			}
		}
		catch
		{
		}
		return false;
	}

	private static void EnsurePrivilegesForCreateProcessAsUser()
	{
		EnablePrivilege("SeIncreaseQuotaPrivilege");
		EnablePrivilege("SeAssignPrimaryTokenPrivilege");
		EnablePrivilege("SeImpersonatePrivilege");
	}

	private static void EnablePrivilege(string privilegeName)
	{
		_ = IntPtr.Zero;
		IntPtr tokenHandle = IntPtr.Zero;
		try
		{
			if (OpenProcessToken(GetCurrentProcess(), 40u, out tokenHandle) && LookupPrivilegeValue(null, privilegeName, out var lpLuid))
			{
				TOKEN_PRIVILEGES tOKEN_PRIVILEGES = default(TOKEN_PRIVILEGES);
				tOKEN_PRIVILEGES.PrivilegeCount = 1u;
				tOKEN_PRIVILEGES.Privileges = new LUID_AND_ATTRIBUTES
				{
					Luid = lpLuid,
					Attributes = 2u
				};
				TOKEN_PRIVILEGES NewState = tOKEN_PRIVILEGES;
				if (AdjustTokenPrivileges(tokenHandle, DisableAllPrivileges: false, ref NewState, Marshal.SizeOf(NewState), IntPtr.Zero, IntPtr.Zero))
				{
					Marshal.GetLastWin32Error();
				}
			}
		}
		finally
		{
			if (tokenHandle != IntPtr.Zero)
			{
				CloseHandle(tokenHandle);
			}
		}
	}

	private static string TryInferWorkingDirectory(string commandLine)
	{
		string path = ExtractFirstPath(commandLine);
		if (IsExistingFile(path))
		{
			return Path.GetDirectoryName(path);
		}
		Match match = Regex.Match(commandLine, "['\"]([^'\"]+?\\.exe)['\"]", RegexOptions.IgnoreCase);
		if (match.Success && IsExistingFile(match.Groups[1].Value))
		{
			return Path.GetDirectoryName(match.Groups[1].Value);
		}
		return null;
	}

	private static string ExtractFirstPath(string commandLine)
	{
		if (string.IsNullOrWhiteSpace(commandLine))
		{
			return null;
		}
		string text = commandLine.TrimStart();
		if (text.StartsWith("\""))
		{
			int num = text.IndexOf('"', 1);
			if (num > 1)
			{
				return text.Substring(1, num - 1);
			}
			return null;
		}
		int num2 = text.IndexOf(' ');
		if (num2 != -1)
		{
			return text.Substring(0, num2);
		}
		return text;
	}

	private static bool IsExistingFile(string path)
	{
		if (!string.IsNullOrWhiteSpace(path))
		{
			return File.Exists(path);
		}
		return false;
	}
}
