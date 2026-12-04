using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Management;
using BoosterX.Core;
using BoosterX.Modules.AppFeatures.Modules.StoreX;

namespace BoosterX.Modules.AppFeatures.Modules.ProcessX;

internal sealed class ProcessXService : IProcessX
{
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
		try
		{
			ManagementScope managementScope = new ManagementScope("\\\\.\\root\\subscription");
			managementScope.Connect();
			ApplyManagementScope(managementScope);
			string text = FormatText(list2);
			ManagementClass managementClass = new ManagementClass(managementScope, new ManagementPath("__EventFilter"), null);
			try
			{
				using ManagementObject managementObject = managementClass.CreateInstance();
				managementObject["Name"] = "BX_ProcessX_Watchdog_Or_Start_Filter";
				managementObject["QueryLanguage"] = "WQL";
				managementObject["EventNamespace"] = "root\\cimv2";
				managementObject["Query"] = FormatTextString("__InstanceCreationEvent", text);
				managementObject.Put();
				using ManagementObject managementObject2 = managementClass.CreateInstance();
				managementObject2["Name"] = "BX_ProcessX_Watchdog_Or_Exit_Filter";
				managementObject2["QueryLanguage"] = "WQL";
				managementObject2["EventNamespace"] = "root\\cimv2";
				managementObject2["Query"] = FormatTextString("__InstanceDeletionEvent", text);
				managementObject2.Put();
				ManagementClass managementClass2 = new ManagementClass(managementScope, new ManagementPath("CommandLineEventConsumer"), null);
				try
				{
					using ManagementObject managementObject3 = managementClass2.CreateInstance();
					managementObject3["Name"] = "BX_ProcessX_Watchdog_Or_Start_Consumer";
					managementObject3["CommandLineTemplate"] = FormatText2("-processxstart");
					managementObject3.Put();
					using ManagementObject managementObject4 = managementClass2.CreateInstance();
					managementObject4["Name"] = "BX_ProcessX_Watchdog_Or_Exit_Consumer";
					managementObject4["CommandLineTemplate"] = FormatText2("-processxexit");
					managementObject4.Put();
					CleanupResourcesManagementScope(managementScope, managementObject, managementObject3);
					CleanupResourcesManagementScope(managementScope, managementObject2, managementObject4);
					return true;
				}
				finally
				{
					((IDisposable)managementClass2).Dispose();
				}
			}
			finally
			{
				((IDisposable)managementClass).Dispose();
			}
		}
		catch
		{
			return false;
		}
	}

	bool IProcessX.Validate(IEnumerable<string> items)
	{

		return this.Validate(items);
	}

	public void CleanupResources()
	{
		try
		{
			ManagementScope managementScope = new ManagementScope("\\\\.\\root\\subscription");
			managementScope.Connect();
			ApplyManagementScope(managementScope);
		}
		catch
		{
		}
	}

	void IProcessX.CleanupResources()
	{

		this.CleanupResources();
	}

	private static string FormatText(IEnumerable<string> items)
	{
		IEnumerable<string> values = items.Select((string value4) => "TargetInstance.Name='" + value4.Replace("\\", "\\\\") + "'");
		return string.Join(" OR ", values);
	}

	private static string FormatTextString(string value, string text)
	{
		return string.Format(CultureInfo.InvariantCulture, "SELECT * FROM {0} WITHIN 2 WHERE TargetInstance ISA 'Win32_Process' AND ({1})", value, text);
	}

	private static string FormatText2(string value)
	{
		string text = Path.Combine(DisabledDevicesService.Text52, "ProcessX.exe").Replace("'", "''");
		return "powershell -w h -nop -c \"$p='" + text + "'; if(Test-Path -LiteralPath $p){ Start-Process -FilePath $p -ArgumentList @('" + value + "', '%TargetInstance.Name%') -WindowStyle Hidden }\"";
	}

	private static void CleanupResourcesManagementScope(ManagementScope managementScope, ManagementObject managementObject, ManagementObject managementObject2)
	{
		try
		{
			ManagementClass managementClass = new ManagementClass(managementScope, new ManagementPath("__FilterToConsumerBinding"), null);
			try
			{
				using ManagementObject managementObject3 = managementClass.CreateInstance();
				managementObject3["Filter"] = managementObject.Path.RelativePath;
				managementObject3["Consumer"] = managementObject2.Path.RelativePath;
				managementObject3.Put();
			}
			finally
			{
				((IDisposable)managementClass).Dispose();
			}
		}
		catch
		{
		}
	}

	private static void ApplyManagementScope(ManagementScope managementScope)
	{
		try
		{
			QueryWmi(managementScope, "__FilterToConsumerBinding", "Filter LIKE '__EventFilter.Name=\\\"BX_ProcessX_Watchdog_Or%\\\"'");
			QueryWmi(managementScope, "__FilterToConsumerBinding", "Consumer LIKE 'CommandLineEventConsumer.Name=\\\"BX_ProcessX_Watchdog_Or%\\\"'");
			QueryWmi(managementScope, "__EventFilter", "Name LIKE 'BX_ProcessX_Watchdog_Or%'");
			QueryWmi(managementScope, "CommandLineEventConsumer", "Name LIKE 'BX_ProcessX_Watchdog_Or%'");
		}
		catch
		{
		}
	}

	private static void QueryWmi(ManagementScope managementScope, string text, string text2)
	{
		ObjectQuery query = new ObjectQuery("SELECT * FROM " + text + " WHERE " + text2);
		ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher(managementScope, query);
		try
		{
			foreach (ManagementObject item in managementObjectSearcher.Get())
			{
				try
				{
					item.Delete();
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
}
