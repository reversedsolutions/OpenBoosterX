using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using BoosterX.Core;

namespace BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

internal static class CryptoHelper
{
	private static readonly char[] _chars = new char[7] { '"', '|', '>', '<', '\0', '\n', '\r' };

	internal static readonly string _name = "-NoLogo -NoProfile -NonInteractive -WindowStyle Hidden -EncodedCommand " + Convert.ToBase64String(Encoding.Unicode.GetBytes("\r\n$ErrorActionPreference = 'Stop'\r\ntry {\r\n    $p = [Microsoft.Win32.Registry]::GetValue('HKEY_CURRENT_USER\\Software\\BoosterX', 'LastLaunchLocation', $null)\r\n    if ([string]::IsNullOrWhiteSpace($p)) {\r\n        $p = [Microsoft.Win32.Registry]::GetValue('HKEY_LOCAL_MACHINE\\Software\\BoosterX', 'LastLaunchLocation', $null)\r\n    }\r\n    if ([string]::IsNullOrWhiteSpace($p) -or -not [IO.Path]::IsPathRooted($p) -or\r\n        [IO.Path]::GetExtension($p) -ine '.exe' -or -not [IO.File]::Exists($p)) { exit 2 }\r\n    $start = New-Object System.Diagnostics.ProcessStartInfo\r\n    $start.FileName = [IO.Path]::GetFullPath($p)\r\n    $start.WorkingDirectory = [IO.Path]::GetDirectoryName($start.FileName)\r\n    $start.Arguments = '-AmdStartupApply'\r\n    $start.UseShellExecute = $false\r\n    $start.CreateNoWindow = $true\r\n    $process = [Diagnostics.Process]::Start($start)\r\n    $process.WaitForExit()\r\n    exit $process.ExitCode\r\n} catch { exit 1 }\r\n"));

	internal static ExecutablePathModelManager ResolveExecutablePathModelManager(string value, string text, string text2, string text3)
	{
		string text4 = FormatText(value);
		string text5 = FormatText(text ?? Path.GetDirectoryName(text4));
		string text6 = FormatText(text2);
		if (text4 != null && text5 != null && text6 != null && Validate(text4) && Validate(text5) && Validate(text6))
		{
			if (!string.Equals(Path.GetExtension(text4), ".exe", StringComparison.OrdinalIgnoreCase))
			{
				return CreateExecutablePathModelManager("AmdPboProductStartupPlanInvalid");
			}
			string text7 = FormatText(text3);
			if (text7 != null && string.Equals(text4, text7, StringComparison.OrdinalIgnoreCase))
			{
				ExecutablePathModel3 executablePathModel = new ExecutablePathModel3();
				executablePathModel.ExecutablePath = text4;
				executablePathModel.SetText2(text5);
				executablePathModel.SetText3(text6);
				ExecutablePathModel3 executablePathModel2 = executablePathModel;
				ExecutablePathModelManager executablePathModelManager = new ExecutablePathModelManager();
				executablePathModelManager.SetFlag(enabled: true);
				executablePathModelManager.SetExecutablePathModel3(ResolveExecutablePathModel3(executablePathModel2));
				return executablePathModelManager;
			}
			return CreateExecutablePathModelManager("AmdPboProductStartupExecutableChanged");
		}
		return CreateExecutablePathModelManager("AmdPboProductStartupPlanInvalid");
	}

	internal static ExecutablePathModel3 ResolveExecutablePathModel3(ExecutablePathModel3 executablePathModel3)
	{
		ExecutablePathModel3 executablePathModel4 = new ExecutablePathModel3();
		executablePathModel4.SetText(executablePathModel3.GetText());
		executablePathModel4.ExecutablePath = executablePathModel3.ExecutablePath;
		executablePathModel4.SetTextString(executablePathModel3.GetText2());
		executablePathModel4.SetText2(executablePathModel3.GetText3());
		executablePathModel4.SetText3(executablePathModel3.GetText4());
		executablePathModel4.SetText4(ComputeHash(executablePathModel3));
		return executablePathModel4;
	}

	internal static bool Matches(ExecutablePathModel3 executablePathModel3)
	{
		if (executablePathModel3 != null && !string.IsNullOrWhiteSpace(executablePathModel3.GetText5()))
		{
			return string.Equals(executablePathModel3.GetText5(), ComputeHash(executablePathModel3), StringComparison.Ordinal);
		}
		return false;
	}

	internal static bool MatchesString(string value)
	{
		return string.Equals(value, "BoosterXAmdStartupApply", StringComparison.Ordinal);
	}

	internal static string GetText()
	{
		return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), "WindowsPowerShell\\v1.0\\powershell.exe");
	}

	internal static string ComputeHash(ExecutablePathModel3 executablePathModel3)
	{
		string[] obj = new string[5]
		{
			executablePathModel3.GetText() ?? string.Empty,
			"RegistryLauncherV1",
			_name,
			executablePathModel3.GetText2() ?? string.Empty,
			null
		};
		string text = FormatText(executablePathModel3.GetText4());
		string text2;
		if (text != null)
		{
			text2 = text.ToUpperInvariant();
			if (text2 != null)
			{
				goto IL_0063;
			}
		}
		text2 = string.Empty;
		goto IL_0063;
		IL_0063:
		obj[4] = text2;
		string s = string.Join("|", obj);
		using SHA256 sHA = SHA256.Create();
		return BitConverter.ToString(sHA.ComputeHash(Encoding.UTF8.GetBytes(s))).Replace("-", string.Empty).ToLowerInvariant();
	}

	private static string FormatText(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return null;
		}
		try
		{
			string text = value.Trim();
			if (text.IndexOfAny(_chars) >= 0)
			{
				return null;
			}
			if (!Path.IsPathRooted(text))
			{
				return null;
			}
			string fullPath = Path.GetFullPath(text);
			string pathRoot = Path.GetPathRoot(fullPath);
			return (fullPath.Length > pathRoot.Length) ? fullPath.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) : pathRoot;
		}
		catch (Exception)
		{
			return null;
		}
	}

	private static bool Validate(string value)
	{
		return value.IndexOfAny(_chars) < 0;
	}

	private static ExecutablePathModelManager CreateExecutablePathModelManager(string value)
	{
		ExecutablePathModelManager executablePathModelManager = new ExecutablePathModelManager();
		executablePathModelManager.SetText(value);
		return executablePathModelManager;
	}
}
