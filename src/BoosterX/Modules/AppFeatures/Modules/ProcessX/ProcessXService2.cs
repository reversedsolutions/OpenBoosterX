using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Management;
using System.Text;
using BoosterX.Core;
using BoosterX.Modules.AppFeatures.Modules.StoreX;

namespace BoosterX.Modules.AppFeatures.Modules.ProcessX;

internal sealed class ProcessXService2 : IProcessX
{
	private static readonly string[] _entries = new string[2] { "BX_ProcessX_Watchdog", "BX_ProcessX_" };

	public bool Validate(IEnumerable<string> items)
	{
		List<string> list;
		if (items != null)
		{
			list = items.Where((string value3) => !string.IsNullOrWhiteSpace(value3)).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
			if (list != null)
			{
				goto IL_0043;
			}
		}
		list = new List<string>();
		goto IL_0043;
		IL_0043:
		List<string> list2 = list;
		if (list2.Count == 0)
		{
			CleanupResources();
			return true;
		}
		return ValidateString(list2);
	}

	bool IProcessX.Validate(IEnumerable<string> items)
	{

		return this.Validate(items);
	}

	public void CleanupResources()
	{
		try
		{
			ApplyManagementScope(CreateManagementScope());
		}
		catch
		{
		}
	}

	void IProcessX.CleanupResources()
	{

		this.CleanupResources();
	}

	private static bool ValidateString(IReadOnlyList<string> items)
	{
		try
		{
			return Validate2(BuildText(items));
		}
		catch
		{
			return false;
		}
	}

	private static string BuildText(IReadOnlyList<string> items)
	{
		List<string> list;
		if (items != null)
		{
			list = items.Where((string value4) => !string.IsNullOrWhiteSpace(value4)).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
			if (list != null)
			{
				goto IL_0043;
			}
		}
		list = new List<string>();
		goto IL_0043;
		IL_0043:
		List<string> list2 = list;
		List<string> list3 = new List<string>(list2);
		foreach (string item in list2)
		{
			string text = FormatText(item);
			if (!string.IsNullOrWhiteSpace(text) && !list3.Any((string value9) => string.Equals(value9, text, StringComparison.OrdinalIgnoreCase)))
			{
				list3.Add(text);
			}
		}
		string text2 = FormatTextString(Path.Combine(DisabledDevicesService.Text52, "ProcessX.exe"));
		string[] value10 = list2.Select((string value5) => "'" + FormatTextString(value5) + "'").ToArray();
		string[] value11 = list3.Select((string value6) => "'" + FormatTextString(value6) + "'").ToArray();
		StringBuilder stringBuilder = new StringBuilder(2048);
		stringBuilder.AppendLine("$ErrorActionPreference = 'Continue'");
		stringBuilder.AppendLine("$subscriptionNs = 'root\\subscription'");
		stringBuilder.AppendLine("$eventNs = 'root\\cimv2'");
		stringBuilder.AppendLine("$filterBase = 'BX_ProcessX_Watchdog'");
		stringBuilder.AppendLine("$consumerBase = 'BX_ProcessX_Watchdog'");
		stringBuilder.AppendLine("$legacyPrefixes = @(" + string.Join(", ", _entries.Select((string value7) => "'" + FormatTextString(value7) + "'")) + ")");
		stringBuilder.AppendLine("$exePath = '" + text2 + "'");
		stringBuilder.AppendLine("$namesStart = @(" + string.Join(", ", value10) + ")");
		stringBuilder.AppendLine("$namesStop = @(" + string.Join(", ", value11) + ")");
		stringBuilder.AppendLine("function Test-ProcessXName([string]$value) {");
		stringBuilder.AppendLine("  if ([string]::IsNullOrWhiteSpace($value)) { return $false }");
		stringBuilder.AppendLine("  foreach ($p in $legacyPrefixes) {");
		stringBuilder.AppendLine("    if ($value -like ('*' + $p + '*')) { return $true }");
		stringBuilder.AppendLine("  }");
		stringBuilder.AppendLine("  return $false");
		stringBuilder.AppendLine("}");
		stringBuilder.AppendLine("function Remove-ProcessXSubscriptions {");
		stringBuilder.AppendLine("  $bindings = Get-WmiObject -Namespace $subscriptionNs -Class __FilterToConsumerBinding");
		stringBuilder.AppendLine("  foreach ($b in $bindings) {");
		stringBuilder.AppendLine("    if (Test-ProcessXName $b.Filter -or Test-ProcessXName $b.Consumer) { $b.Delete() }");
		stringBuilder.AppendLine("  }");
		stringBuilder.AppendLine("  $filters = Get-WmiObject -Namespace $subscriptionNs -Class __EventFilter");
		stringBuilder.AppendLine("  foreach ($f in $filters) { if (Test-ProcessXName $f.Name) { $f.Delete() } }");
		stringBuilder.AppendLine("  $cons = Get-WmiObject -Namespace $subscriptionNs -Class CommandLineEventConsumer");
		stringBuilder.AppendLine("  foreach ($c in $cons) { if (Test-ProcessXName $c.Name) { $c.Delete() } }");
		stringBuilder.AppendLine("}");
		stringBuilder.AppendLine("function Build-Where([string[]]$list) {");
		stringBuilder.AppendLine("  $parts = @()");
		stringBuilder.AppendLine("  foreach ($n in $list) {");
		stringBuilder.AppendLine("    if ([string]::IsNullOrWhiteSpace($n)) { continue }");
		stringBuilder.AppendLine("    $safe = $n -replace '\\\\','\\\\\\\\'");
		stringBuilder.AppendLine("    $parts += \"ProcessName='$safe'\"");
		stringBuilder.AppendLine("  }");
		stringBuilder.AppendLine("  return ($parts -join ' OR ')");
		stringBuilder.AppendLine("}");
		stringBuilder.AppendLine("Write-Host 'ProcessX Watchdog: clearing existing bindings...'");
		stringBuilder.AppendLine("Remove-ProcessXSubscriptions");
		stringBuilder.AppendLine("if (-not $namesStart -or $namesStart.Count -eq 0) { Write-Host 'ProcessX Watchdog: empty list, nothing to add.'; exit 0 }");
		stringBuilder.AppendLine("$whereStart = Build-Where $namesStart");
		stringBuilder.AppendLine("$whereStop = Build-Where $namesStop");
		stringBuilder.AppendLine("Write-Host 'ProcessX Watchdog: building filters...'");
		stringBuilder.AppendLine("if ([string]::IsNullOrWhiteSpace($whereStart) -or [string]::IsNullOrWhiteSpace($whereStop)) { Write-Host 'ProcessX Watchdog: empty WQL where clause.'; exit 0 }");
		stringBuilder.AppendLine("$filterStart = Set-WmiInstance -Namespace $subscriptionNs -Class __EventFilter -Arguments @{");
		stringBuilder.AppendLine("  Name = ($filterBase + '_StartFilter');");
		stringBuilder.AppendLine("  QueryLanguage = 'WQL';");
		stringBuilder.AppendLine("  EventNamespace = $eventNs;");
		stringBuilder.AppendLine("  Query = ('SELECT * FROM Win32_ProcessStartTrace WHERE (' + $whereStart + ')')");
		stringBuilder.AppendLine("}");
		stringBuilder.AppendLine("$filterStop = Set-WmiInstance -Namespace $subscriptionNs -Class __EventFilter -Arguments @{");
		stringBuilder.AppendLine("  Name = ($filterBase + '_StopFilter');");
		stringBuilder.AppendLine("  QueryLanguage = 'WQL';");
		stringBuilder.AppendLine("  EventNamespace = $eventNs;");
		stringBuilder.AppendLine("  Query = ('SELECT * FROM Win32_ProcessStopTrace WHERE (' + $whereStop + ')')");
		stringBuilder.AppendLine("}");
		stringBuilder.AppendLine("$cmdStart = '\"' + $exePath + '\" -processxstart \"%ProcessName%\"'");
		stringBuilder.AppendLine("$cmdStop = '\"' + $exePath + '\" -processxexit \"%ProcessName%\"'");
		stringBuilder.AppendLine("Write-Host 'ProcessX Watchdog: creating consumers...'");
		stringBuilder.AppendLine("$consumerStart = Set-WmiInstance -Namespace $subscriptionNs -Class CommandLineEventConsumer -Arguments @{");
		stringBuilder.AppendLine("  Name = ($consumerBase + '_StartConsumer');");
		stringBuilder.AppendLine("  CommandLineTemplate = $cmdStart");
		stringBuilder.AppendLine("}");
		stringBuilder.AppendLine("$consumerStop = Set-WmiInstance -Namespace $subscriptionNs -Class CommandLineEventConsumer -Arguments @{");
		stringBuilder.AppendLine("  Name = ($consumerBase + '_StopConsumer');");
		stringBuilder.AppendLine("  CommandLineTemplate = $cmdStop");
		stringBuilder.AppendLine("}");
		stringBuilder.AppendLine("Set-WmiInstance -Namespace $subscriptionNs -Class __FilterToConsumerBinding -Arguments @{");
		stringBuilder.AppendLine("  Filter = $filterStart.__RELPATH;");
		stringBuilder.AppendLine("  Consumer = $consumerStart.__RELPATH");
		stringBuilder.AppendLine("} | Out-Null");
		stringBuilder.AppendLine("Set-WmiInstance -Namespace $subscriptionNs -Class __FilterToConsumerBinding -Arguments @{");
		stringBuilder.AppendLine("  Filter = $filterStop.__RELPATH;");
		stringBuilder.AppendLine("  Consumer = $consumerStop.__RELPATH");
		stringBuilder.AppendLine("} | Out-Null");
		stringBuilder.AppendLine("Write-Host 'ProcessX Watchdog: done.'");
		return stringBuilder.ToString();
	}

	private static string FormatText(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return string.Empty;
		}
		if (value.Length > 14)
		{
			return value.Substring(0, 14);
		}
		return value;
	}

	private static bool Validate2(string value)
	{
		try
		{
			string text = Convert.ToBase64String(Encoding.Unicode.GetBytes(value));
			ProcessHelper3.FormatText("powershell -NoProfile -NonInteractive -ExecutionPolicy Bypass -EncodedCommand " + text, flag: false);
			return true;
		}
		catch
		{
			return false;
		}
	}

	private static void ApplyManagementScope(ManagementScope managementScope)
	{
		try
		{
			CleanupResourcesManagementScope(managementScope);
			CleanupResources2(managementScope);
			CleanupResources3(managementScope);
		}
		catch
		{
		}
	}

	private static void CleanupResourcesManagementScope(ManagementScope managementScope)
	{
		ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher(managementScope, new SelectQuery("__FilterToConsumerBinding"));
		try
		{
			foreach (ManagementObject item in CreateManagementObject(managementObjectSearcher))
			{
				try
				{
					string value = item["Filter"]?.ToString();
					string value2 = item["Consumer"]?.ToString();
					if (Validate3(value) || Validate3(value2))
					{
						item.Delete();
					}
				}
				catch
				{
				}
			}
		}
		finally
		{
			((IDisposable)managementObjectSearcher).Dispose();
		}
	}

	private static void CleanupResources2(ManagementScope managementScope)
	{
		ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher(managementScope, new SelectQuery("__EventFilter"));
		try
		{
			foreach (ManagementObject item in CreateManagementObject(managementObjectSearcher))
			{
				try
				{
					if (Validate3(item["Name"]?.ToString()))
					{
						item.Delete();
					}
				}
				catch
				{
				}
			}
		}
		finally
		{
			((IDisposable)managementObjectSearcher).Dispose();
		}
	}

	private static void CleanupResources3(ManagementScope managementScope)
	{
		ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher(managementScope, new SelectQuery("CommandLineEventConsumer"));
		try
		{
			foreach (ManagementObject item in CreateManagementObject(managementObjectSearcher))
			{
				try
				{
					if (Validate3(item["Name"]?.ToString()))
					{
						item.Delete();
					}
				}
				catch
				{
				}
			}
		}
		finally
		{
			((IDisposable)managementObjectSearcher).Dispose();
		}
	}

	private static IEnumerable<ManagementObject> CreateManagementObject(ManagementObjectSearcher managementObjectSearcher)
	{
		ManagementObjectCollection managementObjectCollection;
		try
		{
			managementObjectCollection = managementObjectSearcher.Get();
		}
		catch
		{
			yield break;
		}
		if (managementObjectCollection == null)
		{
			yield break;
		}
		try
		{
			foreach (ManagementObject item in managementObjectCollection)
			{
				if (item != null)
				{
					yield return item;
				}
			}
		}
		finally
		{
			managementObjectCollection.Dispose();
		}
	}

	private static ManagementScope CreateManagementScope()
	{
		ManagementScope managementScope = new ManagementScope("\\\\.\\root\\subscription");
		managementScope.Options.EnablePrivileges = true;
		managementScope.Options.Impersonation = ImpersonationLevel.Impersonate;
		managementScope.Connect();
		return managementScope;
	}

	private static bool Validate3(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return false;
		}
		return _entries.Any((string value11) => value.IndexOf(value11, StringComparison.OrdinalIgnoreCase) >= 0);
	}

	private static string FormatTextString(string value)
	{
		return (value ?? string.Empty).Replace("'", "''");
	}
}
