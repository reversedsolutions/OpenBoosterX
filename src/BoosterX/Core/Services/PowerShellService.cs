using System;
using System.Diagnostics;
using System.IO;
using System.Management;
using System.Management.Automation;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Modules.AppFeatures.Modules.StoreX;
using PIManagerX;

namespace BoosterX.Core;

internal sealed class PowerShellService
{
	public static bool QueryWmi()
	{
		foreach (ManagementObject item in new ManagementObjectSearcher("root\\CIMv2\\Security\\MicrosoftVolumeEncryption", "SELECT * FROM Win32_EncryptableVolume").Get())
		{
			if (item["ConversionStatus"].ToString().Validate("1"))
			{
				return true;
			}
		}
		return false;
	}

	public static void CleanupResources()
	{
		using PowerShell powerShell = PowerShell.Create();
		powerShell.AddScript("Get-BitLockerVolume | Where-Object { $_.VolumeType -eq 'OperatingSystem' -and $_.ProtectionStatus -eq 'On' } | Disable-BitLocker -MountPoint $_.MountPoint -RebootCount 0");
		try
		{
			powerShell.Invoke();
		}
		catch (Exception exception)
		{
			AppLogger.LogError(exception);
		}
		powerShell.Dispose();
	}

	public static void CleanupResources2()
	{
		using PowerShell powerShell = PowerShell.Create();
		powerShell.AddScript("Get-BitLockerVolume | Where-Object { $_.VolumeType -eq 'OperatingSystem' -and $_.ProtectionStatus -eq 'Off' } | Enable-BitLocker -MountPoint $_.MountPoint -RebootCount 0");
		try
		{
			powerShell.Invoke();
		}
		catch (Exception exception)
		{
			AppLogger.LogError(exception);
		}
		powerShell.Dispose();
	}
}
internal sealed class PowershellService : IPowershell
{
	private sealed class SubEntry
	{
		private int _number;

		private string _text = string.Empty;

		private string _text2 = string.Empty;

		internal int GetNumber()
		{
			return _number;
		}

		internal void SetNumber(int value)
		{
			_number = value;
		}

		internal string GetText()
		{
			return _text;
		}

		internal void SetText(string value)
		{
			_text = value;
		}

		internal string GetText2()
		{
			return _text2;
		}

		internal void SetTextString(string value)
		{
			_text2 = value;
		}

		internal string GetText3()
		{
			return (GetText() + Environment.NewLine + GetText2()).Trim();
		}
	}

	private readonly Assembly _assembly;

	private readonly string _name;

	private readonly Func<ushort> _factory;

	internal PowershellService()
		: this(Assembly.GetExecutingAssembly(), DisabledDevicesService.Text49, PManagerX.GetNativeProcessorArchitecture)
	{
	}

	internal PowershellService(Assembly assembly, string text, Func<ushort> selector)
	{
		_assembly = assembly ?? throw new ArgumentNullException("assembly");
		_name = text ?? throw new ArgumentNullException("text");
		_factory = selector ?? throw new ArgumentNullException("selector");
	}

	public bool Validate()
	{
		if (!TryGetValue(out var value))
		{
			return false;
		}
		string path = FormatText3(value);
		if (ValidateString(FormatText(value), Path.Combine(path, "BoosterX.ShellExtension.dll")) && ValidateString(FormatTextString(value), Path.Combine(path, "BoosterX.ShellExtension.msix")))
		{
			return LaunchProcess("$package = Get-AppxPackage -Name " + FormatText2("BoosterX.ShellExtension") + " -ErrorAction SilentlyContinue; if ($null -eq $package) { exit 3 }; exit 0", flag: false).GetNumber() == 0;
		}
		return false;
	}

	bool IPowershell.Validate()
	{

		return this.Validate();
	}

	public void EnsureDirectory()
	{
		if (!TryGetValue(out var value))
		{
			throw new PlatformNotSupportedException("The native Windows 11 context menu supports only x64 and ARM64.");
		}
		if (!Validate())
		{
			RunActionBoolean(enabled: false);
			string text = FormatText3(value);
			Directory.CreateDirectory(text);
			DeletePath(FormatText(value), Path.Combine(text, "BoosterX.ShellExtension.dll"));
			string text2 = Path.Combine(text, "BoosterX.ShellExtension.msix");
			DeletePath(FormatTextString(value), text2);
			SubEntry subEntry = LaunchProcess("$ErrorActionPreference = 'Stop'; Add-AppxPackage -Path " + FormatText2(text2) + " -ForceApplicationShutdown -ForceUpdateFromAnyVersion -ErrorAction Stop", flag: false);
			if (subEntry.GetNumber() != 0)
			{
				throw new InvalidOperationException("Failed to register the BoosterX Windows 11 shell extension. " + subEntry.GetText3());
			}
		}
	}

	void IPowershell.EnsureDirectory()
	{

		this.EnsureDirectory();
	}

	public void RunAction()
	{
		RunActionBoolean(enabled: true);
		DeletePath2();
	}

	void IPowershell.RunAction()
	{

		this.RunAction();
	}

	internal static string FormatText(string value)
	{
		return "BoosterX.Resources.Embedded.ShellExtension." + value + ".BoosterX.ShellExtension.dll";
	}

	internal static string FormatTextString(string value)
	{
		return "BoosterX.Resources.Embedded.ShellExtension." + value + ".BoosterX.ShellExtension.msix";
	}

	internal static string FormatText2(string value)
	{
		return "'" + (value ?? string.Empty).Replace("'", "''") + "'";
	}

	private bool TryGetValue(out string value)
	{
		switch (_factory())
		{
		default:
			value = string.Empty;
			return false;
		case 12:
			value = "arm64";
			return true;
		case 9:
			value = "x64";
			return true;
		}
	}

	private string FormatText3(string value)
	{
		return Path.Combine(_name, _assembly.GetName().Version.ToString(), value);
	}

	private bool ValidateString(string value, string text)
	{
		if (!File.Exists(text))
		{
			return false;
		}
		using Stream stream = CreateStream(value);
		using FileStream fileStream = File.OpenRead(text);
		if (stream.Length != fileStream.Length)
		{
			return false;
		}
		byte[] array = new byte[81920];
		byte[] array2 = new byte[81920];
		while (true)
		{
			int num = stream.Read(array, 0, array.Length);
			int num2 = fileStream.Read(array2, 0, array2.Length);
			if (num == num2)
			{
				if (num == 0)
				{
					break;
				}
				for (int i = 0; i < num; i++)
				{
					if (array[i] != array2[i])
					{
						return false;
					}
				}
				continue;
			}
			return false;
		}
		return true;
	}

	private void DeletePath(string value, string text)
	{
		string obj = Path.GetDirectoryName(text) ?? throw new InvalidOperationException("The shell-extension destination directory could not be resolved.");
		Directory.CreateDirectory(obj);
		string text2 = Path.Combine(obj, Path.GetFileName(text) + "." + Guid.NewGuid().ToString("N") + ".tmp");
		try
		{
			using (Stream stream = CreateStream(value))
			{
				FileStream fileStream = new FileStream(text2, FileMode.CreateNew, FileAccess.Write, FileShare.None);
				try
				{
					stream.CopyTo(fileStream);
				}
				finally
				{
					((IDisposable)fileStream).Dispose();
				}
			}
			if (File.Exists(text))
			{
				File.Replace(text2, text, null, ignoreMetadataErrors: true);
			}
			else
			{
				File.Move(text2, text);
			}
		}
		finally
		{
			if (File.Exists(text2))
			{
				File.Delete(text2);
			}
		}
	}

	private Stream CreateStream(string value)
	{
		return _assembly.GetManifestResourceStream(value) ?? throw new FileNotFoundException("The embedded Windows 11 shell-extension resource was not found.", value);
	}

	private void RunActionBoolean(bool enabled)
	{
		SubEntry subEntry = LaunchProcess("$ErrorActionPreference = 'Stop'; $package = Get-AppxPackage -Name " + FormatText2("BoosterX.ShellExtension") + " -ErrorAction SilentlyContinue; if ($null -ne $package) { $package | Remove-AppxPackage -ErrorAction Stop }", flag: false);
		if (subEntry.GetNumber() != 0)
		{
			string text = "Failed to unregister the BoosterX Windows 11 shell extension. " + subEntry.GetText3();
			if (enabled)
			{
				throw new InvalidOperationException(text);
			}
			AppLogger.Warn(text);
		}
	}

	private void DeletePath2()
	{
		if (!Directory.Exists(_name))
		{
			return;
		}
		string b = Path.GetFullPath(DisabledDevicesService.Text49).TrimEnd(Path.DirectorySeparatorChar);
		string text = Path.GetFullPath(_name).TrimEnd(Path.DirectorySeparatorChar);
		if (!string.Equals(text, b, StringComparison.OrdinalIgnoreCase))
		{
			throw new InvalidOperationException("Refusing to delete an unexpected shell-extension directory.");
		}
		for (int i = 1; i <= 3; i++)
		{
			try
			{
				Directory.Delete(text, recursive: true);
				break;
			}
			catch (IOException) when (i < 3)
			{
				Thread.Sleep(200 * i);
			}
			catch (UnauthorizedAccessException) when (i < 3)
			{
				Thread.Sleep(200 * i);
			}
		}
	}

	private static SubEntry LaunchProcess(string value, bool flag)
	{
		string fileName = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "System32", "WindowsPowerShell", "v1.0", "powershell.exe");
		using Process process = Process.Start(new ProcessStartInfo
		{
			FileName = fileName,
			Arguments = "-NoProfile -NonInteractive -ExecutionPolicy Bypass -Command \"& { [Console]::OutputEncoding = [Text.UTF8Encoding]::new($false); " + value.Replace("\"", "\\\"") + " }\"",
			UseShellExecute = false,
			CreateNoWindow = true,
			WindowStyle = ProcessWindowStyle.Hidden,
			RedirectStandardOutput = true,
			RedirectStandardError = true,
			StandardOutputEncoding = Encoding.UTF8,
			StandardErrorEncoding = Encoding.UTF8
		}) ?? throw new InvalidOperationException("Failed to start Windows PowerShell for package deployment.");
		Task<string> task = process.StandardOutput.ReadToEndAsync();
		Task<string> task2 = process.StandardError.ReadToEndAsync();
		if (!process.WaitForExit(60000))
		{
			try
			{
				process.Kill();
			}
			catch (Exception exception)
			{
				AppLogger.WarnString("Failed to terminate a timed-out shell-extension deployment process.", exception);
			}
			throw new TimeoutException("Windows 11 shell-extension package deployment timed out.");
		}
		string result = task.GetAwaiter().GetResult();
		string result2 = task2.GetAwaiter().GetResult();
		SubEntry subEntry = new SubEntry();
		subEntry.SetNumber(process.ExitCode);
		subEntry.SetText(result);
		subEntry.SetTextString(result2);
		SubEntry subEntry2 = subEntry;
		if (flag && subEntry2.GetNumber() != 0)
		{
			throw new InvalidOperationException(subEntry2.GetText3());
		}
		return subEntry2;
	}
}
