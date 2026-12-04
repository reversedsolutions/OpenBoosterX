using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Management.Automation;
using System.Text;
using BoosterX.Modules.Tweaking;
using Microsoft.Win32;

namespace BoosterX.Core;

internal sealed class AppxService : NameModel16
{
	private DebloatService _debloatService;

	public AppxService(DebloatService debloatService)
	{
		_debloatService = debloatService;
	}

	protected override void DeletePath(object value)
	{
		string appxFullName = _debloatService.AppxFullName;
		if (string.IsNullOrWhiteSpace(appxFullName))
		{
			return;
		}
		string text = _debloatService.AppxPackageName;
		if (string.IsNullOrWhiteSpace(text))
		{
			text = ByteHelper.Compute2(appxFullName.Split('_')) ?? appxFullName;
		}
		RunAction2(LocalizationService.GetString("Deleting") + " " + text, (ProcessOption)0);
		CleanupResources(text);
		if (_debloatService.IsNonRemovable)
		{
			RunAction4(text, appxFullName);
		}
		if (!ValidateString(appxFullName) && (!_debloatService.IsNonRemovable || !Validate2(appxFullName)))
		{
			if (BackEndService.IsEnabled3 || _debloatService.IsNonRemovable)
			{
				if (Validate2(appxFullName))
				{
					AppLogger.Warn("Skipping Appx leftovers cleanup because package is still present: " + appxFullName);
					return;
				}
				ReadRegistryValue(appxFullName);
				RunAction5(_debloatService.AppxLocation);
			}
			return;
		}
		throw new InvalidOperationException("Appx removal was not confirmed: " + appxFullName);
	}

	private static void CleanupResources(string value)
	{
		using PowerShell powerShell = PowerShell.Create();
		powerShell.AddCommand("Get-AppxPackage").AddParameter("Name", value).AddParameter("ErrorAction", "SilentlyContinue");
		powerShell.AddCommand("Remove-AppxPackage").AddParameter("ErrorAction", "SilentlyContinue");
		powerShell.Invoke();
		foreach (System.Management.Automation.ErrorRecord item in powerShell.Streams.Error)
		{
			AppLogger.Warn($"[Appx] Removal reported: {item}");
		}
	}

	private static bool ValidateString(string value)
	{
		using PowerShell powerShell = PowerShell.Create();
		powerShell.AddCommand("Get-AppxPackage").AddParameter("ErrorAction", "Stop");
		Collection<PSObject> source = powerShell.Invoke();
		if (powerShell.Streams.Error.Count > 0)
		{
			throw new InvalidOperationException("Failed to verify current-user Appx packages.");
		}
		return source.Any((PSObject pSObject10) => string.Equals(pSObject10.Properties["PackageFullName"]?.Value?.ToString(), value, StringComparison.OrdinalIgnoreCase));
	}

	private static void RunAction4(string value, string text)
	{
		string text2 = FormatText(value);
		string text3 = FormatText(text);
		RunAction6("$ErrorActionPreference='SilentlyContinue';$services=@('StateRepository','AppXSvc','ClipSVC','AppReadiness');foreach($s in $services){ Stop-Service -Name $s -Force -ErrorAction SilentlyContinue };Get-AppxPackage -AllUsers -Name '" + text2 + "' | Remove-AppxPackage -AllUsers -ErrorAction SilentlyContinue;Get-AppxPackage -AllUsers | Where-Object { $_.PackageFullName -eq '" + text3 + "' } | Remove-AppxPackage -AllUsers -ErrorAction SilentlyContinue;Get-AppxProvisionedPackage -Online | Where-Object { $_.DisplayName -eq '" + text2 + "' -or $_.PackageName -like '" + text2 + "*' } | ForEach-Object { Remove-AppxProvisionedPackage -Online -PackageName $_.PackageName -AllUsers -ErrorAction SilentlyContinue };foreach($s in $services){ Start-Service -Name $s -ErrorAction SilentlyContinue };");
	}

	private static bool Validate2(string value)
	{
		try
		{
			using PowerShell powerShell = PowerShell.Create();
			powerShell.AddCommand("Get-AppxPackage").AddParameter("AllUsers").AddParameter("ErrorAction", "Stop");
			bool flag = powerShell.Invoke().Any((PSObject pSObject7) => string.Equals(pSObject7.Properties["PackageFullName"]?.Value?.ToString(), value, StringComparison.OrdinalIgnoreCase));
			if (powerShell.Streams.Error.Count > 0 || flag)
			{
				return true;
			}
			powerShell.Commands.Clear();
			powerShell.AddCommand("Get-AppxProvisionedPackage").AddParameter("Online").AddParameter("ErrorAction", "Stop");
			bool flag2 = powerShell.Invoke().Any((PSObject pSObject8) => string.Equals(pSObject8.Properties["PackageName"]?.Value?.ToString(), value, StringComparison.OrdinalIgnoreCase));
			return powerShell.Streams.Error.Count > 0 || flag2;
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("Failed to verify Appx removal for " + value + "; leftovers cleanup skipped", exception);
			return true;
		}
	}

	private static void ReadRegistryValue(string value)
	{
		RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Classes\\Local Settings\\Software\\Microsoft\\Windows\\CurrentVersion\\AppModel\\PackageRepository\\Packages", writable: true);
		try
		{
			registryKey?.GetSubKeyNames().Where((string value2) => string.Equals(value2, value, StringComparison.OrdinalIgnoreCase)).ToList()
				.ForEach(delegate(string value3)
				{
					registryKey.DeleteSubKeyTree(value3, throwOnMissingSubKey: false);
				});
			RegistryKey registryKey2 = Registry.CurrentUser.OpenSubKey("SOFTWARE\\Microsoft\\UserData\\UninstallTimes", writable: true);
			try
			{
				registryKey2?.GetValueNames().Where((string value4) => string.Equals(value4, value, StringComparison.OrdinalIgnoreCase)).ToList()
					.ForEach(delegate(string value5)
					{
						registryKey2.DeleteValue(value5, throwOnMissingValue: false);
					});
			}
			finally
			{
				if (registryKey2 != null)
				{
					((IDisposable)registryKey2).Dispose();
				}
			}
		}
		finally
		{
			if (registryKey != null)
			{
				((IDisposable)registryKey).Dispose();
			}
		}
	}

	private static void RunAction5(string value)
	{
		if (!string.IsNullOrWhiteSpace(value))
		{
			CleanUpService2.ReadFile(new string[1] { value });
		}
	}

	private static void RunAction6(string value)
	{
		string text = Convert.ToBase64String(Encoding.Unicode.GetBytes(value));
		TweakScriptHelper.LaunchProcess("powershell -NoProfile -ExecutionPolicy Bypass -EncodedCommand " + text, flag: true, flag2: false, null);
	}

	private static string FormatText(string value)
	{
		return (value ?? string.Empty).Replace("'", "''");
	}
}
