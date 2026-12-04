namespace BoosterX.Core;

internal sealed class CSummitCPUModeManager4
{
	private int? _nullable;

	private int? _nullable2;

	private int? _nullable3;

	private CSummitCPUMode _cSummitCPUMode;

	private RsmuG1Mode _rsmuG1Mode;

	private MatisseMode _matisseMode;

	private Am4V2Mode _am4V2Mode;

	private int _number;

	private bool _flag;

	private int? _nullable4;

	private string _text;

	public int? GetNullable()
	{
		return _nullable;
	}

	public void SetInt32(int? value)
	{
		_nullable = value;
	}

	public int? GetNullable2()
	{
		return _nullable2;
	}

	public void SetInt322(int? value)
	{
		_nullable2 = value;
	}

	public int? GetNullable3()
	{
		return _nullable3;
	}

	public void SetInt323(int? value)
	{
		_nullable3 = value;
	}

	public CSummitCPUMode GetCSummitCPUMode()
	{
		return _cSummitCPUMode;
	}

	public void SetCSummitCPUMode(CSummitCPUMode cSummitCPUMode)
	{
		_cSummitCPUMode = cSummitCPUMode;
	}

	public RsmuG1Mode GetRsmuG1Mode()
	{
		return _rsmuG1Mode;
	}

	public void SetRsmuG1Mode(RsmuG1Mode rsmuG1Mode)
	{
		_rsmuG1Mode = rsmuG1Mode;
	}

	public MatisseMode GetMatisseMode()
	{
		return _matisseMode;
	}

	public void SetMatisseMode(MatisseMode matisseMode)
	{
		_matisseMode = matisseMode;
	}

	public Am4V2Mode GetAm4V2Mode()
	{
		return _am4V2Mode;
	}

	public void SetAm4V2Mode(Am4V2Mode am4V2Mode)
	{
		_am4V2Mode = am4V2Mode;
	}

	public int GetNumber()
	{
		return _number;
	}

	public void SetNumber(int value)
	{
		_number = value;
	}

	public bool Validate()
	{
		return GetCSummitCPUMode() != CSummitCPUMode.Unknown;
	}

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	public int? GetNullable4()
	{
		return _nullable4;
	}

	public void SetInt324(int? value)
	{
		_nullable4 = value;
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
