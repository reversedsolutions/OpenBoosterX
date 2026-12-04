using System;
using System.Linq;
using System.Runtime.InteropServices;
using Microsoft.Win32;
using WinABFeature.NativeEnums;
using WinABFeature.NativeMethods;
using WinABFeature.NativeStructs;

namespace WinABFeature;

public static class WinABFeatureManager
{
	public static readonly RTL_FEATURE_CONFIGURATION_PRIORITY[] ImmutablePriorities = new RTL_FEATURE_CONFIGURATION_PRIORITY[5]
	{
		RTL_FEATURE_CONFIGURATION_PRIORITY.ImageDefault,
		RTL_FEATURE_CONFIGURATION_PRIORITY.EKB,
		RTL_FEATURE_CONFIGURATION_PRIORITY.ImageDefaultEditionOverride,
		RTL_FEATURE_CONFIGURATION_PRIORITY.Security,
		RTL_FEATURE_CONFIGURATION_PRIORITY.ImageOverride
	};

	private const int RtlBsdItemFeatureConfigurationState = 17;

	public unsafe static RTL_FEATURE_CONFIGURATION[]? QueryAllFeatureConfigurations(RTL_FEATURE_CONFIGURATION_TYPE configurationType = RTL_FEATURE_CONFIGURATION_TYPE.Runtime)
	{
		return QueryAllFeatureConfigurations(configurationType, null);
	}

	public unsafe static RTL_FEATURE_CONFIGURATION[]? QueryAllFeatureConfigurations(RTL_FEATURE_CONFIGURATION_TYPE configurationType, ref ulong changeStamp)
	{
		fixed (ulong* changeStamp2 = &changeStamp)
		{
			return QueryAllFeatureConfigurations(configurationType, changeStamp2);
		}
	}

	public unsafe static RTL_FEATURE_CONFIGURATION[]? QueryAllFeatureConfigurations(RTL_FEATURE_CONFIGURATION_TYPE configurationType, ulong* changeStamp)
	{
		WinABFeatNatives.RtlQueryAllFeatureConfigurations(configurationType, changeStamp, null, out var featureConfigurationCount);
		if (featureConfigurationCount == 0)
		{
			return null;
		}
		RTL_FEATURE_CONFIGURATION[] array = new RTL_FEATURE_CONFIGURATION[featureConfigurationCount];
		int num;
		fixed (RTL_FEATURE_CONFIGURATION* featureConfigurations = array)
		{
			num = WinABFeatNatives.RtlQueryAllFeatureConfigurations(configurationType, changeStamp, featureConfigurations, out featureConfigurationCount);
		}
		if (num != 0)
		{
			return null;
		}
		return array;
	}

	public static RTL_FEATURE_CONFIGURATION? QueryFeatureConfiguration(uint featureId, RTL_FEATURE_CONFIGURATION_TYPE configurationType = RTL_FEATURE_CONFIGURATION_TYPE.Runtime)
	{
		ulong changeStamp = 0uL;
		return QueryFeatureConfiguration(featureId, configurationType, ref changeStamp);
	}

	public static RTL_FEATURE_CONFIGURATION? QueryFeatureConfiguration(uint featureId, RTL_FEATURE_CONFIGURATION_TYPE configurationType, ref ulong changeStamp)
	{
		if (WinABFeatNatives.RtlQueryFeatureConfiguration(featureId, configurationType, ref changeStamp, out var featureConfiguration) == 0)
		{
			return featureConfiguration;
		}
		return null;
	}

	public static ulong QueryFeatureConfigurationChangeStamp()
	{
		return WinABFeatNatives.RtlQueryFeatureConfigurationChangeStamp();
	}

	public static int SetFeatureConfigurations(RTL_FEATURE_CONFIGURATION_UPDATE[] updates, RTL_FEATURE_CONFIGURATION_TYPE configurationType = RTL_FEATURE_CONFIGURATION_TYPE.Runtime)
	{
		ulong previousChangeStamp = 0uL;
		return SetFeatureConfigurations(updates, configurationType, ref previousChangeStamp);
	}

	public static int SetFeatureConfigurations(RTL_FEATURE_CONFIGURATION_UPDATE[] updates, RTL_FEATURE_CONFIGURATION_TYPE configurationType, ref ulong previousChangeStamp)
	{
		for (int i = 0; i < updates.Length; i++)
		{
			RTL_FEATURE_CONFIGURATION_UPDATE rTL_FEATURE_CONFIGURATION_UPDATE = updates[i];
			if (ImmutablePriorities.Contains(rTL_FEATURE_CONFIGURATION_UPDATE.Priority))
			{
				throw new ArgumentException($"{rTL_FEATURE_CONFIGURATION_UPDATE.Priority} ({(int)rTL_FEATURE_CONFIGURATION_UPDATE.Priority}) is an immutable priority and can't be written to.");
			}
			if (rTL_FEATURE_CONFIGURATION_UPDATE.Priority == RTL_FEATURE_CONFIGURATION_PRIORITY.UserPolicy && !rTL_FEATURE_CONFIGURATION_UPDATE.UserPolicyPriorityCompatible)
			{
				throw new ArgumentException("UserPolicy priority overrides do not support persisting properties other than EnabledState.");
			}
		}
		if (configurationType != RTL_FEATURE_CONFIGURATION_TYPE.Runtime)
		{
			return SetFeatureConfigurationsInRegistry(updates, previousChangeStamp);
		}
		return WinABFeatNatives.RtlSetFeatureConfigurations(ref previousChangeStamp, RTL_FEATURE_CONFIGURATION_TYPE.Runtime, updates, updates.Length);
	}

	public static IntPtr RegisterFeatureConfigurationChangeNotification(FeatureConfigurationChangeCallback callback)
	{
		return RegisterFeatureConfigurationChangeNotification(callback, IntPtr.Zero);
	}

	public static IntPtr RegisterFeatureConfigurationChangeNotification(FeatureConfigurationChangeCallback callback, IntPtr context)
	{
		WinABFeatNatives.RtlRegisterFeatureConfigurationChangeNotification(callback, context, IntPtr.Zero, out var subscription);
		return subscription;
	}

	public static IntPtr RegisterFeatureConfigurationChangeNotification(FeatureConfigurationChangeCallback callback, IntPtr context, ref ulong waitForChangeStamp)
	{
		WinABFeatNatives.RtlRegisterFeatureConfigurationChangeNotification(callback, context, ref waitForChangeStamp, out var subscription);
		return subscription;
	}

	public static int UnregisterFeatureConfigurationChangeNotification(IntPtr notification)
	{
		return WinABFeatNatives.RtlUnregisterFeatureConfigurationChangeNotification(notification);
	}

	public unsafe static RTL_FEATURE_USAGE_SUBSCRIPTION_DETAILS[]? QueryFeatureUsageSubscriptions()
	{
		WinABFeatNatives.RtlQueryFeatureUsageNotificationSubscriptions(null, out var subscriptionCount);
		if (subscriptionCount == 0)
		{
			return null;
		}
		RTL_FEATURE_USAGE_SUBSCRIPTION_DETAILS[] array = new RTL_FEATURE_USAGE_SUBSCRIPTION_DETAILS[subscriptionCount];
		int num;
		fixed (RTL_FEATURE_USAGE_SUBSCRIPTION_DETAILS* subscriptions = array)
		{
			num = WinABFeatNatives.RtlQueryFeatureUsageNotificationSubscriptions(subscriptions, out subscriptionCount);
		}
		if (num != 0)
		{
			return null;
		}
		return array;
	}

	public static int AddFeatureUsageSubscriptions(RTL_FEATURE_USAGE_SUBSCRIPTION_DETAILS[] subscriptions)
	{
		return WinABFeatNatives.RtlSubscribeForFeatureUsageNotification(subscriptions, subscriptions.Length);
	}

	public static int RemoveFeatureUsageSubscriptions(RTL_FEATURE_USAGE_SUBSCRIPTION_DETAILS[] subscriptions)
	{
		return WinABFeatNatives.RtlUnsubscribeFromFeatureUsageNotifications(subscriptions, subscriptions.Length);
	}

	public static int NotifyFeatureUsage(ref RTL_FEATURE_USAGE_REPORT report)
	{
		return WinABFeatNatives.RtlNotifyFeatureUsage(ref report);
	}

	public static int SetBootFeatureConfigurationState(BSD_FEATURE_CONFIGURATION_STATE state)
	{
		int data = (int)state;
		return WinABFeatNatives.RtlSetSystemBootStatus(17, ref data, 4, IntPtr.Zero);
	}

	public static int GetBootFeatureConfigurationState(out BSD_FEATURE_CONFIGURATION_STATE state)
	{
		int data;
		int result = WinABFeatNatives.RtlGetSystemBootStatus(17, out data, 4, IntPtr.Zero);
		state = (BSD_FEATURE_CONFIGURATION_STATE)data;
		return result;
	}

	public static bool FixLKGStore()
	{
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("CurrentControlSet\\Control\\FeatureManagement\\LastKnownGood");
			if (registryKey == null)
			{
				return false;
			}
			byte[] array = (byte[])registryKey.GetValue("LKGConfiguration");
			if (BitConverter.ToInt32(array, 0) == 0)
			{
				return false;
			}
			int num = 4;
			int num2 = Marshal.SizeOf(typeof(RTL_FEATURE_CONFIGURATION));
			byte[] array2 = new byte[array.Length - num2];
			Array.Copy(array, num + num2, array2, num, array2.Length - num);
			registryKey.SetValue("LKGConfiguration", array2);
			return true;
		}
		catch
		{
			return false;
		}
	}

	public static int InitializeBootStatusDataFile()
	{
		return WinABFeatNatives.RtlCreateBootStatusDataFile(null);
	}

	private static int SetFeatureConfigurationsInRegistry(RTL_FEATURE_CONFIGURATION_UPDATE[] updates, ulong previousStamp)
	{
		if (previousStamp != 0)
		{
			ulong num = QueryFeatureConfigurationChangeStamp();
			if (previousStamp != num)
			{
				return -1073741823;
			}
		}
		try
		{
			for (int i = 0; i < updates.Length; i++)
			{
				RTL_FEATURE_CONFIGURATION_UPDATE rTL_FEATURE_CONFIGURATION_UPDATE = updates[i];
				bool flag = rTL_FEATURE_CONFIGURATION_UPDATE.Priority == RTL_FEATURE_CONFIGURATION_PRIORITY.UserPolicy;
				string text = ObfuscationHelpers.ObfuscateFeatureId(rTL_FEATURE_CONFIGURATION_UPDATE.FeatureId).ToString();
				string text2 = (flag ? "SYSTEM\\CurrentControlSet\\Policies\\Microsoft\\FeatureManagement\\Overrides" : $"SYSTEM\\CurrentControlSet\\Control\\FeatureManagement\\Overrides\\{(int)rTL_FEATURE_CONFIGURATION_UPDATE.Priority}\\{text}");
				if (rTL_FEATURE_CONFIGURATION_UPDATE.Operation == RTL_FEATURE_CONFIGURATION_OPERATION.ResetState)
				{
					if (flag)
					{
						RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(text2);
						if (registryKey != null)
						{
							using (registryKey)
							{
								registryKey.DeleteValue(text);
							}
						}
					}
					else
					{
						Registry.LocalMachine.DeleteSubKeyTree(text2, throwOnMissingSubKey: false);
					}
					continue;
				}
				using RegistryKey registryKey3 = Registry.LocalMachine.CreateSubKey(text2);
				if (rTL_FEATURE_CONFIGURATION_UPDATE.Operation.HasFlag(RTL_FEATURE_CONFIGURATION_OPERATION.FeatureState))
				{
					if (flag)
					{
						registryKey3.SetValue(text, (int)rTL_FEATURE_CONFIGURATION_UPDATE.EnabledState);
					}
					else
					{
						registryKey3.SetValue("EnabledState", (int)rTL_FEATURE_CONFIGURATION_UPDATE.EnabledState);
						registryKey3.SetValue("EnabledStateOptions", (int)rTL_FEATURE_CONFIGURATION_UPDATE.EnabledStateOptions);
					}
				}
				if (!flag && rTL_FEATURE_CONFIGURATION_UPDATE.Operation.HasFlag(RTL_FEATURE_CONFIGURATION_OPERATION.VariantState))
				{
					registryKey3.SetValue("Variant", (int)rTL_FEATURE_CONFIGURATION_UPDATE.Variant);
					registryKey3.SetValue("VariantPayload", (int)rTL_FEATURE_CONFIGURATION_UPDATE.VariantPayload);
					registryKey3.SetValue("VariantPayloadKind", (int)rTL_FEATURE_CONFIGURATION_UPDATE.VariantPayloadKind);
				}
			}
			return 0;
		}
		catch (Exception ex)
		{
			return ex.HResult;
		}
	}

	public static int AddFeatureUsageSubscriptionsToRegistry(RTL_FEATURE_USAGE_SUBSCRIPTION_DETAILS[] subscriptions)
	{
		try
		{
			for (int i = 0; i < subscriptions.Length; i++)
			{
				RTL_FEATURE_USAGE_SUBSCRIPTION_DETAILS rTL_FEATURE_USAGE_SUBSCRIPTION_DETAILS = subscriptions[i];
				uint num = ObfuscationHelpers.ObfuscateFeatureId(rTL_FEATURE_USAGE_SUBSCRIPTION_DETAILS.FeatureId);
				using RegistryKey registryKey = Registry.LocalMachine.CreateSubKey($"SYSTEM\\CurrentControlSet\\Control\\FeatureManagement\\UsageSubscriptions\\{num}\\{{{Guid.NewGuid()}}}");
				registryKey.SetValue("ReportingKind", (int)rTL_FEATURE_USAGE_SUBSCRIPTION_DETAILS.ReportingKind);
				registryKey.SetValue("ReportingOptions", (int)rTL_FEATURE_USAGE_SUBSCRIPTION_DETAILS.ReportingOptions);
				registryKey.SetValue("ReportingTarget", BitConverter.GetBytes(rTL_FEATURE_USAGE_SUBSCRIPTION_DETAILS.ReportingTarget));
			}
			return 0;
		}
		catch (Exception ex)
		{
			return ex.HResult;
		}
	}

	public static int RemoveFeatureUsageSubscriptionsFromRegistry(RTL_FEATURE_USAGE_SUBSCRIPTION_DETAILS[] subscriptions)
	{
		try
		{
			for (int i = 0; i < subscriptions.Length; i++)
			{
				RTL_FEATURE_USAGE_SUBSCRIPTION_DETAILS rTL_FEATURE_USAGE_SUBSCRIPTION_DETAILS = subscriptions[i];
				string text = "SYSTEM\\CurrentControlSet\\Control\\FeatureManagement\\UsageSubscriptions\\" + ObfuscationHelpers.ObfuscateFeatureId(rTL_FEATURE_USAGE_SUBSCRIPTION_DETAILS.FeatureId);
				RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(text, writable: true);
				if (registryKey == null)
				{
					continue;
				}
				bool flag = false;
				using (registryKey)
				{
					string[] subKeyNames = registryKey.GetSubKeyNames();
					foreach (string text2 in subKeyNames)
					{
						bool flag2 = false;
						using (RegistryKey registryKey2 = registryKey.OpenSubKey(text2))
						{
							if ((int)registryKey2.GetValue("ReportingKind") == rTL_FEATURE_USAGE_SUBSCRIPTION_DETAILS.ReportingKind && BitConverter.ToUInt64((byte[])registryKey2.GetValue("ReportingTarget"), 0) == rTL_FEATURE_USAGE_SUBSCRIPTION_DETAILS.ReportingTarget)
							{
								flag2 = true;
							}
						}
						if (flag2)
						{
							registryKey.DeleteSubKeyTree(text2, throwOnMissingSubKey: false);
						}
					}
					flag = registryKey.SubKeyCount == 0;
				}
				if (flag)
				{
					Registry.LocalMachine.DeleteSubKeyTree(text, throwOnMissingSubKey: false);
				}
			}
			return 0;
		}
		catch (Exception ex)
		{
			return ex.HResult;
		}
	}
}
