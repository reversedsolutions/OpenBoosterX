using System;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Threading.Tasks;
using PIManagerX;

namespace BoosterX.Core;

internal sealed class SystemManagerService8
{
	public static async Task UpdateAsync()
	{
		await Task.Run(delegate
		{
			ProcessUtilsHelper.LaunchProcess3("del /s /f /q %SYSTEMDRIVE%\\Windows\\Temp\\*.*");
			ProcessUtilsHelper.LaunchProcess3("rd /s /q %SYSTEMDRIVE%\\Windows\\Temp");
			ProcessUtilsHelper.LaunchProcess3("md C:\\Windows\\Temp");
			ProcessUtilsHelper.LaunchProcess3("del /s /f /q %temp%\\*.*");
			ProcessUtilsHelper.LaunchProcess3("rd /s /q %temp%");
			ProcessUtilsHelper.LaunchProcess3("md %temp%");
			ProcessUtilsHelper.LaunchProcess3("del /q /f /s %SYSTEMDRIVE%\\Temp\\*.*");
			ProcessUtilsHelper.LaunchProcess3("del /q /f /s %SYSTEMDRIVE%\\Windows\\SoftwareDistribution\\Download\\*.*");
		});
	}

	public static void CleanupResources()
	{
		try
		{
			using WindowsIdentity windowsIdentity = WindowsIdentity.GetCurrent(TokenAccessLevels.Query | TokenAccessLevels.AdjustPrivileges);
			PManagerX.TokPriv1Luid newst = default(PManagerX.TokPriv1Luid);
			newst.Count = 1;
			newst.Luid = 0L;
			newst.Attr = 2;
			PManagerX.LookupPrivilegeValue(null, "SeProfileSingleProcessPrivilege", ref newst.Luid);
			PManagerX.AdjustTokenPrivileges(windowsIdentity.Token, disall: false, ref newst, 0, IntPtr.Zero, IntPtr.Zero);
			int Info = 4;
			PManagerX.NtSetSystemInformation(80, ref Info, Marshal.SizeOf(Info));
		}
		catch
		{
		}
	}
}
