namespace BoosterX.Core;

internal sealed class ReasonModel9
{
	private bool _flag;

	private ReasonKind3 _reasonKind3;

	private bool _flag2;

	private bool _flag3;

	public string Reason { get; set; }

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	public ReasonKind3 GetReasonKind3()
	{
		return _reasonKind3;
	}

	public void SetReasonKind3(ReasonKind3 reasonKind3)
	{
		_reasonKind3 = reasonKind3;
	}

	public bool GetFlag2()
	{
		return _flag2;
	}

	public void SetFlagBoolean(bool enabled)
	{
		_flag2 = enabled;
	}

	public bool GetFlag3()
	{
		return _flag3;
	}

	public void SetFlag2(bool enabled)
	{
		_flag3 = enabled;
	}

	internal bool Validate()
	{
		return false;
	}
}
