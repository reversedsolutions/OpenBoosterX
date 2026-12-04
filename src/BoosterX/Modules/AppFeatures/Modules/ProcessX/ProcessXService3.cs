using System;
using System.Collections.Generic;
using System.IO;
using System.Management;
using System.Text;
using BoosterX.Core;
using BoosterX.Modules.AppFeatures.Modules.StoreX;

namespace BoosterX.Modules.AppFeatures.Modules.ProcessX;

internal sealed class ProcessXService3 : IProcessX
{
	public bool Validate(IEnumerable<string> items)
	{
		try
		{
			ManagementScope managementScope = new ManagementScope("\\\\.\\root\\subscription");
			managementScope.Connect();
			ApplyManagementScope(managementScope);
			ManagementClass managementClass = new ManagementClass(managementScope, new ManagementPath("__EventFilter"), null);
			try
			{
				using ManagementObject managementObject = managementClass.CreateInstance();
				managementObject["Name"] = "BX_ProcessX_Watchdog_All_Filter";
				managementObject["QueryLanguage"] = "WQL";
				managementObject["EventNamespace"] = "root\\cimv2";
				managementObject["Query"] = GetText();
				managementObject.Put();
				ManagementClass managementClass2 = new ManagementClass(managementScope, new ManagementPath("CommandLineEventConsumer"), null);
				try
				{
					using ManagementObject managementObject2 = managementClass2.CreateInstance();
					managementObject2["Name"] = "BX_ProcessX_Watchdog_All_Consumer";
					managementObject2["CommandLineTemplate"] = BuildText();
					managementObject2.Put();
					CleanupResourcesManagementScope(managementScope, managementObject, managementObject2);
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

	private static string GetText()
	{
		return "SELECT * FROM __InstanceOperationEvent WITHIN 2 WHERE TargetInstance ISA 'Win32_Process' AND TargetInstance.Name <> 'powershell.exe' AND TargetInstance.Name <> 'pwsh.exe'";
	}

	private static string BuildText()
	{
		string text = Path.Combine(DisabledDevicesService.Text52, "ProcessX.exe").Replace("'", "''");
		StringBuilder stringBuilder = new StringBuilder("powershell -w h -nop -c \"");
		stringBuilder.Append("$n='%TargetInstance.Name%'; ");
		stringBuilder.Append("if($n -in @('powershell.exe','pwsh.exe')){exit}; ");
		stringBuilder.Append("$e='%__CLASS%'; ");
		stringBuilder.Append("$wl=(Get-Item 'HKLM:\\SOFTWARE\\BoosterX\\ProcessX\\Watchdog' -ErrorAction SilentlyContinue).GetValue('Processes'); ");
		stringBuilder.Append("if($wl -is [string]){$wl=@($wl)};");
		stringBuilder.Append("if($wl -contains $n){");
		stringBuilder.Append("$p='" + text + "'; ");
		stringBuilder.Append("if(Test-Path -LiteralPath $p){");
		stringBuilder.Append("$arg=if($e -eq '__InstanceCreationEvent'){'-processxstart'}elseif($e -eq '__InstanceDeletionEvent'){'-processxexit'}else{$null};");
		stringBuilder.Append("if($arg){Start-Process -FilePath $p -ArgumentList @($arg, '%TargetInstance.Name%') -WindowStyle Hidden}}}}");
		return stringBuilder.ToString();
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
			QueryWmi(managementScope, "__FilterToConsumerBinding", "Filter LIKE '__EventFilter.Name=\\\"BX_ProcessX_Watchdog_All%\\\"'");
			QueryWmi(managementScope, "__FilterToConsumerBinding", "Consumer LIKE 'CommandLineEventConsumer.Name=\\\"BX_ProcessX_Watchdog_All%\\\"'");
			QueryWmi(managementScope, "__EventFilter", "Name LIKE 'BX_ProcessX_Watchdog_All%'");
			QueryWmi(managementScope, "CommandLineEventConsumer", "Name LIKE 'BX_ProcessX_Watchdog_All%'");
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
