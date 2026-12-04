using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Media;
using BoosterX.Core;
using BoosterX.Modules.Tweaking.Modules.Nvidia;
using LibreHardwareMonitor.Hardware;

namespace BoosterX.Modules.Common.Utils.Hardware;

internal sealed class HardwareTypeModel : ObservableViewModelBase
{
	private readonly Dictionary<SensorType, HardwareIdModel> _cache = new Dictionary<SensorType, HardwareIdModel>();

	private readonly Action<HardwareTypeModel, bool> _callback;

	private readonly Action<HardwareTypeModel> _callback2;

	private bool _isExpanded;

	private bool _isLast;

	public string Id { get; }

	public string Name { get; }

	public string HardwareType { get; }

	public string PropertiesText { get; }

	public string Report { get; }

	public bool HasProperties => !string.IsNullOrWhiteSpace(PropertiesText);

	public bool HasReport => !string.IsNullOrWhiteSpace(Report);

	public string Badge { get; }

	public Brush AccentBrush { get; }

	public ObservableCollection<HardwareIdModel> Categories { get; } = new ObservableCollection<HardwareIdModel>();


	public IEnumerable<HardwareIdModel> ConfigureCategories => Categories.OrderBy((HardwareIdModel hardwareIdMode3) => EmbeddedControllerHelper.CalculateValueSensorType(hardwareIdMode3.SensorType, flag: false));

	public bool IsLast
	{
		get
		{
			return _isLast;
		}
		internal set
		{
			SetProperty(ref _isLast, value, "IsLast", null, Array.Empty<string>());
		}
	}

	public bool HasVisibleCategories => Categories.Any((HardwareIdModel hardwareIdMode4) => hardwareIdMode4.IsSelected);

	public bool IsSelected
	{
		get
		{
			return HasVisibleCategories;
		}
		set
		{
			_callback(this, value);
		}
	}

	public bool IsExpanded
	{
		get
		{
			return _isExpanded;
		}
		set
		{
			SetProperty(ref _isExpanded, value, "IsExpanded", RunAction2, Array.Empty<string>());
		}
	}

	internal HardwareTypeModel(string value, string text, string text2, string text3, string text4, bool flag5, Action<HardwareTypeModel, bool> callback, Action<HardwareTypeModel> callback2)
	{
		Id = value;
		Name = text;
		HardwareType = text2;
		PropertiesText = text3;
		Report = text4;
		_isExpanded = flag5;
		_callback = callback;
		_callback2 = callback2;
		AccentBrush = EmbeddedControllerHelper.ResolveBrush(text2);
		Badge = EmbeddedControllerHelper.FormatText(text2);
	}

	internal HardwareIdModel ResolveHardwareIdModel(SensorType sensorType, bool flag, bool flag2, Action<HardwareIdModel> callback, Action<HardwareIdModel> callback2)
	{
		if (_cache.TryGetValue(sensorType, out var value))
		{
			return value;
		}
		value = new HardwareIdModel(Id, sensorType, flag, flag2, callback, callback2);
		_cache.Add(sensorType, value);
		Categories.Add(value);
		OnPropertyChanged("ConfigureCategories");
		CleanupResources();
		return value;
	}

	internal void CleanupResources()
	{
		HardwareIdModel hardwareIdModel = Categories.LastOrDefault((HardwareIdModel hardwareIdMode5) => hardwareIdMode5.IsSelected);
		foreach (HardwareIdModel category in Categories)
		{
			category.IsLastVisible = category == hardwareIdModel;
		}
		RunActionString(new string[2] { "HasVisibleCategories", "IsSelected" });
	}

	private void RunAction2()
	{
		_callback2(this);
	}
}
