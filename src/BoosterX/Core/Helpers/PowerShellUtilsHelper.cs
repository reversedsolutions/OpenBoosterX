using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Management.Automation;

namespace BoosterX.Core;

public static class PowerShellUtilsHelper
{
	public sealed class NameItem
	{
		private string _text;

		private string _text2;

		private string _text3;

		private bool _flag;

		private string _text4;

		private string _text5;

		private bool _flag2;

		private bool _flag3;

		private bool _flag4;

		private bool _flag5;

		private bool _flag6;

		private string _text6;

		public string Name { get; set; }

		public string Publisher { get; set; }

		public string Version { get; set; }

		public string InstallLocation { get; set; }

		public string Status { get; set; }

		public string DisplayName { get; set; }

		public string GetText()
		{
			return _text;
		}

		public void SetText(string value)
		{
			_text = value;
		}

		public string GetText2()
		{
			return _text2;
		}

		public void SetTextString(string value)
		{
			_text2 = value;
		}

		public string GetText3()
		{
			return _text3;
		}

		public void SetText2(string value)
		{
			_text3 = value;
		}

		public bool GetFlag()
		{
			return _flag;
		}

		public void SetFlag(bool enabled)
		{
			_flag = enabled;
		}

		public string GetText4()
		{
			return _text4;
		}

		public void SetText3(string value)
		{
			_text4 = value;
		}

		public string GetText5()
		{
			return _text5;
		}

		public void SetText4(string value)
		{
			_text5 = value;
		}

		public bool GetFlag2()
		{
			return _flag2;
		}

		public void SetFlagBoolean(bool enabled)
		{
			_flag2 = enabled;
		}

		public bool GetFlag3()
		{
			return _flag3;
		}

		public void SetFlag2(bool enabled)
		{
			_flag3 = enabled;
		}

		public bool GetFlag4()
		{
			return _flag4;
		}

		public void SetFlag3(bool enabled)
		{
			_flag4 = enabled;
		}

		public bool GetFlag5()
		{
			return _flag5;
		}

		public void SetFlag4(bool enabled)
		{
			_flag5 = enabled;
		}

		public bool GetFlag6()
		{
			return _flag6;
		}

		public void SetFlag5(bool enabled)
		{
			_flag6 = enabled;
		}

		public string GetText6()
		{
			return _text6;
		}

		public void SetText5(string value)
		{
			_text6 = value;
		}
	}

	public sealed class FullNameItem
	{
		public string FullName { get; set; }

		public string DisplayName { get; set; }
	}

	public static List<NameItem> ResolveNameItem(bool enabled)
	{
		if (WmiQueryService5.QueryWmi4())
		{
			if (enabled)
			{
				throw new InvalidOperationException("AppX inventory is unavailable in safe mode.");
			}
			return new List<NameItem>();
		}
		if (!enabled && TweakCheckerService.ReadRegistryValue12("AppXSvc") == "BEST")
		{
			return new List<NameItem>();
		}
		List<FullNameItem> list = GetFullNameItem();
		Collection<PSObject> collection = PowerShellService2.GetInstance().ResolveCollection("Get-AppxPackage -ErrorAction SilentlyContinue");
		if (enabled && collection == null)
		{
			throw new InvalidOperationException("AppX inventory query failed.");
		}
		if (collection != null && collection.Count != 0)
		{
			return collection.Where((PSObject pSObject2) => enabled || !string.Equals(pSObject2.Properties["SignatureKind"]?.Value?.ToString(), "System", StringComparison.OrdinalIgnoreCase)).Select(delegate(PSObject pSObject3)
			{
				NameItem nameItem2 = new NameItem();
				nameItem2.Name = pSObject3.Properties["Name"]?.Value?.ToString();
				nameItem2.Publisher = pSObject3.Properties["Publisher"]?.Value?.ToString();
				nameItem2.SetText(pSObject3.Properties["Architecture"]?.Value?.ToString());
				nameItem2.Version = pSObject3.Properties["Version"]?.Value?.ToString();
				nameItem2.SetText2(pSObject3.Properties["PackageFullName"]?.Value?.ToString());
				nameItem2.SetFlag(pSObject3.Properties["IsFramework"]?.Value?.ToString().ToLower() == "true");
				nameItem2.SetText3(pSObject3.Properties["PackageFamilyName"]?.Value?.ToString());
				nameItem2.SetText4(pSObject3.Properties["PublisherId"]?.Value?.ToString());
				nameItem2.SetFlagBoolean(pSObject3.Properties["IsResourcePackage"]?.Value?.ToString().ToLower() == "true");
				nameItem2.SetFlag2(pSObject3.Properties["IsBundle"]?.Value?.ToString().ToLower() == "true");
				nameItem2.SetFlag3(pSObject3.Properties["IsDevelopmentMode"]?.Value?.ToString().ToLower() == "true");
				nameItem2.SetFlag4(pSObject3.Properties["NonRemovable"]?.Value?.ToString().ToLower() == "true");
				nameItem2.SetFlag5(pSObject3.Properties["IsPartiallyStaged"]?.Value?.ToString().ToLower() == "true");
				nameItem2.SetText5(pSObject3.Properties["SignatureKind"]?.Value?.ToString());
				nameItem2.Status = pSObject3.Properties["Status"]?.Value?.ToString();
				NameItem nameItem = nameItem2;
				try
				{
					nameItem.InstallLocation = pSObject3.Properties["InstallLocation"]?.Value?.ToString();
				}
				catch
				{
					nameItem.InstallLocation = null;
				}
				FullNameItem fullNameItem9 = list.FirstOrDefault((FullNameItem fullNameItem8) => fullNameItem8.FullName == nameItem.GetText3());
				nameItem.DisplayName = ((fullNameItem9 != null) ? (fullNameItem9.DisplayName ?? nameItem.Name) : nameItem.Name);
				return nameItem;
			}).ToList();
		}
		return new List<NameItem>();
	}

	public static List<FullNameItem> GetFullNameItem()
	{
		return (PowerShellService2.GetInstance().ResolveCollection("[Windows.Management.Deployment.PackageManager,Windows.Web,ContentType=WindowsRuntime]::new().FindPackages() | Select-Object DisplayName -ExpandProperty Id") ?? new Collection<PSObject>()).ToList().Select(delegate(PSObject pSObject6)
		{
			try
			{
				return new FullNameItem
				{
					DisplayName = pSObject6.Properties["DisplayName"]?.Value.ToString(),
					FullName = pSObject6.Properties["FullName"]?.Value.ToString()
				};
			}
			catch
			{
				return new FullNameItem
				{
					DisplayName = null,
					FullName = pSObject6.Properties["FullName"]?.Value.ToString()
				};
			}
		}).ToList();
	}

	public static void LaunchProcess(string value)
	{
		try
		{
			Process.Start(new ProcessStartInfo
			{
				FileName = "powershell.exe",
				Arguments = value,
				WindowStyle = ProcessWindowStyle.Hidden
			});
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[PowerShellUtils] Failed to execute PowerShell command", exception);
		}
	}

	public static void LaunchProcessString(string value)
	{
		try
		{
			Process.Start(new ProcessStartInfo
			{
				FileName = "powershell.exe",
				Arguments = value,
				Verb = "runas",
				WindowStyle = ProcessWindowStyle.Hidden
			}).WaitForExit();
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("Failed to run PowerShell command and wait", exception);
		}
	}
}
