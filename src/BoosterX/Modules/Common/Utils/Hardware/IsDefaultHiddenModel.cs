using System;
using System.Collections.Generic;
using System.Linq;
using BoosterX.Core;
using LibreHardwareMonitor.Hardware;

namespace BoosterX.Modules.Common.Utils.Hardware;

internal sealed class IsDefaultHiddenModel : ObservableViewModelBase
{
	private readonly SensorType _current;

	private readonly SingleManager _singleManager = new SingleManager();

	private bool _isDetailsExpanded;

	private bool _isLast;

	public string Id { get; }

	public string Name { get; }

	public bool IsDefaultHidden { get; }

	public string LowLimit { get; }

	public string HighLimit { get; }

	public string CriticalLowLimit { get; }

	public string CriticalHighLimit { get; }

	public bool HasLimits { get; }

	public IReadOnlyList<DescriptionModel6> Parameters { get; }

	public bool HasParameters => Parameters.Count > 0;

	public bool IsDetailsExpanded
	{
		get
		{
			return _isDetailsExpanded;
		}
		set
		{
			SetProperty(ref _isDetailsExpanded, value, "IsDetailsExpanded", null, Array.Empty<string>());
		}
	}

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

	public string Current => SensorTypeHelper.FormatText(_current, Name, _singleManager.GetNullable());

	public string Minimum => SensorTypeHelper.FormatText(_current, Name, _singleManager.GetNullable2());

	public string Maximum => SensorTypeHelper.FormatText(_current, Name, _singleManager.GetNullable3());

	public string Average => SensorTypeHelper.FormatText(_current, Name, _singleManager.GetSingle());

	internal IsDefaultHiddenModel(string value, string text, SensorType sensorType, bool flag3, float? amount4, float? amount5, float? amount6, float? amount7, IReadOnlyList<NameModel8> items)
	{
		Id = value;
		Name = text;
		_current = sensorType;
		IsDefaultHidden = flag3;
		LowLimit = SensorTypeHelper.FormatText(sensorType, text, amount4);
		HighLimit = SensorTypeHelper.FormatText(sensorType, text, amount5);
		CriticalLowLimit = SensorTypeHelper.FormatText(sensorType, text, amount6);
		CriticalHighLimit = SensorTypeHelper.FormatText(sensorType, text, amount7);
		HasLimits = amount4.HasValue || amount5.HasValue || amount6.HasValue || amount7.HasValue;
		Parameters = items.Select((NameModel8 nameModel83) => new DescriptionModel6(nameModel83)).ToArray();
	}

	internal void ApplySingle(float? value)
	{
		_singleManager.ApplySingle(value);
		RunActionString(new string[4] { "Current", "Minimum", "Maximum", "Average" });
	}
}
