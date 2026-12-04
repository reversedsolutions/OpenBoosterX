namespace BoosterX.Core;

public struct ExecutablePathRecord
{
	private string _text;

	private string _text2;

	public string ExecutablePath { get; set; }

	public readonly string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}

	public readonly string GetText2()
	{
		return _text2;
	}

	public void SetTextString(string value)
	{
		_text2 = value;
	}

	public bool Validate()
	{
		return !string.IsNullOrEmpty(GetText2());
	}
}
