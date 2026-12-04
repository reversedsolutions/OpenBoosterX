using System;
using System.Diagnostics;

namespace BoosterX.Core;

internal sealed class WevtutilService
{
	public static void RunAction(string value)
	{
		ProcessUtilsHelper.LaunchProcess3("wevtutil sl " + value + " /e:false /q");
	}

	public static void RunActionString(string value)
	{
		ProcessUtilsHelper.LaunchProcess3("wevtutil sl " + value + " /e:true /q");
	}

	public static bool Validate(string value)
	{
		return LaunchProcess(value).GetValueOrDefault();
	}

	internal static bool? LaunchProcess(string value)
	{
		try
		{
			string empty = string.Empty;
			Process process = new Process();
			process.StartInfo.UseShellExecute = false;
			process.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;
			process.StartInfo.CreateNoWindow = true;
			process.StartInfo.RedirectStandardOutput = true;
			process.StartInfo.FileName = ProcessUtilsHelper.FormatText("wevtutil.exe");
			process.StartInfo.Arguments = "gl " + value;
			process.Start();
			empty = process.StandardOutput.ReadToEnd();
			process.WaitForExit();
			if (process.ExitCode != 0)
			{
				return null;
			}
			string text = empty.ToLowerInvariant();
			if (text.Contains("enabled: true"))
			{
				return true;
			}
			if (text.Contains("enabled: false"))
			{
				return false;
			}
			return null;
		}
		catch (Exception exception)
		{
			AppLogger.LogError(exception);
			return null;
		}
	}
}
