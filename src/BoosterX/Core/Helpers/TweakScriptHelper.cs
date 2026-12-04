using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using BoosterX.Modules.AppFeatures.Modules.StoreX;

namespace BoosterX.Core;

internal static class TweakScriptHelper
{
	internal static string FormatText(string value)
	{
		return Path.Combine(value, "Tweak-" + Guid.NewGuid().ToString("N"));
	}

	internal static string FormatTextString(string value, string text, string text2)
	{
		return "@echo off\r\n\"" + value + "\" /d /s /c \"\"" + text + "\"\"\r\nset \"boosterxExit=%errorlevel%\"\r\n> \"" + text2 + "\" echo %boosterxExit%\r\nexit /b %boosterxExit%\r\n";
	}

	internal static void LaunchProcess(string value, bool flag, bool flag2, string text3)
	{
		string text4 = FormatText(text3 ?? DisabledDevicesService.Text11);
		Directory.CreateDirectory(text4);
		string text5 = Path.Combine(text4, "script.bat");
		string text6 = Path.Combine(text4, "run.bat");
		string text7 = Path.Combine(text4, "exit.txt");
		bool flag3 = false;
		bool flag4 = false;
		try
		{
			File.WriteAllText(text5, value, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			string text8 = ProcessUtilsHelper.FormatText("cmd.exe");
			File.WriteAllText(text6, FormatTextString(text8, text5, text7), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			int result2;
			if (flag)
			{
				flag3 = true;
				if (!int.TryParse(ProcessHelper3.FormatText("\"" + text8 + "\" /d /s /c \"\"" + text6 + "\"\"", flag2), out var result) || result <= 0)
				{
					throw new InvalidOperationException("Trusted script did not return a valid process ID.");
				}
				try
				{
					using Process process = Process.GetProcessById(result);
					process.WaitForExit();
					flag4 = true;
				}
				catch (ArgumentException) when (File.Exists(text7))
				{
					flag4 = true;
				}
				if (!File.Exists(text7) || !int.TryParse(File.ReadAllText(text7).Trim(), out result2))
				{
					throw new InvalidOperationException("Trusted script completion was not confirmed.");
				}
			}
			else
			{
				using Process process2 = new Process
				{
					StartInfo = new ProcessStartInfo
					{
						FileName = text8,
						Arguments = "/d /s /c \"\"" + text5 + "\"\"",
						UseShellExecute = false,
						CreateNoWindow = !flag2,
						WindowStyle = ((!flag2) ? ProcessWindowStyle.Hidden : ProcessWindowStyle.Normal)
					}
				};
				if (!process2.Start())
				{
					throw new InvalidOperationException("Script did not start.");
				}
				flag3 = true;
				process2.WaitForExit();
				flag4 = true;
				result2 = process2.ExitCode;
			}
			AppLogger.Info($"[TweakScript] Completed; exit={result2}; trusted={flag}");
			if (result2 != 0)
			{
				throw new InvalidOperationException($"Script failed with exit code {result2}.");
			}
		}
		finally
		{
			if (!flag3 || flag4)
			{
				try
				{
					File.Delete(text5);
					File.Delete(text6);
					File.Delete(text7);
					Directory.Delete(text4, recursive: false);
				}
				catch (Exception exception)
				{
					AppLogger.WarnString("[TweakScript] Could not remove completed script files: " + text4, exception);
				}
			}
			else
			{
				AppLogger.Warn("[TweakScript] Completion unknown; retaining script files: " + text4);
			}
		}
	}
}
