using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using WinABFeature.NativeEnums;
using WinABFeature.NativeStructs;

namespace WinABFeature;

public static class WinABFeatureCommands
{
	public static RTL_FEATURE_CONFIGURATION[]? Query(IEnumerable<uint>? featureIds = null, FeatureStoreScope storeScope = FeatureStoreScope.Runtime, RTL_FEATURE_CONFIGURATION_PRIORITY? priority = null)
	{
		List<uint> featureIds2 = featureIds?.ToList();
		List<RTL_FEATURE_CONFIGURATION> list = new List<RTL_FEATURE_CONFIGURATION>();
		if (ShouldUseRuntime(storeScope))
		{
			AppendConfigs(list, featureIds2, RTL_FEATURE_CONFIGURATION_TYPE.Runtime, priority);
		}
		if (ShouldUseBoot(storeScope))
		{
			AppendConfigs(list, featureIds2, RTL_FEATURE_CONFIGURATION_TYPE.Boot, priority);
		}
		if (list.Count != 0)
		{
			return list.ToArray();
		}
		return null;
	}

	public static FeatureOperationResult Enable(IEnumerable<uint> featureIds, FeatureSetOptions? options = null)
	{
		return ApplyState(featureIds, RTL_FEATURE_ENABLED_STATE.Enabled, options);
	}

	public static FeatureOperationResult Enable(uint featureId, FeatureSetOptions? options = null)
	{
		return Enable(new uint[1] { featureId }, options);
	}

	public static FeatureOperationResult Disable(IEnumerable<uint> featureIds, FeatureSetOptions? options = null)
	{
		return ApplyState(featureIds, RTL_FEATURE_ENABLED_STATE.Disabled, options);
	}

	public static FeatureOperationResult Disable(uint featureId, FeatureSetOptions? options = null)
	{
		return Disable(new uint[1] { featureId }, options);
	}

	public static FeatureOperationResult Reset(IEnumerable<uint> featureIds, FeatureResetOptions? options = null)
	{
		List<uint> list = featureIds?.ToList();
		if (list == null || list.Count == 0)
		{
			throw new ArgumentException("At least one feature id is required.", "featureIds");
		}
		FeatureResetOptions resetOptions = options ?? new FeatureResetOptions();
		RTL_FEATURE_CONFIGURATION_UPDATE[] updates = ((!resetOptions.Priority.HasValue) ? FindResettables(resetOptions.StoreScope, list, null, fullReset: false) : list.Select(delegate(uint id)
		{
			RTL_FEATURE_CONFIGURATION_UPDATE result = default(RTL_FEATURE_CONFIGURATION_UPDATE);
			result.FeatureId = id;
			result.Priority = resetOptions.Priority.Value;
			result.Operation = RTL_FEATURE_CONFIGURATION_OPERATION.ResetState;
			return result;
		}).ToArray());
		return ApplyUpdates(updates, resetOptions.StoreScope);
	}

	public static FeatureOperationResult Reset(uint featureId, FeatureResetOptions? options = null)
	{
		return Reset(new uint[1] { featureId }, options);
	}

	public static FeatureOperationResult FullReset(FeatureResetOptions? options = null)
	{
		FeatureResetOptions featureResetOptions = options ?? new FeatureResetOptions();
		return ApplyUpdates(FindResettables(featureResetOptions.StoreScope, null, featureResetOptions.Priority, fullReset: true), featureResetOptions.StoreScope);
	}

	public static ulong GetChangeStamp()
	{
		return WinABFeatureManager.QueryFeatureConfigurationChangeStamp();
	}

	public static RTL_FEATURE_USAGE_SUBSCRIPTION_DETAILS[]? QuerySubscriptions()
	{
		return WinABFeatureManager.QueryFeatureUsageSubscriptions();
	}

	public static SubscriptionOperationResult AddSubscriptions(IEnumerable<uint> featureIds, SubscriptionRequest request)
	{
		return ApplySubscriptionChange(BuildSubscriptions(featureIds, request), request, delete: false);
	}

	public static SubscriptionOperationResult AddSubscriptions(uint featureId, SubscriptionRequest request)
	{
		return AddSubscriptions(new uint[1] { featureId }, request);
	}

	public static SubscriptionOperationResult RemoveSubscriptions(IEnumerable<uint> featureIds, SubscriptionRequest request)
	{
		return ApplySubscriptionChange(BuildSubscriptions(featureIds, request), request, delete: true);
	}

	public static SubscriptionOperationResult RemoveSubscriptions(uint featureId, SubscriptionRequest request)
	{
		return RemoveSubscriptions(new uint[1] { featureId }, request);
	}

	public static Dictionary<uint, int> NotifyUsage(IEnumerable<uint> featureIds, ushort reportingKind, ushort reportingOptions = 0)
	{
		List<uint> list = featureIds?.ToList();
		if (list == null || list.Count == 0)
		{
			throw new ArgumentException("At least one feature id is required.", "featureIds");
		}
		Dictionary<uint, int> dictionary = new Dictionary<uint, int>();
		foreach (uint item in list)
		{
			RTL_FEATURE_USAGE_REPORT rTL_FEATURE_USAGE_REPORT = default(RTL_FEATURE_USAGE_REPORT);
			rTL_FEATURE_USAGE_REPORT.FeatureId = item;
			rTL_FEATURE_USAGE_REPORT.ReportingKind = reportingKind;
			rTL_FEATURE_USAGE_REPORT.ReportingOptions = reportingOptions;
			RTL_FEATURE_USAGE_REPORT report = rTL_FEATURE_USAGE_REPORT;
			dictionary[item] = WinABFeatureManager.NotifyFeatureUsage(ref report);
		}
		return dictionary;
	}

	public static int GetBootFeatureConfigurationState(out BSD_FEATURE_CONFIGURATION_STATE state)
	{
		return WinABFeatureManager.GetBootFeatureConfigurationState(out state);
	}

	public static int SetBootFeatureConfigurationState(BSD_FEATURE_CONFIGURATION_STATE state)
	{
		return WinABFeatureManager.SetBootFeatureConfigurationState(state);
	}

	public static bool FixLkgStore()
	{
		return WinABFeatureManager.FixLKGStore();
	}

	public static FeatureOperationResult FixPriority(FeatureStoreScope storeScope = FeatureStoreScope.Runtime)
	{
		FeatureOperationResult featureOperationResult = new FeatureOperationResult();
		if (ShouldUseRuntime(storeScope))
		{
			featureOperationResult.RuntimeAttempted = true;
			featureOperationResult.RuntimeStatus = ApplyPriorityFix(RTL_FEATURE_CONFIGURATION_TYPE.Runtime);
		}
		if (ShouldUseBoot(storeScope))
		{
			featureOperationResult.BootAttempted = true;
			featureOperationResult.BootStatus = ApplyPriorityFix(RTL_FEATURE_CONFIGURATION_TYPE.Boot);
			if (featureOperationResult.BootStatus == 0)
			{
				WinABFeatureManager.SetBootFeatureConfigurationState(BSD_FEATURE_CONFIGURATION_STATE.BootPending);
			}
		}
		return featureOperationResult;
	}

	public static ExportResult Export(string filePath, FeatureStoreScope storeScope = FeatureStoreScope.Runtime)
	{
		if (string.IsNullOrWhiteSpace(filePath))
		{
			throw new ArgumentException("A file path is required.", "filePath");
		}
		RTL_FEATURE_CONFIGURATION[] array = null;
		RTL_FEATURE_CONFIGURATION[] array2 = null;
		if (ShouldUseRuntime(storeScope))
		{
			array = WinABFeatureManager.QueryAllFeatureConfigurations();
		}
		if (ShouldUseBoot(storeScope))
		{
			array2 = WinABFeatureManager.QueryAllFeatureConfigurations(RTL_FEATURE_CONFIGURATION_TYPE.Boot);
		}
		using (FileStream output = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None))
		{
			using BinaryWriter bw = new BinaryWriter(output);
			SerializeConfigsToStream(bw, array);
			SerializeConfigsToStream(bw, array2);
		}
		return new ExportResult
		{
			RuntimeCount = ((array != null) ? array.Length : 0),
			BootCount = ((array2 != null) ? array2.Length : 0)
		};
	}

	public static ImportResult Import(string filePath, bool replaceExisting = false, FeatureStoreScope storeScope = FeatureStoreScope.Runtime)
	{
		if (string.IsNullOrWhiteSpace(filePath))
		{
			throw new ArgumentException("A file path is required.", "filePath");
		}
		List<RTL_FEATURE_CONFIGURATION> list;
		List<RTL_FEATURE_CONFIGURATION> list2;
		using (FileStream input = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
		{
			using BinaryReader br = new BinaryReader(input);
			list = DeserializeConfigsFromStream(br);
			list2 = DeserializeConfigsFromStream(br);
		}
		if (replaceExisting)
		{
			FullReset(new FeatureResetOptions
			{
				StoreScope = storeScope
			});
		}
		FeatureOperationResult featureOperationResult = new FeatureOperationResult();
		if (ShouldUseRuntime(storeScope) && list.Count > 0)
		{
			featureOperationResult.RuntimeAttempted = true;
			RTL_FEATURE_CONFIGURATION_UPDATE[] updates = ConvertConfigsToUpdates(list);
			featureOperationResult.RuntimeStatus = WinABFeatureManager.SetFeatureConfigurations(updates);
		}
		if (ShouldUseBoot(storeScope) && list2.Count > 0)
		{
			featureOperationResult.BootAttempted = true;
			RTL_FEATURE_CONFIGURATION_UPDATE[] updates2 = ConvertConfigsToUpdates(list2);
			featureOperationResult.BootStatus = WinABFeatureManager.SetFeatureConfigurations(updates2, RTL_FEATURE_CONFIGURATION_TYPE.Boot);
			if (featureOperationResult.BootStatus == 0)
			{
				WinABFeatureManager.SetBootFeatureConfigurationState(BSD_FEATURE_CONFIGURATION_STATE.BootPending);
			}
		}
		return new ImportResult
		{
			ApplyResult = featureOperationResult,
			RuntimeCount = list.Count,
			BootCount = list2.Count
		};
	}

	private static FeatureOperationResult ApplyState(IEnumerable<uint> featureIds, RTL_FEATURE_ENABLED_STATE state, FeatureSetOptions? options)
	{
		List<uint> list = featureIds?.ToList();
		if (list == null || list.Count == 0)
		{
			throw new ArgumentException("At least one feature id is required.", "featureIds");
		}
		FeatureSetOptions setOptions = options ?? new FeatureSetOptions();
		return ApplyUpdates(list.Select(delegate(uint id)
		{
			RTL_FEATURE_CONFIGURATION_UPDATE result = default(RTL_FEATURE_CONFIGURATION_UPDATE);
			result.FeatureId = id;
			result.EnabledState = state;
			result.EnabledStateOptions = setOptions.EnabledStateOptions;
			result.Priority = setOptions.Priority;
			result.Variant = setOptions.Variant;
			result.VariantPayloadKind = setOptions.VariantPayloadKind;
			result.VariantPayload = setOptions.VariantPayload;
			result.Operation = RTL_FEATURE_CONFIGURATION_OPERATION.FeatureState | RTL_FEATURE_CONFIGURATION_OPERATION.VariantState;
			return result;
		}).ToArray(), setOptions.StoreScope);
	}

	private static FeatureOperationResult ApplyUpdates(RTL_FEATURE_CONFIGURATION_UPDATE[] updates, FeatureStoreScope storeScope)
	{
		FeatureOperationResult featureOperationResult = new FeatureOperationResult();
		if (updates == null || updates.Length == 0)
		{
			return featureOperationResult;
		}
		if (ShouldUseRuntime(storeScope))
		{
			featureOperationResult.RuntimeAttempted = true;
			featureOperationResult.RuntimeStatus = WinABFeatureManager.SetFeatureConfigurations(updates);
		}
		if (ShouldUseBoot(storeScope))
		{
			featureOperationResult.BootAttempted = true;
			featureOperationResult.BootStatus = WinABFeatureManager.SetFeatureConfigurations(updates, RTL_FEATURE_CONFIGURATION_TYPE.Boot);
			if (featureOperationResult.BootStatus == 0)
			{
				WinABFeatureManager.SetBootFeatureConfigurationState(BSD_FEATURE_CONFIGURATION_STATE.BootPending);
			}
		}
		return featureOperationResult;
	}

	private static void AppendConfigs(List<RTL_FEATURE_CONFIGURATION> target, List<uint>? featureIds, RTL_FEATURE_CONFIGURATION_TYPE store, RTL_FEATURE_CONFIGURATION_PRIORITY? priority)
	{
		if (featureIds == null || featureIds.Count == 0)
		{
			RTL_FEATURE_CONFIGURATION[] array = WinABFeatureManager.QueryAllFeatureConfigurations(store);
			if (array == null)
			{
				return;
			}
			RTL_FEATURE_CONFIGURATION[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				RTL_FEATURE_CONFIGURATION item = array2[i];
				if (!priority.HasValue || item.Priority == priority.Value)
				{
					target.Add(item);
				}
			}
			return;
		}
		foreach (uint featureId in featureIds)
		{
			RTL_FEATURE_CONFIGURATION? rTL_FEATURE_CONFIGURATION = WinABFeatureManager.QueryFeatureConfiguration(featureId, store);
			if (rTL_FEATURE_CONFIGURATION.HasValue && (!priority.HasValue || rTL_FEATURE_CONFIGURATION.Value.Priority == priority.Value))
			{
				target.Add(rTL_FEATURE_CONFIGURATION.Value);
			}
		}
	}

	private static RTL_FEATURE_CONFIGURATION_UPDATE[] FindResettables(FeatureStoreScope storeScope, List<uint>? featureIds, RTL_FEATURE_CONFIGURATION_PRIORITY? priorityClamp, bool fullReset)
	{
		List<RTL_FEATURE_CONFIGURATION_UPDATE> list = new List<RTL_FEATURE_CONFIGURATION_UPDATE>();
		HashSet<string> dedupe = new HashSet<string>();
		if (ShouldUseRuntime(storeScope))
		{
			FindResettablesInternal(RTL_FEATURE_CONFIGURATION_TYPE.Runtime, featureIds, priorityClamp, fullReset, list, dedupe);
		}
		if (ShouldUseBoot(storeScope))
		{
			FindResettablesInternal(RTL_FEATURE_CONFIGURATION_TYPE.Boot, featureIds, priorityClamp, fullReset, list, dedupe);
		}
		return list.ToArray();
	}

	private static void FindResettablesInternal(RTL_FEATURE_CONFIGURATION_TYPE store, List<uint>? featureIds, RTL_FEATURE_CONFIGURATION_PRIORITY? priorityClamp, bool fullReset, List<RTL_FEATURE_CONFIGURATION_UPDATE> target, HashSet<string> dedupe)
	{
		RTL_FEATURE_CONFIGURATION[] array = WinABFeatureManager.QueryAllFeatureConfigurations(store);
		if (array == null)
		{
			return;
		}
		RTL_FEATURE_CONFIGURATION[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			RTL_FEATURE_CONFIGURATION rTL_FEATURE_CONFIGURATION = array2[i];
			if (!WinABFeatureManager.ImmutablePriorities.Contains(rTL_FEATURE_CONFIGURATION.Priority) && (!priorityClamp.HasValue || rTL_FEATURE_CONFIGURATION.Priority == priorityClamp.Value) && (fullReset || (featureIds != null && featureIds.Contains(rTL_FEATURE_CONFIGURATION.FeatureId))))
			{
				string item = $"{rTL_FEATURE_CONFIGURATION.FeatureId}-{(uint)rTL_FEATURE_CONFIGURATION.Priority}";
				if (dedupe.Add(item))
				{
					target.Add(new RTL_FEATURE_CONFIGURATION_UPDATE
					{
						FeatureId = rTL_FEATURE_CONFIGURATION.FeatureId,
						Priority = rTL_FEATURE_CONFIGURATION.Priority,
						Operation = RTL_FEATURE_CONFIGURATION_OPERATION.ResetState
					});
				}
			}
		}
	}

	private static SubscriptionOperationResult ApplySubscriptionChange(RTL_FEATURE_USAGE_SUBSCRIPTION_DETAILS[] subs, SubscriptionRequest request, bool delete)
	{
		SubscriptionOperationResult subscriptionOperationResult = new SubscriptionOperationResult();
		if (request.UpdateRuntime)
		{
			subscriptionOperationResult.RuntimeAttempted = true;
			subscriptionOperationResult.RuntimeStatus = (delete ? WinABFeatureManager.RemoveFeatureUsageSubscriptions(subs) : WinABFeatureManager.AddFeatureUsageSubscriptions(subs));
		}
		if (request.UpdateRegistry)
		{
			subscriptionOperationResult.RegistryAttempted = true;
			subscriptionOperationResult.RegistryStatus = (delete ? WinABFeatureManager.RemoveFeatureUsageSubscriptionsFromRegistry(subs) : WinABFeatureManager.AddFeatureUsageSubscriptionsToRegistry(subs));
		}
		return subscriptionOperationResult;
	}

	private static RTL_FEATURE_USAGE_SUBSCRIPTION_DETAILS[] BuildSubscriptions(IEnumerable<uint> featureIds, SubscriptionRequest request)
	{
		List<uint> list = featureIds?.ToList();
		if (list == null || list.Count == 0)
		{
			throw new ArgumentException("At least one feature id is required.", "featureIds");
		}
		if (request == null)
		{
			throw new ArgumentNullException("request");
		}
		if (request.ReportingTarget == 0L)
		{
			throw new ArgumentException("ReportingTarget must be non-zero.", "request");
		}
		RTL_FEATURE_USAGE_SUBSCRIPTION_DETAILS[] array = new RTL_FEATURE_USAGE_SUBSCRIPTION_DETAILS[list.Count];
		for (int i = 0; i < list.Count; i++)
		{
			array[i] = new RTL_FEATURE_USAGE_SUBSCRIPTION_DETAILS
			{
				FeatureId = list[i],
				ReportingKind = request.ReportingKind,
				ReportingOptions = request.ReportingOptions,
				ReportingTarget = request.ReportingTarget
			};
		}
		return array;
	}

	private static void SerializeConfigsToStream(BinaryWriter bw, RTL_FEATURE_CONFIGURATION[]? configurations)
	{
		if (configurations == null)
		{
			bw.Write(0);
			return;
		}
		bw.Write(configurations.Length);
		for (int i = 0; i < configurations.Length; i++)
		{
			RTL_FEATURE_CONFIGURATION rTL_FEATURE_CONFIGURATION = configurations[i];
			bw.Write(rTL_FEATURE_CONFIGURATION.FeatureId);
			bw.Write(rTL_FEATURE_CONFIGURATION.CompactState);
			bw.Write(rTL_FEATURE_CONFIGURATION.VariantPayload);
		}
	}

	private static List<RTL_FEATURE_CONFIGURATION> DeserializeConfigsFromStream(BinaryReader br)
	{
		int num = br.ReadInt32();
		List<RTL_FEATURE_CONFIGURATION> list = new List<RTL_FEATURE_CONFIGURATION>();
		for (int i = 0; i < num; i++)
		{
			RTL_FEATURE_CONFIGURATION rTL_FEATURE_CONFIGURATION = default(RTL_FEATURE_CONFIGURATION);
			rTL_FEATURE_CONFIGURATION.FeatureId = br.ReadUInt32();
			rTL_FEATURE_CONFIGURATION.CompactState = br.ReadUInt32();
			rTL_FEATURE_CONFIGURATION.VariantPayload = br.ReadUInt32();
			RTL_FEATURE_CONFIGURATION item = rTL_FEATURE_CONFIGURATION;
			if (!WinABFeatureManager.ImmutablePriorities.Contains(item.Priority))
			{
				list.Add(item);
			}
		}
		return list;
	}

	private static RTL_FEATURE_CONFIGURATION_UPDATE[] ConvertConfigsToUpdates(List<RTL_FEATURE_CONFIGURATION> configurations)
	{
		RTL_FEATURE_CONFIGURATION_UPDATE[] array = new RTL_FEATURE_CONFIGURATION_UPDATE[configurations.Count];
		for (int i = 0; i < array.Length; i++)
		{
			RTL_FEATURE_CONFIGURATION rTL_FEATURE_CONFIGURATION = configurations[i];
			array[i] = new RTL_FEATURE_CONFIGURATION_UPDATE
			{
				FeatureId = rTL_FEATURE_CONFIGURATION.FeatureId,
				Priority = rTL_FEATURE_CONFIGURATION.Priority,
				EnabledState = rTL_FEATURE_CONFIGURATION.EnabledState,
				EnabledStateOptions = (rTL_FEATURE_CONFIGURATION.IsWexpConfiguration ? RTL_FEATURE_ENABLED_STATE_OPTIONS.WexpConfig : RTL_FEATURE_ENABLED_STATE_OPTIONS.None),
				Variant = rTL_FEATURE_CONFIGURATION.Variant,
				VariantPayloadKind = rTL_FEATURE_CONFIGURATION.VariantPayloadKind,
				VariantPayload = rTL_FEATURE_CONFIGURATION.VariantPayload,
				Operation = (RTL_FEATURE_CONFIGURATION_OPERATION.FeatureState | RTL_FEATURE_CONFIGURATION_OPERATION.VariantState)
			};
		}
		return array;
	}

	private static int ApplyPriorityFix(RTL_FEATURE_CONFIGURATION_TYPE store)
	{
		RTL_FEATURE_CONFIGURATION[] array = WinABFeatureManager.QueryAllFeatureConfigurations(store);
		if (array == null || array.Length == 0)
		{
			return 0;
		}
		RTL_FEATURE_CONFIGURATION_UPDATE[] array2 = MakePriorityFixUpdates(array);
		if (array2 == null)
		{
			return 0;
		}
		return WinABFeatureManager.SetFeatureConfigurations(array2, store);
	}

	private static RTL_FEATURE_CONFIGURATION_UPDATE[]? MakePriorityFixUpdates(RTL_FEATURE_CONFIGURATION[] configurations)
	{
		IEnumerable<RTL_FEATURE_CONFIGURATION> enumerable = configurations.Where((RTL_FEATURE_CONFIGURATION x) => x.Priority == RTL_FEATURE_CONFIGURATION_PRIORITY.Service && !x.IsWexpConfiguration);
		if (!enumerable.Any())
		{
			return null;
		}
		RTL_FEATURE_CONFIGURATION_UPDATE[] array = new RTL_FEATURE_CONFIGURATION_UPDATE[enumerable.Count() * 2];
		int num = 0;
		foreach (RTL_FEATURE_CONFIGURATION item in enumerable)
		{
			array[num] = new RTL_FEATURE_CONFIGURATION_UPDATE
			{
				FeatureId = item.FeatureId,
				Priority = item.Priority,
				Operation = RTL_FEATURE_CONFIGURATION_OPERATION.ResetState
			};
			array[num + 1] = new RTL_FEATURE_CONFIGURATION_UPDATE
			{
				FeatureId = item.FeatureId,
				Priority = RTL_FEATURE_CONFIGURATION_PRIORITY.User,
				EnabledState = item.EnabledState,
				Variant = item.Variant,
				VariantPayloadKind = item.VariantPayloadKind,
				VariantPayload = item.VariantPayload,
				Operation = (RTL_FEATURE_CONFIGURATION_OPERATION.FeatureState | RTL_FEATURE_CONFIGURATION_OPERATION.VariantState)
			};
			num += 2;
		}
		return array;
	}

	private static bool ShouldUseRuntime(FeatureStoreScope storeScope)
	{
		if (storeScope != 0)
		{
			return storeScope == FeatureStoreScope.Both;
		}
		return true;
	}

	private static bool ShouldUseBoot(FeatureStoreScope storeScope)
	{
		if (storeScope != FeatureStoreScope.Boot)
		{
			return storeScope == FeatureStoreScope.Both;
		}
		return true;
	}
}
