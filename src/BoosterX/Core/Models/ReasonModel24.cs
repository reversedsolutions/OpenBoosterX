namespace BoosterX.Core;

internal sealed class ReasonModel24
{
	private SameBootMode _sameBootMode;

	private SuspendResumeMode _suspendResumeMode;

	private string _text;

	private string _text2;

	private string _text3;

	private string _text4;

	private bool _flag;

	private bool _flag2;

	private bool _flag3;

	private bool _flag4;

	public string Reason { get; set; }

	public SameBootMode GetSameBootMode()
	{
		return _sameBootMode;
	}

	public void SetSameBootMode(SameBootMode sameBootMode)
	{
		_sameBootMode = sameBootMode;
	}

	public SuspendResumeMode GetSuspendResumeMode()
	{
		return _suspendResumeMode;
	}

	public void SetSuspendResumeMode(SuspendResumeMode suspendResumeMode)
	{
		_suspendResumeMode = suspendResumeMode;
	}

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}

	public string GetText2()
	{
		return _text2;
	}

	public void SetTextString(string value)
	{
		_text2 = value;
	}

	public string GetText3()
	{
		return _text3;
	}

	public void SetText2(string value)
	{
		_text3 = value;
	}

	public string GetText4()
	{
		return _text4;
	}

	public void SetText3(string value)
	{
		_text4 = value;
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

	public bool GetFlag3()
	{
		return _flag3;
	}

	public void SetFlag2(bool enabled)
	{
		_flag3 = enabled;
	}

	public bool GetFlag4()
	{
		return _flag4;
	}

	public void SetFlag3(bool enabled)
	{
		_flag4 = enabled;
	}

	public bool Validate()
	{
		return GetSameBootMode() == SameBootMode.NewBoot;
	}
}
