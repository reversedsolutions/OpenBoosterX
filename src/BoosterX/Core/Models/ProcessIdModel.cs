namespace BoosterX.Core;

internal sealed class ProcessIdModel
{
	private int _number;

	private string _text;

	private string _text2;

	private bool _flag;

	public int ProcessId { get; set; }

	public int GetNumber()
	{
		return _number;
	}

	public void SetNumber(int value)
	{
		_number = value;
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

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}
}
