using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

namespace BoosterX.Core;

internal sealed class ExecutablePathModel2
{
	private VersionModel17 _versionModel17;

	private BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.CpuNameModel _cpuNameModel;

	private NormalizedCoreIndexModelManager _normalizedCoreIndexModelManager;

	private bool _flag;

	private string _text;

	public string ExecutablePath { get; set; }

	public VersionModel17 GetVersionModel17()
	{
		return _versionModel17;
	}

	public void SetVersionModel17(VersionModel17 versionModel17)
	{
		_versionModel17 = versionModel17;
	}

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

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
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
