using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

namespace BoosterX.Core;

internal sealed class ExecutablePathModel4
{
	private BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.CpuNameModel _cpuNameModel;

	private NormalizedCoreIndexModelManager _normalizedCoreIndexModelManager;

	private DateTimeManager _dateTimeManager;

	private string _text;

	public string ExecutablePath { get; set; }

	public BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.CpuNameModel GetCpuNameModel()
	{
		return _cpuNameModel;
	}

	public void SetCpuNameModel(BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.CpuNameModel cpuNameModel)
	{
		_cpuNameModel = cpuNameModel;
	}

	public NormalizedCoreIndexModelManager GetNormalizedCoreIndexModelManager()
	{
		return _normalizedCoreIndexModelManager;
	}

	public void SetNormalizedCoreIndexModelManager(NormalizedCoreIndexModelManager input)
	{
		_normalizedCoreIndexModelManager = input;
	}

	public DateTimeManager GetDateTimeManager()
	{
		return _dateTimeManager;
	}

	public void SetDateTimeManager(DateTimeManager dateTimeManager)
	{
		_dateTimeManager = dateTimeManager;
	}

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}
}
