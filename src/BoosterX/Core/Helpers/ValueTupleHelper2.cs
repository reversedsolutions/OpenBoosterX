using System;

namespace BoosterX.Core;

public static class ValueTupleHelper2
{
	public static void RunAction(string value)
	{
		PowerShellUtilsHelper.LaunchProcessString("Get-AppxPackage -Name \"*" + value + "*\" | Remove-AppxPackage");
	}

	public static void RunActionString(string value)
	{
		PowerShellUtilsHelper.LaunchProcess("Get-AppxPackage -Name \"*" + value + "*\" | Foreach {Add-AppxPackage -DisableDevelopmentMode -Register \"$($_.InstallLocation)\\AppXManifest.xml\"}");
	}

	public static (int, int, int) ResolveValueTuple(long value)
	{
		int item = (int)(value >> 48);
		int item2 = (int)(value >> 32) & 0xFFFF;
		int item3 = (int)(value & 0xFFFFFFFFL);
		return (item, item2, item3);
	}

	public static bool IsValidInt64(long value, long count)
	{
		Version version = Environment.OSVersion.Version;
		var (num, num2, num3) = ResolveValueTuple(value);
		var (num4, num5, num6) = ResolveValueTuple(count);
		if (version.Major >= num && (version.Major != num || version.Minor >= num2) && (version.Major != num || version.Minor != num2 || version.Build >= num3))
		{
			if (version.Major <= num4 && (version.Major != num4 || version.Minor <= num5) && (version.Major != num4 || version.Minor != num5 || version.Build <= num6))
			{
				return true;
			}
			return false;
		}
		return false;
	}
}
