using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Media;
using BoosterX.Core;
using BoosterX.Modules.Common.Utils.UI;

namespace BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

internal sealed class IsAutoTestingModel : ObservableViewModelBase
{
	private int? _editorValue;

	private int? _autoAppliedCo;

	private string _autoTemperature = "—";

	private string _monitorTemperature = "—";

	private string _monitorEffectiveClock = "—";

	private string _monitorCoreClock = "—";

	private string _autoEffectiveClock = "—";

	private string _autoCoreClock = "—";

	private string _autoStatus = "—";

	private readonly Queue<(DateTime, float)> _queue = new Queue<(DateTime, float)>();

	private readonly Queue<(DateTime, float)> _queue2 = new Queue<(DateTime, float)>();

	private bool _isAutoTesting;

	private string _validationState;

	private string _sessionValue;

	private Action _callback;

	public bool IsAutoTesting
	{
		get
		{
			return _isAutoTesting;
		}
		set
		{
			SetProperty(ref _isAutoTesting, value, "IsAutoTesting", null, Array.Empty<string>());
		}
	}

	public int CoreIndex { get; set; }

	public int? CcdIndex { get; set; }

	public int? CoreWithinCcd { get; set; }

	public int? SmuCoreSelector { get; set; }

	public int Minimum { get; set; }

	public int Maximum { get; set; }

	public int Step { get; set; } = 1;


	public int Midpoint => Minimum + (int)(((long)Maximum - (long)Minimum) / (2L * Math.Max(1L, Step))) * Math.Max(1, Step);

	public string SessionValue
	{
		get
		{
			return _sessionValue;
		}
		set
		{
			SetProperty(ref _sessionValue, value, "SessionValue", null, new string[1] { "SessionDisplay" });
		}
	}

	public string ValidationState
	{
		get
		{
			return _validationState;
		}
		set
		{
			SetProperty(ref _validationState, value, "ValidationState", null, Array.Empty<string>());
		}
	}

	public string CoreLabel => $"Core {CoreIndex}";

	public bool ShowCcd { get; set; }

	public string CcdLabel => $"CCD {CcdIndex}";

	public string EditorCoreLabel => $"Core {(ShowCcd ? CoreWithinCcd : new int?(CoreIndex))}";

	public Brush CcdBrush => CcdIndex switch
	{
		1 => VisualUtils.greenColor, 
		0 => VisualUtils.yellowColor, 
		_ => VisualUtils.grayTextColor, 
	};

	public string TopologyLabel
	{
		get
		{
			int? ccdIndex = CcdIndex;
			object obj;
			if (ccdIndex.HasValue)
			{
				obj = ccdIndex.GetValueOrDefault().ToString();
				if (obj != null)
				{
					goto IL_0032;
				}
			}
			obj = "—";
			goto IL_0032;
			IL_0064:
			object obj2;
			return "CCD " + (string)obj + " · Core " + (string)obj2;
			IL_0032:
			ccdIndex = CoreWithinCcd;
			if (ccdIndex.HasValue)
			{
				obj2 = ccdIndex.GetValueOrDefault().ToString();
				if (obj2 != null)
				{
					goto IL_0064;
				}
			}
			obj2 = "—";
			goto IL_0064;
		}
	}

	public int? AutoAppliedCo
	{
		get
		{
			return _autoAppliedCo;
		}
		internal set
		{
			SetProperty(ref _autoAppliedCo, value, "AutoAppliedCo", null, new string[1] { "AutoAppliedCoText" });
		}
	}

	public string AutoAppliedCoText
	{
		get
		{
			int? autoAppliedCo = AutoAppliedCo;
			object obj;
			if (autoAppliedCo.HasValue)
			{
				obj = autoAppliedCo.GetValueOrDefault().ToString();
				if (obj != null)
				{
					goto IL_002c;
				}
			}
			obj = "—";
			goto IL_002c;
			IL_002c:
			return (string)obj;
		}
	}

	public string AutoTemperature
	{
		get
		{
			return _autoTemperature;
		}
		private set
		{
			SetProperty(ref _autoTemperature, value, "AutoTemperature", null, Array.Empty<string>());
		}
	}

	public string MonitorTemperature
	{
		get
		{
			return _monitorTemperature;
		}
		internal set
		{
			SetProperty(ref _monitorTemperature, value, "MonitorTemperature", null, Array.Empty<string>());
		}
	}

	public string MonitorEffectiveClock
	{
		get
		{
			return _monitorEffectiveClock;
		}
		internal set
		{
			SetProperty(ref _monitorEffectiveClock, value, "MonitorEffectiveClock", null, Array.Empty<string>());
		}
	}

	public string MonitorCoreClock
	{
		get
		{
			return _monitorCoreClock;
		}
		internal set
		{
			SetProperty(ref _monitorCoreClock, value, "MonitorCoreClock", null, Array.Empty<string>());
		}
	}

	public string AutoEffectiveClock
	{
		get
		{
			return _autoEffectiveClock;
		}
		private set
		{
			SetProperty(ref _autoEffectiveClock, value, "AutoEffectiveClock", null, Array.Empty<string>());
		}
	}

	public string AutoCoreClock
	{
		get
		{
			return _autoCoreClock;
		}
		private set
		{
			SetProperty(ref _autoCoreClock, value, "AutoCoreClock", null, Array.Empty<string>());
		}
	}

	public string AutoStatus
	{
		get
		{
			return _autoStatus;
		}
		internal set
		{
			SetProperty(ref _autoStatus, value, "AutoStatus", null, Array.Empty<string>());
		}
	}

	public string FirmwareValue => LocalizationService.GetString("AmdPboProductUnknown");

	public string FirmwareReason => LocalizationService.GetString("AmdPboFirmwareUnknownReason");

	public string FirmwareDisplay => string.Format(LocalizationService.GetString("AmdPboProductCoreFirmware"), FirmwareValue);

	public string SessionDisplay => string.Format(LocalizationService.GetString("AmdPboProductCoreSession"), SessionValue);

	public bool SelectorQualified => SmuCoreSelector.HasValue;

	public int? EditorValue
	{
		get
		{
			return _editorValue;
		}
		set
		{
			SetProperty(ref _editorValue, value, "EditorValue", RunAction2, Array.Empty<string>());
		}
	}

	internal Action GetAction()
	{
		return _callback;
	}

	internal void SetAction(Action callback)
	{
		_callback = callback;
	}

	internal void ResetState()
	{
		_queue.Clear();
		_queue2.Clear();
		string text2 = (AutoCoreClock = "—");
		string autoTemperature = (AutoEffectiveClock = text2);
		AutoTemperature = autoTemperature;
		AutoAppliedCo = null;
		IsAutoTesting = false;
		AutoStatus = "—";
	}

	internal void ApplyDateTime(DateTime timestamp, float? amount, float? amount2, float? amount3)
	{
		AutoTemperature = FormatText(_queue, timestamp, amount, "0.0", "°");
		AutoEffectiveClock = FormatText(_queue2, timestamp, amount2.HasValue ? new float?(amount2.Value / 1000f) : null, "0.00", " GHz");
		object autoCoreClock;
		if (amount3.HasValue)
		{
			float valueOrDefault = amount3.GetValueOrDefault();
			if (valueOrDefault > 0f && !(valueOrDefault >= 10000f))
			{
				autoCoreClock = (amount3.Value / 1000f).ToString("0.00") + " GHz";
				goto IL_00ac;
			}
		}
		autoCoreClock = "—";
		goto IL_00ac;
		IL_00ac:
		AutoCoreClock = (string)autoCoreClock;
	}

	private static string FormatText(Queue<(DateTime, float)> queue, DateTime timestamp, float? amount2, string text3, string text4)
	{
		if (amount2.HasValue && !float.IsNaN(amount2.Value) && !float.IsInfinity(amount2.Value) && amount2.Value > 0f)
		{
			queue.Enqueue((timestamp, amount2.Value));
		}
		while (queue.Count > 0 && timestamp - queue.Peek().Item1 >= TimeSpan.FromSeconds(10.0))
		{
			queue.Dequeue();
		}
		if (amount2.HasValue && !(amount2.Value <= 0f) && !float.IsNaN(amount2.Value) && !float.IsInfinity(amount2.Value))
		{
			return amount2.Value.ToString(text3) + text4 + " (" + queue.Max(((DateTime, float) valueTuple3) => valueTuple3.Item2).ToString(text3) + text4 + ")";
		}
		return "—";
	}

	private void RunAction2()
	{
		GetAction()?.Invoke();
	}
}
