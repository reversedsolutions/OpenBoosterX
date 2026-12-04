using System;
using System.Diagnostics;

namespace BoosterX.Core;

internal sealed class BcdeditService
{
	public static string LaunchProcess(string value)
	{
		try
		{
			Process process = new Process();
			process.StartInfo.UseShellExecute = false;
			process.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;
			process.StartInfo.CreateNoWindow = true;
			process.StartInfo.RedirectStandardOutput = true;
			process.StartInfo.FileName = ProcessUtilsHelper.FormatText("bcdedit.exe");
			process.StartInfo.Arguments = "/enum {current} /v";
			process.Start();
			string text = process.StandardOutput.ReadToEnd();
			process.WaitForExit();
			string[] array = text.Split(new string[1] { Environment.NewLine }, StringSplitOptions.None);
			int num = 0;
			string[] array2;
			while (true)
			{
				if (num < array.Length)
				{
					string text2 = array[num];
					if (text2.Trim().StartsWith(value, StringComparison.OrdinalIgnoreCase))
					{
						array2 = text2.Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
						if (array2.Length > 1)
						{
							break;
						}
					}
					num++;
					continue;
				}
				return "Null";
			}
			return array2[1].Trim();
		}
		catch
		{
			return "Null";
		}
	}

	public static void LaunchProcessString(string value, string text)
	{
		try
		{
			string arguments = ((text == "Null") ? ("/delete {current} " + value) : ("/set {current} " + value + " " + text));
			Process process = new Process();
			process.StartInfo.UseShellExecute = false;
			process.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;
			process.StartInfo.CreateNoWindow = true;
			process.StartInfo.FileName = ProcessUtilsHelper.FormatText("bcdedit.exe");
			process.StartInfo.Arguments = arguments;
			process.Start();
			process.WaitForExit();
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("Failed to set bcdedit property " + value, exception);
		}
	}
}
