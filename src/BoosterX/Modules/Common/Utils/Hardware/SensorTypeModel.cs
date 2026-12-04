using System;
using System.Windows.Media;
using BoosterX.Core;
using BoosterX.Modules.Tweaking.Modules.Nvidia;
using LibreHardwareMonitor.Hardware;
using Material.Icons;

namespace BoosterX.Modules.Common.Utils.Hardware;

internal sealed class SensorTypeModel : ObservableViewModelBase
{
	private readonly Action<SensorType, bool> _callback;

	private bool _isSelected;

	private bool _isEnabled;

	public SensorType SensorType { get; }

	public string Name { get; }

	public MaterialIconKind Icon { get; }

	public Brush AccentBrush { get; }

	public bool IsSelected
	{
		get
		{
			return _isSelected;
		}
		set
		{
			if (SetProperty(ref _isSelected, value, "IsSelected", null, Array.Empty<string>()) && !_isEnabled)
			{
				_callback(SensorType, value);
			}
		}
	}

	internal SensorTypeModel(SensorType sensorType, Action<SensorType, bool> callback)
	{
		SensorType = sensorType;
		_callback = callback;
		Name = sensorType.ToString();
		Icon = EmbeddedControllerHelper.ResolveMaterialIconKind(sensorType);
		AccentBrush = EmbeddedControllerHelper.ResolveBrushSensorType(sensorType);
	}

	internal void SetIsSelected(bool enabled)
	{
		_isEnabled = true;
		IsSelected = enabled;
		_isEnabled = false;
	}
}
