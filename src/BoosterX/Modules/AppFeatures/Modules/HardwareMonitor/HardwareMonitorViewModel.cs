using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using BoosterX.Core;
using BoosterX.Internal.Json;
using BoosterX.Modules.Common.Utils.Hardware;
using BoosterX.Modules.Tweaking.Modules.Nvidia;
using LibreHardwareMonitor.Hardware;

namespace BoosterX.Modules.AppFeatures.Modules.HardwareMonitor;

internal sealed class HardwareMonitorViewModel : ObservableViewModelBase
{
	private readonly Dictionary<string, HardwareTypeModel> _cache = new Dictionary<string, HardwareTypeModel>();

	private readonly Dictionary<string, IsDefaultHiddenModel> _cache2 = new Dictionary<string, IsDefaultHiddenModel>();

	private readonly Dictionary<SensorType, SensorTypeModel> _cache3 = new Dictionary<SensorType, SensorTypeModel>();

	private readonly HashSet<string> __set;

	private readonly HashSet<string> __set2;

	private readonly HashSet<string> __set3;

	private bool _isConfiguring;

	private bool _isCompact;

	private bool _isEnabled;

	private bool _isEnabled2;

	private NameModel10 _selectedInterval;

	public ObservableCollection<HardwareTypeModel> HardwareGroups { get; } = new ObservableCollection<HardwareTypeModel>();


	public ObservableCollection<SensorTypeModel> SensorFilters { get; } = new ObservableCollection<SensorTypeModel>();


	public IReadOnlyList<NameModel10> RefreshIntervals { get; }

	public bool IsConfiguring
	{
		get
		{
			return _isConfiguring;
		}
		set
		{
			if (SetProperty(ref _isConfiguring, value, "IsConfiguring", null, new string[1] { "IsMonitoring" }))
			{
				RegistryStorageService.WriteValue("HardwareMonitorConfigureView", value, "BoosterX");
			}
		}
	}

	public bool IsMonitoring => !IsConfiguring;

	public bool IsCompact
	{
		get
		{
			return _isCompact;
		}
		set
		{
			if (SetProperty(ref _isCompact, value, "IsCompact", null, Array.Empty<string>()))
			{
				RegistryStorageService.WriteValue("HardwareMonitorCompactMode", value, "BoosterX");
			}
		}
	}

	public NameModel10 SelectedInterval
	{
		get
		{
			return _selectedInterval;
		}
		set
		{
			if (value != null && SetProperty(ref _selectedInterval, value, "SelectedInterval", null, Array.Empty<string>()))
			{
				RegistryStorageService.WriteValue("HardwareMonitorRefreshInterval", value.GetNumber(), "BoosterX");
			}
		}
	}

	internal HardwareMonitorViewModel()
	{
		RefreshIntervals = new BoosterX.Core.ArrayReadOnlyList<NameModel10>(new NameModel10[5]
		{
			new NameModel10("250 ms", 250),
			new NameModel10("500 ms", 500),
			new NameModel10("1 s", 1000),
			new NameModel10("2 s", 2000),
			new NameModel10("5 s", 5000)
		});
		int count = RegistryStorageService.ReadValue("HardwareMonitorRefreshInterval", 1000, "BoosterX");
		_selectedInterval = RefreshIntervals.FirstOrDefault((NameModel10 nameModel1023) => nameModel1023.GetNumber() == count) ?? RefreshIntervals[2];
		_isCompact = RegistryStorageService.ReadValue("HardwareMonitorCompactMode", item2: false, "BoosterX");
		_isConfiguring = RegistryStorageService.ReadValue("HardwareMonitorConfigureView", item2: false, "BoosterX");
		__set = ResolveString("HardwareMonitorHiddenCategories");
		__set2 = ResolveString("HardwareMonitorCollapsedHardware");
		__set3 = ResolveString("HardwareMonitorCollapsedCategories");
	}

	internal void ResetState()
	{
		_cache.Clear();
		_cache2.Clear();
		_cache3.Clear();
		HardwareGroups.Clear();
		SensorFilters.Clear();
	}

	internal void AddEntry(IReadOnlyList<SensorTypeManager> items)
	{
		HashSet<string> hashSet = new HashSet<string>();
		HashSet<string> hashSet2 = new HashSet<string>();
		foreach (SensorTypeManager item in items)
		{
			if (!_cache.TryGetValue(item.GetText(), out var value))
			{
				value = new HardwareTypeModel(item.GetText(), item.GetText2(), item.GetText3(), item.GetText4(), item.GetText5(), !__set2.Contains(item.GetText()), ApplyHardwareTypeModel, ApplyHardwareTypeModel2);
				_cache.Add(item.GetText(), value);
				int count = EmbeddedControllerHelper.CalculateValue(item.GetText3());
				int index = HardwareGroups.TakeWhile((HardwareTypeModel hardwareTypeMo10) => EmbeddedControllerHelper.CalculateValue(hardwareTypeMo10.HardwareType) <= count).Count();
				HardwareGroups.Insert(index, value);
				CleanupResources3();
			}
			hashSet.Add(item.GetText());
			HardwareIdModel hardwareIdModel = value.ResolveHardwareIdModel(item.GetSensorType(), !__set.Contains(FormatText(item.GetText(), item.GetSensorType())), !__set3.Contains(FormatText(item.GetText(), item.GetSensorType())), AddEntryHardwareIdModel, ApplyHardwareIdModel);
			AddEntrySensorType(item.GetSensorType());
			if (value.IsExpanded && hardwareIdModel.IsSelected && hardwareIdModel.IsExpanded)
			{
				if (!_cache2.TryGetValue(item.GetText6(), out var value2))
				{
					value2 = new IsDefaultHiddenModel(item.GetText6(), item.GetText7(), item.GetSensorType(), item.GetFlag(), item.GetNullable2(), item.GetNullable3(), item.GetNullable4(), item.GetNullable5(), item.GetReadOnlyList());
					_cache2.Add(item.GetText6(), value2);
					hardwareIdModel.Sensors.Add(value2);
					CleanupResourcesHardwareIdModel(hardwareIdModel);
				}
				value2.ApplySingle(item.GetNullable());
				hashSet2.Add(item.GetText6());
			}
		}
		RemoveEntry(hashSet2);
		RemoveEntrySet(hashSet);
	}

	private void RemoveEntry(ISet<string> set)
	{
		HardwareTypeModel[] array = HardwareGroups.ToArray();
		for (int i = 0; i < array.Length; i++)
		{
			HardwareIdModel[] array2 = array[i].Categories.ToArray();
			foreach (HardwareIdModel hardwareIdModel in array2)
			{
				IsDefaultHiddenModel[] array3 = hardwareIdModel.Sensors.Where((IsDefaultHiddenModel isDefaultHidde8) => !set.Contains(isDefaultHidde8.Id)).ToArray();
				foreach (IsDefaultHiddenModel isDefaultHiddenModel in array3)
				{
					hardwareIdModel.Sensors.Remove(isDefaultHiddenModel);
					_cache2.Remove(isDefaultHiddenModel.Id);
				}
				CleanupResourcesHardwareIdModel(hardwareIdModel);
			}
		}
	}

	private void RemoveEntrySet(ISet<string> set)
	{
		HardwareTypeModel[] array = HardwareGroups.Where((HardwareTypeModel hardwareTypeMo4) => !set.Contains(hardwareTypeMo4.Id)).ToArray();
		foreach (HardwareTypeModel hardwareTypeModel in array)
		{
			HardwareGroups.Remove(hardwareTypeModel);
			_cache.Remove(hardwareTypeModel.Id);
		}
		CleanupResources3();
		CleanupResources2();
	}

	internal void CleanupResources(bool enabled)
	{
		_isEnabled2 = true;
		foreach (HardwareTypeModel hardwareGroup in HardwareGroups)
		{
			hardwareGroup.IsExpanded = enabled;
			foreach (HardwareIdModel category in hardwareGroup.Categories)
			{
				category.IsExpanded = enabled;
			}
		}
		_isEnabled2 = false;
		RunAction3();
	}

	internal void RunActionBoolean(bool enabled)
	{
		ApplyAction(delegate
		{
			foreach (HardwareIdModel item in HardwareGroups.SelectMany((HardwareTypeModel hardwareTypeMo13) => hardwareTypeMo13.Categories))
			{
				item.IsSelected = enabled;
			}
		});
	}

	private void ApplyHardwareTypeModel(HardwareTypeModel hardwareTypeModel, bool flag)
	{
		ApplyAction(delegate
		{
			foreach (HardwareIdModel category in hardwareTypeModel.Categories)
			{
				category.IsSelected = flag;
			}
		});
	}

	private void ApplySensorType(SensorType sensorType, bool flag)
	{
		ApplyAction(delegate
		{
			foreach (HardwareIdModel item in HardwareGroups.SelectMany((HardwareTypeModel hardwareTypeMo14) => hardwareTypeMo14.Categories).Where((HardwareIdModel hardwareIdMode19) => hardwareIdMode19.SensorType == sensorType))
			{
				item.IsSelected = flag;
			}
		});
	}

	private void ApplyAction(Action callback)
	{
		_isEnabled = true;
		callback();
		_isEnabled = false;
		CleanupResources2();
		RunAction2();
	}

	private void AddEntryHardwareIdModel(HardwareIdModel hardwareIdModel)
	{
		string item = FormatText(hardwareIdModel.HardwareId, hardwareIdModel.SensorType);
		if (hardwareIdModel.IsSelected)
		{
			__set.Remove(item);
		}
		else
		{
			__set.Add(item);
		}
		_cache[hardwareIdModel.HardwareId].CleanupResources();
		if (!_isEnabled)
		{
			CleanupResources2();
			RunAction2();
		}
	}

	private void ApplyHardwareTypeModel2(HardwareTypeModel hardwareTypeModel)
	{
		AddEntrySet(__set2, hardwareTypeModel.Id, hardwareTypeModel.IsExpanded);
		if (!_isEnabled2)
		{
			RunAction3();
		}
	}

	private void ApplyHardwareIdModel(HardwareIdModel hardwareIdModel)
	{
		AddEntrySet(__set3, FormatText(hardwareIdModel.HardwareId, hardwareIdModel.SensorType), hardwareIdModel.IsExpanded);
		if (!_isEnabled2)
		{
			RunAction3();
		}
	}

	private static void AddEntrySet(ISet<string> set, string text, bool flag2)
	{
		if (flag2)
		{
			set.Remove(text);
		}
		else
		{
			set.Add(text);
		}
	}

	private void AddEntrySensorType(SensorType sensorType)
	{
		if (!_cache3.ContainsKey(sensorType))
		{
			SensorTypeModel sensorTypeModel = new SensorTypeModel(sensorType, ApplySensorType);
			_cache3.Add(sensorType, sensorTypeModel);
			int count = EmbeddedControllerHelper.CalculateValueSensorType(sensorType, flag: true);
			int index = SensorFilters.TakeWhile((SensorTypeModel sensorTypeMode25) => EmbeddedControllerHelper.CalculateValueSensorType(sensorTypeMode25.SensorType, flag: true) <= count).Count();
			SensorFilters.Insert(index, sensorTypeModel);
			CleanupResources2();
		}
	}

	private void CleanupResources2()
	{
		foreach (KeyValuePair<SensorType, SensorTypeModel> keyValuePair in _cache3)
		{
			HardwareIdModel[] array = HardwareGroups.SelectMany((HardwareTypeModel hardwareTypeMo15) => hardwareTypeMo15.Categories).Where((HardwareIdModel hardwareIdMode2) => hardwareIdMode2.SensorType == keyValuePair.Key).ToArray();
			keyValuePair.Value.SetIsSelected(array.Length != 0 && array.All((HardwareIdModel hardwareIdMode16) => hardwareIdMode16.IsSelected));
		}
	}

	private void RunAction2()
	{
		RegistryStorageService.WriteString("HardwareMonitorHiddenCategories", JsonConvert.SerializeObject2(__set), "BoosterX");
	}

	private void RunAction3()
	{
		RegistryStorageService.WriteString("HardwareMonitorCollapsedHardware", JsonConvert.SerializeObject2(__set2), "BoosterX");
		RegistryStorageService.WriteString("HardwareMonitorCollapsedCategories", JsonConvert.SerializeObject2(__set3), "BoosterX");
	}

	private static HashSet<string> ResolveString(string value)
	{
		string value2 = RegistryStorageService.ReadString(value, "BoosterX");
		if (string.IsNullOrEmpty(value2))
		{
			return new HashSet<string>();
		}
		try
		{
			return JsonConvert.DeserializeObject<HashSet<string>>(value2) ?? new HashSet<string>();
		}
		catch (BoosterXException3 arg)
		{
			AppLogger.Debug($"[HardwareMonitor] Failed to load view settings: {arg}");
			return new HashSet<string>();
		}
	}

	private static string FormatText(string value, SensorType sensorType)
	{
		return $"{value}|{sensorType}";
	}

	private void CleanupResources3()
	{
		HardwareTypeModel hardwareTypeModel = HardwareGroups.LastOrDefault();
		foreach (HardwareTypeModel hardwareGroup in HardwareGroups)
		{
			hardwareGroup.IsLast = hardwareGroup == hardwareTypeModel;
		}
	}

	private static void CleanupResourcesHardwareIdModel(HardwareIdModel hardwareIdModel)
	{
		IsDefaultHiddenModel isDefaultHiddenModel = hardwareIdModel.Sensors.LastOrDefault();
		foreach (IsDefaultHiddenModel sensor in hardwareIdModel.Sensors)
		{
			sensor.IsLast = sensor == isDefaultHiddenModel;
		}
	}
}
