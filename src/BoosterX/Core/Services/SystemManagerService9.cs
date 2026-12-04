using System;
using System.Text;
using System.Threading;
using Microsoft.Win32;

namespace BoosterX.Core;

internal sealed class SystemManagerService9 : GroupPolicyManager
{
	public readonly bool IsEnabled;

	public SystemManagerService9(UInt32Handler2 uInt32Handler2 = null)
	{
		uInt32Handler2 = uInt32Handler2 ?? new UInt32Handler2();
		if (_groupPolicyObject.OpenLocalMachineGPO(uInt32Handler2.CalculateValue()) != 0)
		{
			throw new Exception("Unable to open local machine GPO");
		}
		IsEnabled = true;
	}

	public SystemManagerService9(string value, UInt32Handler2 uInt32Handler2 = null)
	{
		uInt32Handler2 = uInt32Handler2 ?? new UInt32Handler2();
		if (_groupPolicyObject.OpenRemoteMachineGPO(value, uInt32Handler2.CalculateValue()) != 0)
		{
			throw new Exception($"Unable to open GPO on remote machine '{value}'");
		}
		IsEnabled = false;
	}

	public static void RunActionString(string value, string text, RegistryValueKind registryValueKind)
	{
		string text3;
		GroupPolicySection groupPolicySection;
		string text2 = TryResolve(value, out text3, out groupPolicySection);
		Exception exception = null;
		Thread thread = new Thread((ThreadStart)delegate
		{
			try
			{
				SystemManagerService9 systemManagerService = new SystemManagerService9();
				using (RegistryKey registryKey = systemManagerService.ResolveRegistryKey(groupPolicySection))
				{
					if (text == null)
					{
						using RegistryKey registryKey2 = registryKey.OpenSubKey(text2, writable: true);
						registryKey2?.DeleteValue(text3);
					}
					else
					{
						using RegistryKey registryKey3 = registryKey.CreateSubKey(text2);
						registryKey3.SetValue(text3, text, registryValueKind);
					}
				}
				systemManagerService.RunAction();
			}
			catch (Exception ex)
			{
				exception = ex;
			}
		});
		thread.SetApartmentState(ApartmentState.STA);
		thread.Start();
		thread.Join();
		if (exception != null)
		{
			AppLogger.WarnString("Unable to update policy setting '" + value + "', continuing with the remaining policy operations", exception);
		}
	}

	public static object ComputeString(string value)
	{
		string text2;
		GroupPolicySection groupPolicySection;
		string text = TryResolve(value, out text2, out groupPolicySection);
		object state = null;
		Thread thread = new Thread((ThreadStart)delegate
		{
			using RegistryKey registryKey = new SystemManagerService9().ResolveRegistryKey(groupPolicySection);
			using RegistryKey registryKey2 = registryKey.OpenSubKey(text, writable: true);
			if (registryKey2 == null)
			{
				state = null;
			}
			else
			{
				state = registryKey2.GetValue(text2);
			}
		});
		thread.SetApartmentState(ApartmentState.STA);
		thread.Start();
		thread.Join();
		return state;
	}

	private static string TryResolve(string value, out string text, out GroupPolicySection groupPolicySection)
	{
		string[] array = value.Split('!');
		string text2 = array[0];
		string text3 = text2.Substring(0, text2.IndexOf('\\'));
		text2 = text2.Substring(text2.IndexOf('\\') + 1);
		text = array[1];
		if (!text3.Equals("HKLM", StringComparison.OrdinalIgnoreCase) && !text3.Equals("HKEY_LOCAL_MACHINE", StringComparison.OrdinalIgnoreCase))
		{
			groupPolicySection = GroupPolicySection.User;
		}
		else
		{
			groupPolicySection = GroupPolicySection.Machine;
		}
		return text2;
	}

	internal override string FormatText(GroupPolicySection groupPolicySection)
	{
		StringBuilder stringBuilder = new StringBuilder(1024);
		if (_groupPolicyObject.GetFileSysPath((uint)groupPolicySection, stringBuilder, 1024) != 0)
		{
			throw new Exception($"Unable to retrieve path to section '{Enum.GetName(typeof(GroupPolicySection), groupPolicySection)}'");
		}
		return stringBuilder.ToString();
	}
}
