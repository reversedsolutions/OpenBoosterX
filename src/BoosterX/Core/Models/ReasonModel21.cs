namespace BoosterX.Core;

internal sealed class ReasonModel21
{
	private CSummitCPUMode _cSummitCPUMode;

	private RsmuG1Mode _rsmuG1Mode;

	private bool _flag;

	private bool _flag2;

	private int? _nullable;

	private int? _nullable2;

	private int? _nullable3;

	private int? _nullable4;

	private bool _flag3;

	internal static readonly ReasonModel21 _reasonModel21;

	public string Reason { get; set; }

	static ReasonModel21()
	{
		ReasonModel21 reasonModel = new ReasonModel21();
		reasonModel.SetCSummitCPUMode(CSummitCPUMode.Unknown);
		reasonModel.SetRsmuG1Mode(RsmuG1Mode.Unknown);
		reasonModel.Reason = "CpuIdNotResolved";
		_reasonModel21 = reasonModel;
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

	public bool GetFlag2()
	{
		return _flag2;
	}

	public void SetFlagBoolean(bool enabled)
	{
		_flag2 = enabled;
	}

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

	public int? GetNullable4()
	{
		return _nullable4;
	}

	public void SetInt324(int? value)
	{
		_nullable4 = value;
	}

	public bool GetFlag3()
	{
		return _flag3;
	}

	public void SetFlag2(bool enabled)
	{
		_flag3 = enabled;
	}
}
