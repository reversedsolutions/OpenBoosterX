using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Resources;
using BoosterX.Modules.AppFeatures.Modules.StoreX;

namespace BoosterX.Core;

internal static class PowershellHelper
{
	private static readonly object _syncRoot = new object();

	internal static void RunAction(string value, string text, string text2, string text3, string text4, string text5, PowershellOption powershellOption, int count7)
	{
		lock (_syncRoot)
		{
			EnsureDirectoryString(value, text, text2, text3, text4, text5, powershellOption, count7);
		}
	}

	internal static void EnsureDirectory(string value, string text, string text2, string text3, string text4, string text5, int count6)
	{
		lock (_syncRoot)
		{
			new SubCommandsService().RunActionString(value);
			Directory.CreateDirectory(DisabledDevicesService.Text41);
			WriteFile(DisabledDevicesService.Text47, GetByte());
			CoreController29 coreController = ResolveCoreController29String(value, text, text2, text3, text4, count6);
			new SubCommandsService().ApplyCoreController29(coreController, "BoosterX", DisabledDevicesService.Text47);
			RunAction2();
			DeletePath(text5);
			DeletePath(FormatText6(text5));
		}
	}

	internal static bool Validate(string value, string text, string text2, string text3, string text4)
	{
		try
		{
			return File.Exists(DisabledDevicesService.Text47) && new SubCommandsService().IsValidCoreController29(ResolveCoreController29String(value, text, text2, text3, text4, 0), "BoosterX", DisabledDevicesService.Text47);
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("Failed to check context-menu owner: " + value, exception);
			return false;
		}
	}

	internal static void RunActionString(string value, string text, string text2, string text3, string text4, string text5, int count6)
	{
		lock (_syncRoot)
		{
			if (new SubCommandsService().ValidateString(value) && !Validate(value, text, text2, text3, text4))
			{
				EnsureDirectory(value, text, text2, text3, text4, text5, count6);
			}
		}
	}

	private static void EnsureDirectoryString(string value, string text, string text2, string text3, string text4, string text5, PowershellOption powershellOption, int count7)
	{
		new SubCommandsService().RunActionString(value);
		Directory.CreateDirectory(DisabledDevicesService.Text40);
		Directory.CreateDirectory(DisabledDevicesService.Text41);
		WriteFile(text2, CreateByte(text3));
		WriteFile(DisabledDevicesService.Text47, GetByte());
		RunAction6(text2, text5, powershellOption);
		CoreController29 coreController = ResolveCoreController29(value, text, text2, text4, text5, powershellOption, count7);
		new SubCommandsService().ApplyCoreController29(coreController, "BoosterX", DisabledDevicesService.Text47);
		RunAction2();
	}

	internal static void RunAction2()
	{
		lock (_syncRoot)
		{
			try
			{
				new SortOrderService().AddEntry();
			}
			catch (Exception exception)
			{
				AppLogger.WarnString(GetText(), exception);
			}
		}
	}

	private static string GetText()
	{
		Application current = Application.Current;
		object obj2;
		if (current != null)
		{
			object obj = current.TryFindResource("Windows11ContextMenuFallbackWarning");
			if (obj != null)
			{
				obj2 = obj.ToString();
				if (obj2 != null)
				{
					goto IL_002d;
				}
			}
		}
		obj2 = "The classic BoosterX context-menu command was installed, but Windows 11 menu registration failed. Use Force On to retry.";
		goto IL_002d;
		IL_002d:
		return (string)obj2;
	}

	internal static bool ValidateString(string value, string text, string text2, string text3, string text4, string text5, PowershellOption powershellOption)
	{
		try
		{
			return ReadFile(text2, text3) && File.Exists(DisabledDevicesService.Text47) && ReadFileString(text2, text5, powershellOption) && new SubCommandsService().IsValidCoreController29(ResolveCoreController29(value, text, text2, text4, text5, powershellOption, 0), "BoosterX", DisabledDevicesService.Text47);
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("Failed to check context-menu owner: " + value, exception);
			return false;
		}
	}

	internal static void RunAction3(string value, string text, string text2, string text3, string text4, int count5)
	{
		lock (_syncRoot)
		{
			if (new SubCommandsService().ValidateString(value) && !ValidateString(value, text, text2, text3, text4, null, (PowershellOption)0))
			{
				EnsureDirectoryString(value, text, text2, text3, text4, null, (PowershellOption)0, count5);
			}
		}
	}

	internal static void RunAction4(string value, string text)
	{
		lock (_syncRoot)
		{
			RunAction5(value, text);
		}
	}

	private static void RunAction5(string value, string text)
	{
		bool num = new SubCommandsService().Validate(value);
		RunAction2();
		DeletePath(text);
		DeletePath(FormatText6(text));
		if (num)
		{
			DeletePath(DisabledDevicesService.Text47);
			DeletePath(DisabledDevicesService.Text48);
			DeletePathString(DisabledDevicesService.Text41);
		}
		DeletePathString(DisabledDevicesService.Text40);
		DeletePathString(DisabledDevicesService.Text39);
	}

	internal static byte[] CreateByte(string value)
	{
		UTF8Encoding encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: true);
		return ResolveByte(value, encoding);
	}

	internal static byte[] CreateByteString(string value)
	{
		UnicodeEncoding encoding = new UnicodeEncoding(bigEndian: false, byteOrderMark: true);
		return ResolveByte(value, encoding);
	}

	private static byte[] ResolveByte(string value, Encoding encoding)
	{
		byte[] preamble = encoding.GetPreamble();
		byte[] bytes = encoding.GetBytes(value);
		byte[] array = new byte[preamble.Length + bytes.Length];
		Buffer.BlockCopy(preamble, 0, array, 0, preamble.Length);
		Buffer.BlockCopy(bytes, 0, array, preamble.Length, bytes.Length);
		return array;
	}

	internal static bool ReadFile(string value, string text)
	{
		if (!File.Exists(value))
		{
			return false;
		}
		byte[] array = File.ReadAllBytes(value);
		byte[] array2 = CreateByte(text);
		if (array.Length != array2.Length)
		{
			return false;
		}
		int num = 0;
		while (true)
		{
			if (num < array.Length)
			{
				if (array[num] != array2[num])
				{
					break;
				}
				num++;
				continue;
			}
			return true;
		}
		return false;
	}

	internal static string FormatText(string value, int count)
	{
		if (string.IsNullOrWhiteSpace(value) || !string.Equals(Path.GetFileName(value), value, StringComparison.Ordinal))
		{
			throw new ArgumentException("The system icon file name must not contain a path.", "value");
		}
		return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), value) + "," + count.ToString(CultureInfo.InvariantCulture);
	}

	internal static string FormatTextString(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			throw new ArgumentException("The PowerShell command cannot be empty.", "value");
		}
		string text = value.Replace("\"", "\"\"");
		return "Option Explicit\r\nDim shell\r\nSet shell = CreateObject(\"WScript.Shell\")\r\nshell.Run \"" + text + "\", 0, False\r\n";
	}

	internal static string FormatText2(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			throw new ArgumentException("A diagnostic log file name is required.", "value");
		}
		string text = value.Replace("'", "''");
		return "function ConvertTo-DiagnosticLogText {\r\n    param([AllowNull()][object]$Value)\r\n\r\n    if ($null -eq $Value) {\r\n        return '<null>'\r\n    }\r\n\r\n    return ([string]$Value).Replace(\"`r\", '\\r').Replace(\"`n\", '\\n')\r\n}\r\n\r\nfunction Write-DiagnosticLog {\r\n    param(\r\n        [ValidateSet('INFO', 'WARN', 'ERROR')]\r\n        [string]$Level,\r\n        [string]$Message,\r\n        [AllowNull()][System.Management.Automation.ErrorRecord]$ErrorRecord\r\n    )\r\n\r\n    try {\r\n        $details = ConvertTo-DiagnosticLogText $Message\r\n        if ($null -ne $ErrorRecord) {\r\n            $details += ' | ExceptionType=' +\r\n                (ConvertTo-DiagnosticLogText $ErrorRecord.Exception.GetType().FullName)\r\n            $details += ' | ExceptionMessage=' +\r\n                (ConvertTo-DiagnosticLogText $ErrorRecord.Exception.Message)\r\n            $details += ' | FullyQualifiedErrorId=' +\r\n                (ConvertTo-DiagnosticLogText $ErrorRecord.FullyQualifiedErrorId)\r\n            $details += ' | CategoryInfo=' +\r\n                (ConvertTo-DiagnosticLogText $ErrorRecord.CategoryInfo)\r\n            $details += ' | PositionMessage=' +\r\n                (ConvertTo-DiagnosticLogText $ErrorRecord.InvocationInfo.PositionMessage)\r\n            $details += ' | ScriptStackTrace=' +\r\n                (ConvertTo-DiagnosticLogText $ErrorRecord.ScriptStackTrace)\r\n        }\r\n\r\n        $line = '{0:O} [{1}] [PID:{2}] {3}' -f [DateTime]::Now, $Level, $PID, $details\r\n        [IO.File]::AppendAllText(\r\n            $script:diagnosticLogPath,\r\n            $line + [Environment]::NewLine,\r\n            $script:diagnosticLogEncoding\r\n        )\r\n    }\r\n    catch {\r\n        Write-Warning ('Unable to write the BoosterX diagnostic log: {0}' -f $_.Exception.Message)\r\n    }\r\n}\r\n\r\n$script:diagnosticLogDirectory = Join-Path $env:APPDATA 'BoosterX\\Logs\\ContextMenu'\r\n$script:diagnosticLogPath = Join-Path $script:diagnosticLogDirectory '" + text + "'\r\n$script:diagnosticLogEncoding = New-Object System.Text.UTF8Encoding -ArgumentList $true\r\n\r\ntry {\r\n    [IO.Directory]::CreateDirectory($script:diagnosticLogDirectory) | Out-Null\r\n    if ([IO.File]::Exists($script:diagnosticLogPath) -and\r\n        ([IO.FileInfo]$script:diagnosticLogPath).Length -gt 10MB) {\r\n        [IO.File]::Delete($script:diagnosticLogPath)\r\n    }\r\n    if (-not [IO.File]::Exists($script:diagnosticLogPath)) {\r\n        [IO.File]::WriteAllText(\r\n            $script:diagnosticLogPath,\r\n            [string]::Empty,\r\n            $script:diagnosticLogEncoding\r\n        )\r\n    }\r\n}\r\ncatch {\r\n    Write-Warning ('Unable to initialize the BoosterX diagnostic log: {0}' -f $_.Exception.Message)\r\n}\r\n\r\ntrap {\r\n    Write-DiagnosticLog -Level 'ERROR' -Message 'Unhandled terminating error.' -ErrorRecord $_\r\n    exit 1\r\n}\r\n\r\nWrite-DiagnosticLog -Level 'INFO' -Message (\r\n    'SessionStart Script={0} PSVersion={1} User={2}' -f\r\n        $MyInvocation.MyCommand.Name,\r\n        $PSVersionTable.PSVersion,\r\n        [Security.Principal.WindowsIdentity]::GetCurrent().Name\r\n)";
	}

	private static CoreController29 ResolveCoreController29(string value, string text, string text2, string text3, string text4, PowershellOption powershellOption, int count6)
	{
		string text5 = ((powershellOption == (PowershellOption)1) ? FormatText5(FormatText6(text2)) : FormatText4(text2, text4));
		CoreController29 coreController = new CoreController29();
		coreController.SetText(value);
		coreController.SetTextString(text);
		coreController.SetText2(text3);
		coreController.SetText3(text5);
		coreController.SetNumber(count6);
		return coreController;
	}

	internal static string FormatText3(string value, string text)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			throw new ArgumentException("The BoosterX executable path cannot be empty.", "value");
		}
		if (value.Contains("\""))
		{
			throw new ArgumentException("The BoosterX executable path contains an invalid quote.", "value");
		}
		string text2 = "\"" + value + "\"";
		if (!string.IsNullOrWhiteSpace(text))
		{
			return text2 + " " + text.Trim();
		}
		return text2;
	}

	private static CoreController29 ResolveCoreController29String(string value, string text, string text2, string text3, string text4, int count5)
	{
		CoreController29 coreController = new CoreController29();
		coreController.SetText(value);
		coreController.SetTextString(text);
		coreController.SetText2(text4);
		coreController.SetText3(FormatText3(text2, text3));
		coreController.SetNumber(count5);
		return coreController;
	}

	private static void RunAction6(string value, string text, PowershellOption powershellOption)
	{
		string value2 = FormatText6(value);
		if (powershellOption != (PowershellOption)1)
		{
			DeletePath(value2);
			return;
		}
		string value3 = FormatTextString(FormatText4(value, text));
		WriteFile(value2, CreateByteString(value3));
	}

	private static bool ReadFileString(string value, string text, PowershellOption powershellOption)
	{
		if (powershellOption != (PowershellOption)1)
		{
			return true;
		}
		string path = FormatText6(value);
		if (!File.Exists(path))
		{
			return false;
		}
		string value2 = FormatTextString(FormatText4(value, text));
		return IsValidByte(File.ReadAllBytes(path), CreateByteString(value2));
	}

	private static string FormatText4(string value, string text)
	{
		string text2 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "System32", "WindowsPowerShell", "v1.0", "powershell.exe");
		string text3 = (string.IsNullOrWhiteSpace(text) ? string.Empty : (text.Trim() + " "));
		return "\"" + text2 + "\" -NoProfile -ExecutionPolicy Bypass " + text3 + "-File \"" + value + "\"";
	}

	internal static string FormatText5(string value)
	{
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), "wscript.exe");
		return "\"" + text + "\" //B //NoLogo \"" + value + "\"";
	}

	private static string FormatText6(string value)
	{
		return Path.ChangeExtension(value, ".vbs");
	}

	private static bool IsValidByte(byte[] bytes, byte[] bytes2)
	{
		if (bytes.Length != bytes2.Length)
		{
			return false;
		}
		int num = 0;
		while (true)
		{
			if (num < bytes.Length)
			{
				if (bytes[num] != bytes2[num])
				{
					break;
				}
				num++;
				continue;
			}
			return true;
		}
		return false;
	}

	private static byte[] GetByte()
	{
		return ResolveByteString("Resources/Assets/Icon/NewLogo.ico");
	}

	private static byte[] ResolveByteString(string value)
	{
		Uri uri = new Uri("pack://application:,,,/BoosterX;component/" + value, UriKind.Absolute);
		StreamResourceInfo streamResourceInfo = Application.GetResourceStream(uri) ?? throw new FileNotFoundException("The embedded BoosterX resource could not be found.", uri.ToString());
		using (streamResourceInfo.Stream)
		{
			MemoryStream memoryStream = new MemoryStream();
			try
			{
				streamResourceInfo.Stream.CopyTo(memoryStream);
				return memoryStream.ToArray();
			}
			finally
			{
				((IDisposable)memoryStream).Dispose();
			}
		}
	}

	private static void WriteFile(string value, byte[] bytes)
	{
		string obj = Path.GetDirectoryName(value) ?? throw new InvalidOperationException("The destination directory could not be resolved.");
		Directory.CreateDirectory(obj);
		string text = Path.Combine(obj, Path.GetFileName(value) + "." + Guid.NewGuid().ToString("N") + ".tmp");
		try
		{
			File.WriteAllBytes(text, bytes);
			if (File.Exists(value))
			{
				File.Replace(text, value, null, ignoreMetadataErrors: true);
			}
			else
			{
				File.Move(text, value);
			}
		}
		finally
		{
			if (File.Exists(text))
			{
				File.Delete(text);
			}
		}
	}

	private static void DeletePath(string value)
	{
		for (int i = 1; i <= 3; i++)
		{
			try
			{
				if (File.Exists(value))
				{
					File.Delete(value);
				}
				break;
			}
			catch (IOException) when (i < 3)
			{
				Thread.Sleep(100 * i);
			}
			catch (UnauthorizedAccessException) when (i < 3)
			{
				Thread.Sleep(100 * i);
			}
			catch (Exception exception)
			{
				AppLogger.WarnString("Failed to delete context-menu file: " + value, exception);
				break;
			}
		}
	}

	private static void DeletePathString(string value)
	{
		try
		{
			if (Directory.Exists(value) && Directory.GetFileSystemEntries(value).Length == 0)
			{
				Directory.Delete(value, recursive: false);
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("Failed to delete context-menu directory: " + value, exception);
		}
	}
}
