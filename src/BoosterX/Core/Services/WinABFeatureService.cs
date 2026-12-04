using System;
using WinABFeature;
using WinABFeature.NativeEnums;
using WinABFeature.NativeStructs;

namespace BoosterX.Core;

internal sealed class WinABFeatureService
{
	public static bool? ResolveBoolean(uint value)
	{
		try
		{
			RTL_FEATURE_CONFIGURATION? rTL_FEATURE_CONFIGURATION = WinABFeatureManager.QueryFeatureConfiguration(value);
			if (rTL_FEATURE_CONFIGURATION.HasValue)
			{
				return ResolveBooleanRTL_FEATURE_ENABLED_STATE(rTL_FEATURE_CONFIGURATION.Value.EnabledState);
			}
			RTL_FEATURE_CONFIGURATION? rTL_FEATURE_CONFIGURATION2 = WinABFeatureManager.QueryFeatureConfiguration(value, RTL_FEATURE_CONFIGURATION_TYPE.Boot);
			if (rTL_FEATURE_CONFIGURATION2.HasValue)
			{
				return ResolveBooleanRTL_FEATURE_ENABLED_STATE(rTL_FEATURE_CONFIGURATION2.Value.EnabledState);
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString($"[WinABFeature] Failed to query feature {value}", exception);
		}
		return null;
	}

	public static void ApplyUInt32(uint value)
	{
		ApplyUInt323(value, flag: true);
	}

	public static void ApplyUInt322(uint value)
	{
		ApplyUInt323(value, flag: false);
	}

	private static void ApplyUInt323(uint value, bool flag)
	{
		ApplyUInt324(value, flag, (uint value3, bool flag3P1, FeatureSetOptions featureSetOpti3P2) => (!flag3P1) ? WinABFeatureCommands.Disable(value3, featureSetOpti3P2) : WinABFeatureCommands.Enable(value3, featureSetOpti3P2), WinABFeatureManager.QueryFeatureConfiguration);
	}

	internal static void ApplyUInt324(uint value, bool flag, Func<uint, bool, FeatureSetOptions, FeatureOperationResult> selector, Func<uint, RTL_FEATURE_CONFIGURATION_TYPE, RTL_FEATURE_CONFIGURATION?> selector2)
	{
		FeatureSetOptions arg = new FeatureSetOptions
		{
			StoreScope = FeatureStoreScope.Both,
			Priority = RTL_FEATURE_CONFIGURATION_PRIORITY.Test
		};
		FeatureOperationResult featureOperationResult = selector(value, flag, arg);
		if (featureOperationResult != null && featureOperationResult.Success)
		{
			RTL_FEATURE_ENABLED_STATE rTL_FEATURE_ENABLED_STATE = ((!flag) ? RTL_FEATURE_ENABLED_STATE.Disabled : RTL_FEATURE_ENABLED_STATE.Enabled);
			RTL_FEATURE_CONFIGURATION_TYPE[] array = new RTL_FEATURE_CONFIGURATION_TYPE[2]
			{
				RTL_FEATURE_CONFIGURATION_TYPE.Runtime,
				RTL_FEATURE_CONFIGURATION_TYPE.Boot
			};
			int num = 0;
			RTL_FEATURE_CONFIGURATION_TYPE rTL_FEATURE_CONFIGURATION_TYPE;
			while (true)
			{
				if (num < array.Length)
				{
					rTL_FEATURE_CONFIGURATION_TYPE = array[num];
					RTL_FEATURE_CONFIGURATION? rTL_FEATURE_CONFIGURATION = selector2(value, rTL_FEATURE_CONFIGURATION_TYPE);
					if (!rTL_FEATURE_CONFIGURATION.HasValue || rTL_FEATURE_CONFIGURATION.Value.EnabledState != rTL_FEATURE_ENABLED_STATE)
					{
						break;
					}
					num++;
					continue;
				}
				return;
			}
			throw new InvalidOperationException($"Feature {value} did not reach {rTL_FEATURE_ENABLED_STATE} in {rTL_FEATURE_CONFIGURATION_TYPE}.");
		}
		throw new InvalidOperationException($"Feature {value} update failed: " + $"Runtime={featureOperationResult?.RuntimeStatus}, Boot={featureOperationResult?.BootStatus}.");
	}

	private static bool? ResolveBooleanRTL_FEATURE_ENABLED_STATE(RTL_FEATURE_ENABLED_STATE rTL_FEATURE_ENABLED_STATE)
	{
		return rTL_FEATURE_ENABLED_STATE switch
		{
			RTL_FEATURE_ENABLED_STATE.Enabled => true, 
			RTL_FEATURE_ENABLED_STATE.Disabled => false, 
			_ => null, 
		};
	}
}
