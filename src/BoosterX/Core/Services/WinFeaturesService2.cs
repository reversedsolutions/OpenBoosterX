using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Management;
using System.ServiceProcess;
using System.Threading;
using BoosterX.Internal.Json;
using BoosterX.Modules.AppFeatures.Modules.StoreX;
using Microsoft.Dism;
using PIManagerX;

namespace BoosterX.Core;

internal sealed class WinFeaturesService2
{
	private static bool _isEnabled = false;

	private static DismSession _dismSession;

	public static List<StateModel> List = new List<StateModel>();

	private static object _state = new object();

	private static readonly Dictionary<string, List<StateModel>> _cache = new Dictionary<string, List<StateModel>>(StringComparer.OrdinalIgnoreCase);

	private static FeaturesModel _featuresModel;

	private static readonly object _syncRoot = new object();

	private static volatile WinFeaturesService3 _winFeaturesService3;

	private static Stopwatch _stopwatch;

	private static bool _boolean;

	private static bool _isEnabled3;

	private static bool _isEnabled4;

	public static FeaturesModel CreateFeaturesModel(bool enabled)
	{
		return Compute(delegate
		{
			if (!enabled && _featuresModel != null)
			{
				return _featuresModel.GetFeaturesModel();
			}
			if (enabled)
			{
				List.Clear();
				_cache.Clear();
				_featuresModel = null;
			}
			FeaturesModel featuresModel;
			try
			{
				featuresModel = WmiQueryHelper11.GetFeaturesModel();
				CleanupResources(featuresModel);
				ResetState(featuresModel);
				AppLogger.Info("[WinFeatures] Fast WMI/CBS/MUM catalog loaded in " + $"{featuresModel.GetAmount():0.###} ms. Features={featuresModel.Features.Count}; " + $"Edges={featuresModel.GetDictionary().Sum((KeyValuePair<string, List<StateModel>> keyValuePair9) => keyValuePair9.Value.Count)}.");
			}
			catch (Exception exception)
			{
				AppLogger.WarnString("[WinFeatures] Fast WMI/CBS/MUM catalog was rejected. Falling back to DISM.", exception);
				featuresModel = GetFeaturesModel();
				ResetState(featuresModel);
				AppLogger.Info("[WinFeatures] Authoritative DISM fallback loaded. " + $"Features={featuresModel.Features.Count}; " + $"Edges={featuresModel.GetDictionary().Sum((KeyValuePair<string, List<StateModel>> keyValuePair10) => keyValuePair10.Value.Count)}.");
			}
			_featuresModel = featuresModel.GetFeaturesModel();
			return featuresModel.GetFeaturesModel();
		});
	}

	public static List<StateModel> ResolveStateModel(bool enabled)
	{
		return CreateFeaturesModel(enabled).Features;
	}

	private static void RunAction()
	{
		if (_isEnabled)
		{
			return;
		}
		DismApi.Initialize(DismLogLevel.LogErrors);
		try
		{
			_dismSession = DismApi.OpenOnlineSessionEx(new DismSessionOptions
			{
				ThrowExceptionOnRebootRequired = false
			});
			_isEnabled = true;
		}
		catch
		{
			DismApi.Shutdown();
			throw;
		}
	}

	private static FeaturesModel GetFeaturesModel()
	{
		RunAction();
		List<StateModel> list = DismApi.GetFeatures(_dismSession).Where((DismFeature dismFeature11) => !string.IsNullOrWhiteSpace(dismFeature11.FeatureName)).Select(delegate(DismFeature dismFeature12)
		{
			StateModel stateModel = new StateModel();
			stateModel.SetText(dismFeature12.FeatureName);
			stateModel.State = dismFeature12.State.ToString();
			return stateModel;
		})
			.ToList();
		Dictionary<string, List<StateModel>> dictionary = new Dictionary<string, List<StateModel>>(StringComparer.OrdinalIgnoreCase);
		foreach (StateModel item in list)
		{
			dictionary[item.GetText()] = ResolveStateModelString(item.GetText());
		}
		FeaturesModel featuresModel = new FeaturesModel();
		featuresModel.Features = list;
		featuresModel.SetDictionary(dictionary);
		featuresModel.SetFlag(enabled: false);
		return featuresModel;
	}

	private static void CleanupResources(FeaturesModel featuresModel)
	{
		foreach (string item in featuresModel.GetDictionary().Where((KeyValuePair<string, List<StateModel>> keyValuePair13) => keyValuePair13.Value.Any((StateModel stateModel14) => stateModel14.State == "Unknown")).Select((KeyValuePair<string, List<StateModel>> keyValuePair15) => keyValuePair15.Key)
			.ToList())
		{
			RunAction();
			featuresModel.GetDictionary()[item] = ResolveStateModelString(item);
		}
		if (featuresModel.GetDictionary().Values.SelectMany((List<StateModel> items16) => items16).Any((StateModel stateModel17) => stateModel17.State == "Unknown"))
		{
			throw new InvalidDataException("Fast catalog contains unresolved hidden parents.");
		}
	}

	private static List<StateModel> ResolveStateModelString(string value)
	{
		RunAction();
		return DismApi.GetFeatureParentByName(_dismSession, value, null).Where((DismFeature dismFeature18) => !string.IsNullOrWhiteSpace(dismFeature18.FeatureName)).Select(delegate(DismFeature dismFeature19)
		{
			StateModel stateModel = new StateModel();
			stateModel.SetText(dismFeature19.FeatureName);
			stateModel.State = dismFeature19.State.ToString();
			return stateModel;
		})
			.ToList();
	}

	private static void ResetState(FeaturesModel featuresModel)
	{
		List.Clear();
		List.AddRange(featuresModel.Features.Select(CreateStateModel));
		HashSet<string> _set = new HashSet<string>(featuresModel.Features.Select((StateModel stateModel20) => stateModel20.GetText()), StringComparer.OrdinalIgnoreCase);
		List.AddRange(featuresModel.GetDictionary().Values.SelectMany((List<StateModel> items21) => items21).Where((StateModel stateModel37) => !_set.Contains(stateModel37.GetText())).GroupBy((StateModel stateModel22) => stateModel22.GetText(), StringComparer.OrdinalIgnoreCase)
			.Select((IGrouping<string, StateModel> grouping23) => CreateStateModel(grouping23.First())));
		_cache.Clear();
		foreach (KeyValuePair<string, List<StateModel>> item in featuresModel.GetDictionary())
		{
			_cache[item.Key] = item.Value.Select(CreateStateModel).ToList();
		}
	}

	private static StateModel CreateStateModel(StateModel stateModel)
	{
		StateModel stateModel2 = new StateModel();
		stateModel2.SetText(stateModel.GetText());
		stateModel2.State = stateModel.State;
		return stateModel2;
	}

	public static void RunActionString(string value)
	{
		RunAction7(value, flag: true);
	}

	public static void RunAction2(string value)
	{
		RunAction7(value, flag: false);
	}

	public static void RunAction3(string value)
	{
		RunActionString(value);
	}

	public static void RunAction4(string value)
	{
		RunAction2(value);
	}

	public static List<StateModel> CreateStateModelString(string value)
	{
		return Compute(delegate
		{
			if (_cache.TryGetValue(value, out var value2))
			{
				return value2.Select(CreateStateModel).ToList();
			}
			List<StateModel> source = ResolveStateModelString(value);
			_cache[value] = source.Select(CreateStateModel).ToList();
			return source.Select(CreateStateModel).ToList();
		});
	}

	public static DismFeatureInfo CreateDismFeatureInfo(string value)
	{
		return Compute(delegate
		{
			RunAction();
			return DismApi.GetFeatureInfo(_dismSession, value);
		});
	}

	public static string FormatText(string value, bool flag)
	{
		return FormatTextString(value, flag) ?? "DEFAULT";
	}

	internal static string FormatTextString(string value, bool flag)
	{
		lock (_syncRoot)
		{
			if (Validate() || !Monitor.TryEnter(_state))
			{
				return null;
			}
		}
		try
		{
			StateModel stateModel50 = List.FirstOrDefault((StateModel stateModel49) => stateModel49.GetText() == value);
			if (stateModel50 != null && stateModel50 != null)
			{
				string state = stateModel50.State;
				if (state == "Installed" && flag)
				{
					return "BEST";
				}
				if (state == "Installed" && !flag)
				{
					return "DEFAULT";
				}
				if (state == "Staged" && flag)
				{
					return "DEFAULT";
				}
				if (state == "Staged" && !flag)
				{
					return "BEST";
				}
				if (state == "NotPresent" && flag)
				{
					return "DEFAULT";
				}
				if (state == "NotPresent" && !flag)
				{
					return "BEST";
				}
				if (state == "Removed" && flag)
				{
					return "DEFAULT";
				}
				if (state == "Removed" && !flag)
				{
					return "BEST";
				}
				return null;
			}
			return null;
		}
		finally
		{
			Monitor.Exit(_state);
		}
	}

	internal static List<ValueTypesDto> ResolveValueTypesDto(string value)
	{
		List<ValueTypesDto> list = new List<ValueTypesDto>();
		if (NetFx3Service.List.Contains(value))
		{
			list.Add(new ValueTypesDto
			{
				Value = "Enable",
				ValueTypes = new List<string> { "ON", "BEST" }
			});
			list.Add(new ValueTypesDto
			{
				Value = "Disable",
				ValueTypes = new List<string> { "OFF", "DEFAULT" }
			});
			return list;
		}
		list.Add(new ValueTypesDto
		{
			Value = "Disable",
			ValueTypes = new List<string> { "OFF", "BEST" }
		});
		list.Add(new ValueTypesDto
		{
			Value = "Enable",
			ValueTypes = new List<string> { "ON", "DEFAULT" }
		});
		return list;
	}

	internal static bool Validate()
	{
		WinFeaturesService3 winFeaturesService = _winFeaturesService3;
		if (winFeaturesService == null)
		{
			return false;
		}
		return !winFeaturesService.Validate();
	}

	public static bool GetBoolean()
	{
		return _boolean;
	}

	private static void SetBoolean(bool enabled)
	{
		_boolean = enabled;
	}

	public static bool GetBoolean2()
	{
		return _isEnabled3;
	}

	private static void SetBoolean2(bool enabled)
	{
		_isEnabled3 = enabled;
	}

	public static bool GetBoolean3()
	{
		return _isEnabled4;
	}

	private static void SetBoolean3(bool enabled)
	{
		_isEnabled4 = enabled;
	}

	internal static void RunAction5()
	{
		SetBoolean3(enabled: true);
	}

	internal static void ApplyAction(Action callback)
	{
		Compute(delegate
		{
			callback();
			return true;
		});
	}

	private static T Compute<T>(Func<T> selector)
	{
		lock (_syncRoot)
		{
			if (Validate() || !Monitor.TryEnter(_state))
			{
				throw new InvalidOperationException("FeaturesServicingBusy");
			}
		}
		try
		{
			return selector();
		}
		finally
		{
			Monitor.Exit(_state);
		}
	}

	private static string GetText()
	{
		return Path.Combine(DisabledDevicesService.Text6, "Features", "ApplyResults.json");
	}

	public static void RunAction6()
	{
		lock (_syncRoot)
		{
			SetBoolean(Validate());
			SetBoolean2(enabled: false);
			SetBoolean3(enabled: false);
			_stopwatch = null;
		}
	}

	public static List<ChangeModel> ResolveChangeModel(IEnumerable<EnableModel> items, Action<IReadOnlyList<EnableModel>> callback, Action callback2)
	{
		List<EnableModel> list = UninstallPendingHelper.ResolveEnableModel(items);
		return ResolveChangeModelEnableModel(list, delegate(WinFeaturesService3 winFeaturesSer4)
		{
			lock (_state)
			{
				try
				{
					return UninstallPendingHelper.ResolveChangeModel(list, ResolveReadOnlyDictionary, QueryWmi, (IReadOnlyList<EnableModel> items43) => CalculateValue(items43, winFeaturesSer4), WriteFile, delegate(IReadOnlyList<EnableModel> items44)
					{
						if (!winFeaturesSer4.Validate2())
						{
							callback?.Invoke(items44);
						}
					}, () => winFeaturesSer4.Validate2());
				}
				finally
				{
					_featuresModel = null;
					List.Clear();
					_cache.Clear();
				}
			}
		}, 180000, callback2);
	}

	internal static List<ChangeModel> ResolveChangeModelEnableModel(IReadOnlyList<EnableModel> items, Func<WinFeaturesService3, List<ChangeModel>> selector, int count2, Action callback)
	{
		if (items.Count == 0)
		{
			return new List<ChangeModel>();
		}
		Stopwatch stopwatch;
		WinFeaturesService3 winFeaturesService;
		lock (_syncRoot)
		{
			if (Validate())
			{
				SetBoolean(enabled: true);
				return UninstallPendingHelper.CreateChangeModel(items, "FeaturesServicingBusy");
			}
			stopwatch = _stopwatch ?? (_stopwatch = Stopwatch.StartNew());
			if (stopwatch.ElapsedMilliseconds >= count2)
			{
				SetBoolean(enabled: true);
				return UninstallPendingHelper.CreateChangeModel(items, "FeaturesSkippedTimeout");
			}
			SetBoolean(enabled: false);
			winFeaturesService = (_winFeaturesService3 = new WinFeaturesService3(items, selector));
		}
		List<ChangeModel> list = winFeaturesService.ResolveChangeModel((int)Math.Max(0L, count2 - stopwatch.ElapsedMilliseconds));
		if (list == null)
		{
			SetBoolean(enabled: true);
			callback?.Invoke();
			return UninstallPendingHelper.CreateChangeModel(items, "FeaturesSkippedTimeout");
		}
		SetBoolean(GetBoolean() | list.Any((ChangeModel changeModel24) => changeModel24.Outcome == FailedMode.Skipped));
		SetBoolean3(GetBoolean3() | list.Any((ChangeModel changeModel25) => changeModel25.Outcome == FailedMode.Failed));
		SetBoolean2(GetBoolean2() | list.Any((ChangeModel changeModel26) => changeModel26.Outcome == FailedMode.Pending || changeModel26.ExitCode.GetValueOrDefault() == 3010 || changeModel26.ExitCode.GetValueOrDefault() == -2147021886 || (changeModel26.State?.EndsWith("Pending", StringComparison.Ordinal) ?? false)));
		return list;
	}

	private static void RunAction7(string value, bool flag)
	{
		ChangeModel changeModel = ResolveChangeModel(new EnableModel[1]
		{
			new EnableModel
			{
				Name = value,
				Enable = flag
			}
		}, null, null).Single();
		if (!changeModel.Accepted)
		{
			throw new InvalidOperationException("Feature " + value + ": " + changeModel.Error);
		}
	}

	private static IReadOnlyDictionary<string, string> ResolveReadOnlyDictionary(string value)
	{
		RunAction();
		using DismSession session = DismApi.OpenOnlineSessionEx(new DismSessionOptions
		{
			ThrowExceptionOnRebootRequired = false
		});
		return ((value == null) ? DismApi.GetFeatures(session) : DismApi.GetFeaturesByPackageName(session, value)).ToDictionary<DismFeature, string, string>((DismFeature dismFeature27) => dismFeature27.FeatureName, (DismFeature dismFeature28) => dismFeature28.State.ToString(), StringComparer.OrdinalIgnoreCase);
	}

	private static void QueryWmi(bool enabled)
	{
		if (enabled)
		{
			ConfigureWindowsService("wuauserv");
			ConfigureWindowsService("BITS");
			return;
		}
		ConfigureWindowsService("Winmgmt");
		ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("root\\cimv2", "SELECT Caption FROM Win32_OperatingSystem");
		try
		{
			managementObjectSearcher.Options.Timeout = TimeSpan.FromSeconds(30.0);
			using ManagementObjectCollection managementObjectCollection = managementObjectSearcher.Get();
			if (managementObjectCollection.Count == 0)
			{
				throw new InvalidOperationException("WMI readiness query returned no operating system.");
			}
			ConfigureWindowsService("TrustedInstaller");
		}
		finally
		{
			((IDisposable)managementObjectSearcher).Dispose();
		}
	}

	private static void ConfigureWindowsService(string value)
	{
		ServiceController serviceController = new ServiceController(value);
		try
		{
			serviceController.Refresh();
			if (serviceController.Status == ServiceControllerStatus.StopPending)
			{
				serviceController.WaitForStatus(ServiceControllerStatus.Stopped, TimeSpan.FromSeconds(30.0));
			}
			serviceController.Refresh();
			if (serviceController.Status != ServiceControllerStatus.Running)
			{
				if (serviceController.Status != ServiceControllerStatus.StartPending)
				{
					serviceController.Start();
				}
				serviceController.WaitForStatus(ServiceControllerStatus.Running, TimeSpan.FromSeconds(30.0));
			}
		}
		finally
		{
			((IDisposable)serviceController).Dispose();
		}
	}

	private static int CalculateValue(IReadOnlyList<EnableModel> items, WinFeaturesService3 winFeaturesService3)
	{
		if (winFeaturesService3.Validate2())
		{
			return 1223;
		}
		using (AppLogger.LogErrorString($"Features.Batch; enable={items[0].Enable}; count={items.Count}"))
		{
			string text = UninstallPendingHelper.FormatText(items);
			using DismSession session = DismApi.OpenOnlineSessionEx(new DismSessionOptions
			{
				ThrowExceptionOnRebootRequired = false
			});
			if (winFeaturesService3.Validate2())
			{
				return 1223;
			}
			int num = (items[0].Enable ? PManagerX.DismEnableFeature(session, text, items[0].PackageName, (items[0].PackageName != null) ? PManagerX.DismPackageIdentifier.Name : PManagerX.DismPackageIdentifier.None, limitAccess: false, IntPtr.Zero, 0u, enableAll: false, winFeaturesService3.GetEventWaitHandle().SafeWaitHandle, IntPtr.Zero, IntPtr.Zero) : PManagerX.DismDisableFeature(session, text, items[0].PackageName, removePayload: false, winFeaturesService3.GetEventWaitHandle().SafeWaitHandle, IntPtr.Zero, IntPtr.Zero));
			AppLogger.Info($"[WinFeatures] DISM result=0x{num:X8}; features={text}; timedOut={winFeaturesService3.Validate2()}");
			return num;
		}
	}

	private static List<ChangeModel> ReadFile()
	{
		if (!File.Exists(GetText()))
		{
			return new List<ChangeModel>();
		}
		return JsonConvert.DeserializeObject<List<ChangeModel>>(File.ReadAllText(GetText())) ?? new List<ChangeModel>();
	}

	private static void WriteFile(IReadOnlyList<ChangeModel> items)
	{
		List<ChangeModel> list = ReadFile();
		list.RemoveAll((ChangeModel changeModel39) => items.Any((ChangeModel changeModel6) => string.Equals(changeModel6.Change.Name, changeModel39.Change.Name, StringComparison.OrdinalIgnoreCase) && string.Equals(changeModel6.Change.PackageName, changeModel39.Change.PackageName, StringComparison.OrdinalIgnoreCase)));
		list.AddRange(items);
		Directory.CreateDirectory(Path.GetDirectoryName(GetText()));
		string text = GetText() + ".tmp";
		File.WriteAllText(text, JsonConvert.FormatText13(list, (JsonSerializerResult3)1));
		if (File.Exists(GetText()))
		{
			File.Replace(text, GetText(), null);
		}
		else
		{
			File.Move(text, GetText());
		}
	}

	internal static IReadOnlyList<EnableModel> GetEnableModel()
	{
		lock (_syncRoot)
		{
			if (Validate() || !Monitor.TryEnter(_state))
			{
				return Array.Empty<EnableModel>();
			}
		}
		try
		{
			List<ChangeModel> list = ReadFile().Where((ChangeModel changeModel29) => changeModel29.Outcome != FailedMode.Applied).ToList();
			if (list.Count == 0)
			{
				return Array.Empty<EnableModel>();
			}
			foreach (IGrouping<string, ChangeModel> item in list.GroupBy((ChangeModel changeModel30) => changeModel30.Change.PackageName, StringComparer.OrdinalIgnoreCase))
			{
				IReadOnlyDictionary<string, string> readOnlyDictionary = ResolveReadOnlyDictionary(item.Key);
				foreach (ChangeModel item2 in item)
				{
					readOnlyDictionary.TryGetValue(item2.Change.Name, out var value);
					item2.State = value;
					item2.Outcome = UninstallPendingHelper.ResolveFailedMode(item2.Change.Enable, value);
					AppLogger.Info($"[WinFeatures] Reconciled {item2.Change.Name}: {item2.Outcome}; state={value}");
				}
			}
			List<ChangeModel> list2 = list.Where((ChangeModel changeModel31) => !changeModel31.Accepted && !changeModel31.RetryOffered).ToList();
			foreach (ChangeModel item3 in list2)
			{
				item3.RetryOffered = true;
			}
			WriteFile(list);
			SetBoolean2(GetBoolean2() | list.Any((ChangeModel changeModel32) => changeModel32.Outcome == FailedMode.Pending));
			return list2.Select((ChangeModel changeModel33) => changeModel33.Change).ToList();
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[WinFeatures] Could not reconcile previous feature changes", exception);
			return Array.Empty<EnableModel>();
		}
		finally
		{
			Monitor.Exit(_state);
		}
	}
}
