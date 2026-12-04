using System;
using System.Collections.ObjectModel;
using System.Windows.Media;
using BoosterX.Core;
using BoosterX.Modules.Tweaking.Modules.Nvidia;
using LibreHardwareMonitor.Hardware;
using Material.Icons;

namespace BoosterX.Modules.Common.Utils.Hardware;

internal sealed class HardwareIdModel : ObservableViewModelBase
{
	private readonly Action<HardwareIdModel> _callback;

	private readonly Action<HardwareIdModel> _callback2;

	private bool _isExpanded;

	private bool _isLastVisible;

	private bool _isSelected;

	public string HardwareId { get; }

	public SensorType SensorType { get; }

	public string Name { get; }

	public MaterialIconKind Icon { get; }

	public Brush AccentBrush { get; }

	public ObservableCollection<IsDefaultHiddenModel> Sensors { get; } = new ObservableCollection<IsDefaultHiddenModel>();


	public bool IsLastVisible
	{
		get
		{
			return _isLastVisible;
		}
		internal set
		{
			SetProperty(ref _isLastVisible, value, "IsLastVisible", null, Array.Empty<string>());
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

	public bool IsSelected
	{
		get
		{
			return _isSelected;
		}
		set
		{
			SetProperty(ref _isSelected, value, "IsSelected", RunAction3, Array.Empty<string>());
		}
	}

	internal HardwareIdModel(string value, SensorType sensorType, bool flag2, bool flag3, Action<HardwareIdModel> callback, Action<HardwareIdModel> callback2)
	{
		HardwareId = value;
		SensorType = sensorType;
		_isSelected = flag2;
		_isExpanded = flag3;
		_callback = callback;
		_callback2 = callback2;
		Name = sensorType.ToString();
		Icon = EmbeddedControllerHelper.ResolveMaterialIconKind(sensorType);
		AccentBrush = EmbeddedControllerHelper.ResolveBrushSensorType(sensorType);
	}

	private void RunAction2()
	{
		_callback2(this);
	}

	private void RunAction3()
	{
		_callback(this);
	}
}
