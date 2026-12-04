using System;
using BoosterX.Core;

namespace BoosterX.UI;

public sealed class ExecutableNameModel : ObservableViewModelBase
{
	private string _executableName = string.Empty;

	private string _debugger = string.Empty;

	private ulong? _globalFlag;

	private DepEnableModel _mitigations = new DepEnableModel();

	private IsEnabledModel _silentExit;

	private CpuPriorityModel _perfOptions = new CpuPriorityModel();

	private bool _isFromWow6432Node;

	public string ExecutableName
	{
		get
		{
			return _executableName;
		}
		set
		{
			ref string executableName = ref _executableName;
			string text;
			if (value != null)
			{
				text = value.Trim();
				if (text != null)
				{
					goto IL_001c;
				}
			}
			text = string.Empty;
			goto IL_001c;
			IL_001c:
			SetProperty(ref executableName, text, "ExecutableName", null, Array.Empty<string>());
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

	public ulong? GlobalFlag
	{
		get
		{
			return _globalFlag;
		}
		set
		{
			SetProperty(ref _globalFlag, value, "GlobalFlag", null, Array.Empty<string>());
		}
	}

	public DepEnableModel Mitigations
	{
		get
		{
			return _mitigations;
		}
		set
		{
			SetProperty(ref _mitigations, value ?? new DepEnableModel(), "Mitigations", null, Array.Empty<string>());
		}
	}

	public IsEnabledModel SilentExit
	{
		get
		{
			return _silentExit;
		}
		set
		{
			SetProperty(ref _silentExit, value, "SilentExit", null, Array.Empty<string>());
		}
	}

	public CpuPriorityModel PerfOptions
	{
		get
		{
			return _perfOptions;
		}
		set
		{
			SetProperty(ref _perfOptions, value ?? new CpuPriorityModel(), "PerfOptions", null, Array.Empty<string>());
		}
	}

	public bool IsFromWow6432Node
	{
		get
		{
			return _isFromWow6432Node;
		}
		set
		{
			SetProperty(ref _isFromWow6432Node, value, "IsFromWow6432Node", null, Array.Empty<string>());
		}
	}

	public ExecutableNameModel GetExecutableNameModel()
	{
		ExecutableNameModel obj = new ExecutableNameModel
		{
			ExecutableName = ExecutableName,
			Debugger = Debugger,
			GlobalFlag = GlobalFlag
		};
		DepEnableModel mitigations = Mitigations;
		DepEnableModel depEnableModel;
		if (mitigations != null)
		{
			depEnableModel = mitigations.GetDepEnableModel();
			if (depEnableModel != null)
			{
				goto IL_0045;
			}
		}
		depEnableModel = new DepEnableModel();
		goto IL_0045;
		IL_007e:
		CpuPriorityModel cpuPriorityModel;
		obj.PerfOptions = (CpuPriorityModel)cpuPriorityModel;
		obj.IsFromWow6432Node = IsFromWow6432Node;
		return obj;
		IL_0045:
		obj.Mitigations = depEnableModel;
		obj.SilentExit = SilentExit?.GetIsEnabledModel();
		CpuPriorityModel perfOptions = PerfOptions;
		if (perfOptions != null)
		{
			cpuPriorityModel = perfOptions.CreateCpuPriorityModel();
			if (cpuPriorityModel != null)
			{
				goto IL_007e;
			}
		}
		cpuPriorityModel = new CpuPriorityModel();
		goto IL_007e;
	}

	public void ApplyExecutableNameModel(ExecutableNameModel executableNameModel)
	{
		if (executableNameModel == null)
		{
			return;
		}
		ExecutableName = executableNameModel.ExecutableName;
		Debugger = executableNameModel.Debugger;
		GlobalFlag = executableNameModel.GlobalFlag;
		DepEnableModel mitigations = executableNameModel.Mitigations;
		DepEnableModel depEnableModel;
		if (mitigations != null)
		{
			depEnableModel = mitigations.GetDepEnableModel();
			if (depEnableModel != null)
			{
				goto IL_0044;
			}
		}
		depEnableModel = new DepEnableModel();
		goto IL_0044;
		IL_0044:
		Mitigations = depEnableModel;
		SilentExit = executableNameModel.SilentExit?.GetIsEnabledModel();
		CpuPriorityModel perfOptions = executableNameModel.PerfOptions;
		CpuPriorityModel cpuPriorityModel;
		if (perfOptions != null)
		{
			cpuPriorityModel = perfOptions.CreateCpuPriorityModel();
			if (cpuPriorityModel != null)
			{
				goto IL_007d;
			}
		}
		cpuPriorityModel = new CpuPriorityModel();
		goto IL_007d;
		IL_007d:
		PerfOptions = cpuPriorityModel;
		IsFromWow6432Node = executableNameModel.IsFromWow6432Node;
	}

	public override string ToString()
	{
		return ExecutableName + " (Debugger=" + (string.IsNullOrWhiteSpace(Debugger) ? "None" : Debugger) + ")";
	}
}
