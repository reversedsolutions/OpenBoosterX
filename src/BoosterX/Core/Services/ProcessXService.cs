using System;
using System.Globalization;
using System.IO;
using System.Management;
using System.Text;
using BoosterX.Modules.AppFeatures.Modules.StoreX;

namespace BoosterX.Core;

internal sealed class ProcessXService
{
	public void RunAction(string value)
	{
		value = FormatText3(value);
		if (string.IsNullOrWhiteSpace(value))
		{
			return;
		}
		try
		{
			ManagementScope managementScope = new ManagementScope("\\\\.\\root\\subscription");
			managementScope.Connect();
			CleanupResources(managementScope, value, "Start", "__InstanceCreationEvent", "-processxstart");
			CleanupResources(managementScope, value, "Exit", "__InstanceDeletionEvent", "-processxexit");
		}
		catch
		{
		}
	}

	public void RunActionString(string value)
	{
		value = FormatText3(value);
		if (string.IsNullOrWhiteSpace(value))
		{
			return;
		}
		try
		{
			ManagementScope managementScope = new ManagementScope("\\\\.\\root\\subscription");
			managementScope.Connect();
			ApplyManagementScope(managementScope, value, "Start");
			ApplyManagementScope(managementScope, value, "Exit");
		}
		catch
		{
		}
	}

	private void CleanupResources(ManagementScope managementScope, string text, string text2, string text3, string text4)
	{
		string value = FormatText2(text, text2, "Filter");
		string value2 = FormatText2(text, text2, "Consumer");
		ApplyManagementScope(managementScope, text, text2);
		string value3 = FormatText(text3, text);
		string value4 = FormatTextString(text4, text);
		try
		{
			ManagementClass managementClass = new ManagementClass(managementScope, new ManagementPath("__EventFilter"), null);
			try
			{
				using ManagementObject managementObject = managementClass.CreateInstance();
				managementObject["Name"] = value;
				managementObject["Query"] = value3;
				managementObject["QueryLanguage"] = "WQL";
				managementObject["EventNamespace"] = "root\\cimv2";
				managementObject.Put();
				ManagementClass managementClass2 = new ManagementClass(managementScope, new ManagementPath("CommandLineEventConsumer"), null);
				try
				{
					using ManagementObject managementObject2 = managementClass2.CreateInstance();
					managementObject2["Name"] = value2;
					managementObject2["CommandLineTemplate"] = value4;
					managementObject2.Put();
					ManagementClass managementClass3 = new ManagementClass(managementScope, new ManagementPath("__FilterToConsumerBinding"), null);
					try
					{
						using ManagementObject managementObject3 = managementClass3.CreateInstance();
						managementObject3["Filter"] = managementObject.Path.RelativePath;
						managementObject3["Consumer"] = managementObject2.Path.RelativePath;
						managementObject3.Put();
					}
					finally
					{
						((IDisposable)managementClass3).Dispose();
					}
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
		}
	}

	private void ApplyManagementScope(ManagementScope managementScope, string text, string text2)
	{
		string text3 = FormatText2(text, text2, "Filter");
		string text4 = FormatText2(text, text2, "Consumer");
		try
		{
			QueryWmi(managementScope, "__FilterToConsumerBinding", "Filter=\"__EventFilter.Name=\\\"" + text3 + "\\\"\"");
			QueryWmi(managementScope, "__FilterToConsumerBinding", "Consumer=\"CommandLineEventConsumer.Name=\\\"" + text4 + "\\\"\"");
			QueryWmi(managementScope, "__EventFilter", "Name = '" + text3 + "'");
			QueryWmi(managementScope, "CommandLineEventConsumer", "Name = '" + text4 + "'");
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

	private static string FormatText(string value, string text)
	{
		string arg = text.Replace("\\", "\\\\");
		return string.Format(CultureInfo.InvariantCulture, "SELECT * FROM {0} WITHIN 2 WHERE TargetInstance ISA 'Win32_Process' AND TargetInstance.Name='{1}'", value, arg);
	}

	private static string FormatTextString(string value, string text)
	{
		string text2 = Path.Combine(DisabledDevicesService.Text52, "ProcessX.exe").Replace("'", "''");
		string text3 = text.Replace("'", "''");
		return "powershell -w h -nop -c \"$p='" + text2 + "'; if(Test-Path -LiteralPath $p){ Start-Process -FilePath $p -ArgumentList @('" + value + "', '" + text3 + "') }\"";
	}

	private static string FormatText2(string value, string text, string text2)
	{
		string text3 = IsAlphanumeric(value);
		return "BX_ProcessX_" + text3 + "_" + text + "_" + text2;
	}

	private static string IsAlphanumeric(string value)
	{
		StringBuilder stringBuilder = new StringBuilder(value.Length);
		foreach (char c in value)
		{
			if (!char.IsLetterOrDigit(c) && c != '_')
			{
				stringBuilder.Append('_');
			}
			else
			{
				stringBuilder.Append(c);
			}
		}
		return stringBuilder.ToString();
	}

	private static string FormatText3(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return string.Empty;
		}
		value = value.Trim().Trim('"');
		if (!value.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
		{
			return value + ".exe";
		}
		return value;
	}
}
