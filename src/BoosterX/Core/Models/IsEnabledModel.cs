using System;

namespace BoosterX.Core;

public sealed class IsEnabledModel : ObservableViewModelBase
{
	private bool _isEnabled;

	private int? _reportingMode;

	private string _monitorProcess = string.Empty;

	private string _debugger = string.Empty;

	private int? _timeoutSeconds;

	private string _dumpFolder = string.Empty;

	public bool IsEnabled
	{
		get
		{
			return _isEnabled;
		}
		set
		{
			SetProperty(ref _isEnabled, value, "IsEnabled", null, Array.Empty<string>());
		}
	}

	public int? ReportingMode
	{
		get
		{
			return _reportingMode;
		}
		set
		{
			SetProperty(ref _reportingMode, value, "ReportingMode", null, Array.Empty<string>());
		}
	}

	public string MonitorProcess
	{
		get
		{
			return _monitorProcess;
		}
		set
		{
			SetProperty(ref _monitorProcess, value ?? string.Empty, "MonitorProcess", null, Array.Empty<string>());
		}
	}

	public string Debugger
	{
		get
		{
			return _debugger;
		}
		set
		{
			SetProperty(ref _debugger, value ?? string.Empty, "Debugger", null, Array.Empty<string>());
		}
	}

	public int? TimeoutSeconds
	{
		get
		{
			return _timeoutSeconds;
		}
		set
		{
			SetProperty(ref _timeoutSeconds, value, "TimeoutSeconds", null, Array.Empty<string>());
		}
	}

	public string DumpFolder
	{
		get
		{
			return _dumpFolder;
		}
		set
		{
			SetProperty(ref _dumpFolder, value ?? string.Empty, "DumpFolder", null, Array.Empty<string>());
		}
	}

	public IsEnabledModel GetIsEnabledModel()
	{
		return new IsEnabledModel
		{
			IsEnabled = IsEnabled,
			ReportingMode = ReportingMode,
			MonitorProcess = MonitorProcess,
			Debugger = Debugger,
			TimeoutSeconds = TimeoutSeconds,
			DumpFolder = DumpFolder
		};
	}
}
