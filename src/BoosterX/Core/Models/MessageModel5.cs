namespace BoosterX.Core;

public sealed class MessageModel5
{
	private string _text;

	private CancelledMode _cancelledMode = CancelledMode.Unknown;

	private string _text2;

	public string Message { get; set; }

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}

	public CancelledMode GetCancelledMode()
	{
		return _cancelledMode;
	}

	public void SetCancelledMode(CancelledMode cancelledMode)
	{
		_cancelledMode = cancelledMode;
	}

	public string GetText2()
	{
		return _text2;
	}

	public void SetTextString(string value)
	{
		_text2 = value;
	}
}
