using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using BoosterX.Modules.AppFeatures.Modules.ProcessX;
using BoosterX.Modules.AppFeatures.Modules.StoreX;

namespace BoosterX.Core;

internal static class RemoveBoosterXHelper
{
	public static Task<bool> CreateBooleanAsync()
	{
		return Task.Run(delegate
		{
			try
			{
				string text = Path.Combine(Path.GetTempPath(), "BoosterX");
				Directory.CreateDirectory(text);
				string text2 = Path.Combine(text, "remove_boosterx.bat");
				string text3 = DisabledDevicesService.Text4;
				RunAction();
				Process currentProcess = Process.GetCurrentProcess();
				int id = currentProcess.Id;
				ProcessModule mainModule = currentProcess.MainModule;
				string text4;
				if (mainModule != null)
				{
					text4 = mainModule.FileName;
					if (text4 != null)
					{
						goto IL_0056;
					}
				}
				text4 = string.Empty;
				goto IL_0056;
				IL_0056:
				string text5 = text4;
				string text6 = Path.GetFileName(text5);
				if (string.IsNullOrWhiteSpace(text6))
				{
					text6 = currentProcess.ProcessName + ".exe";
				}
				string[] contents = new string[23]
				{
					"echo Waiting for BoosterX to close...",
					$"taskkill /PID {id} /F >nul 2>&1",
					"taskkill /IM \"" + text6 + "\" /F >nul 2>&1",
					":wait",
					$"tasklist /FI \"PID eq {id}\" | find \"{id}\" >nul",
					"if %errorlevel%==0 (",
					"    timeout /t 1 /nobreak >nul",
					"    goto wait",
					")",
					"tasklist /FI \"IMAGENAME eq " + text6 + "\" | find /I \"" + text6 + "\" >nul",
					"if %errorlevel%==0 (",
					"    timeout /t 1 /nobreak >nul",
					"    goto wait",
					")",
					"timeout /t 1 /nobreak >nul",
					"if exist \"" + text5 + "\" del /F /Q \"" + text5 + "\" >nul 2>&1",
					"if exist \"" + text3 + "\" rmdir /S /Q \"" + text3 + "\" >nul 2>&1",
					"schtasks /Delete /TN \"BoosterXStartupTask\" /F >nul 2>&1",
					"schtasks /Delete /TN \"BoosterXAmdStartupApply\" /F >nul 2>&1",
					"reg delete \"HKCU\\Software\\Classes\\boosterx\" /f >nul 2>&1",
					"reg delete \"HKCU\\Software\\BoosterX\" /f >nul 2>&1",
					"reg delete \"HKLM\\Software\\BoosterX\" /f >nul 2>&1",
					"reg delete \"HKCU\\Software\\BXXS\" /f >nul 2>&1"
				};
				File.WriteAllLines(text2, contents);
				Process.Start(new ProcessStartInfo
				{
					FileName = "cmd.exe",
					Arguments = "/c start \"\" \"" + text2 + "\"",
					CreateNoWindow = true,
					UseShellExecute = false,
					Verb = "runas"
				});
				return true;
			}
			catch
			{
				return false;
			}
		});
	}

	private static void RunAction()
	{
		ApplyIProcessX(new ProcessXService3());
		ApplyIProcessX(new BoosterX.Modules.AppFeatures.Modules.ProcessX.ProcessXService());
		ApplyIProcessX(new ProcessXService2());
		ApplyIProcessX(new ProcessXService4());
	}

	private static void ApplyIProcessX(IProcessX processX)
	{
		try
		{
			processX.CleanupResources();
		}
		catch
		{
		}
	}
}
