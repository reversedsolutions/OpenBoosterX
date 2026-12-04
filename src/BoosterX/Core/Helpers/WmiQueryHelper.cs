using System;
using System.Management;

namespace BoosterX.Core;

internal static class WmiQueryHelper
{
	private static readonly object _syncRoot = new object();

	private static bool? _isEnabled;

	internal static bool Validate()
	{
		lock (_syncRoot)
		{
			if (_isEnabled.HasValue)
			{
				return _isEnabled.Value;
			}
			try
			{
				_isEnabled = CalculateValue() > 1;
			}
			catch (Exception exception)
			{
				AppLogger.WarnString("Failed to enumerate Windows boot loader entries.", exception);
				_isEnabled = false;
			}
			return _isEnabled.Value;
		}
	}

	internal static void RunAction()
	{
		lock (_syncRoot)
		{
			_isEnabled = null;
		}
	}

	private static int CalculateValue()
	{
		ConnectionOptions options = new ConnectionOptions
		{
			EnablePrivileges = true,
			Impersonation = ImpersonationLevel.Impersonate
		};
		ManagementScope managementScope = new ManagementScope("\\\\.\\root\\WMI", options);
		managementScope.Connect();
		ManagementClass managementClass = new ManagementClass(managementScope, new ManagementPath("BcdStore"), null);
		try
		{
			using ManagementBaseObject managementBaseObject = managementClass.GetMethodParameters("OpenStore");
			managementBaseObject["File"] = string.Empty;
			using ManagementBaseObject managementBaseObject2 = managementClass.InvokeMethod("OpenStore", managementBaseObject, null);
			if (managementBaseObject2 != null && (bool)managementBaseObject2["ReturnValue"])
			{
				string text = (managementBaseObject2["Store"] as ManagementBaseObject)?["__RELPATH"]?.ToString();
				if (string.IsNullOrWhiteSpace(text))
				{
					text = "BcdStore.FilePath=\"\"";
				}
				ManagementObject managementObject = new ManagementObject(managementScope, new ManagementPath(text), null);
				try
				{
					managementObject.Get();
					using ManagementBaseObject managementBaseObject3 = managementObject.GetMethodParameters("EnumerateObjects");
					managementBaseObject3["Type"] = 270532611u;
					using ManagementBaseObject managementBaseObject4 = managementObject.InvokeMethod("EnumerateObjects", managementBaseObject3, null);
					if (managementBaseObject4 != null && (bool)managementBaseObject4["ReturnValue"])
					{
						return (managementBaseObject4["Objects"] is ManagementBaseObject[] array) ? array.Length : 0;
					}
					return 0;
				}
				finally
				{
					((IDisposable)managementObject).Dispose();
				}
			}
			return 0;
		}
		finally
		{
			((IDisposable)managementClass).Dispose();
		}
	}
}
