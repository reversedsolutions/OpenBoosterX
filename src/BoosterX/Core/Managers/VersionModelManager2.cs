namespace BoosterX.Core;

internal sealed class VersionModelManager2
{
	private bool _flag;

	private bool _flag2;

	private string _text;

	private VersionModel15 _versionModel15 = VersionModel15.GetInstance();

	private BootIdentityModel2 _bootIdentityModel2;

	private bool _flag3;

	private CSummitCPUModeManager _cSummitCPUModeManager;

	private AmdAutoCoOption _amdAutoCoOption;

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	public bool GetFlag2()
	{
		return _flag2;
	}

	public void SetFlagBoolean(bool enabled)
	{
		_flag2 = enabled;
	}

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}

	public VersionModel15 GetVersionModel15()
	{
		return _versionModel15;
	}

	public void SetVersionModel15(VersionModel15 versionModel15)
	{
		_versionModel15 = versionModel15;
	}

	public BootIdentityModel2 GetBootIdentityModel2()
	{
		return _bootIdentityModel2;
	}

	public void SetBootIdentityModel2(BootIdentityModel2 bootIdentityModel2)
	{
		_bootIdentityModel2 = bootIdentityModel2;
	}

	public bool GetFlag3()
	{
		return _flag3;
	}

	public void SetFlag2(bool enabled)
	{
		_flag3 = enabled;
	}

	public CSummitCPUModeManager GetCSummitCPUModeManager()
	{
		return _cSummitCPUModeManager;
	}

	public void SetCSummitCPUModeManager(CSummitCPUModeManager cSummitCPUModeManager)
	{
		_cSummitCPUModeManager = cSummitCPUModeManager;
	}

	public AmdAutoCoOption GetAmdAutoCoOption()
	{
		return _amdAutoCoOption;
	}

	public void SetAmdAutoCoOption(AmdAutoCoOption amdAutoCoOption)
	{
		_amdAutoCoOption = amdAutoCoOption;
	}
}
