namespace BoosterX.Core;

internal sealed class ProcessIdModel2
{
	private string _text = string.Empty;

	private string _text2 = string.Empty;

	private int _number;

	private string _text3 = string.Empty;

	private int? _nullable;

	public int ProcessId { get; set; }

	public string State { get; set; } = string.Empty;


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

	public int GetNumber()
	{
		return _number;
	}

	public void SetNumber(int value)
	{
		_number = value;
	}

	public string GetText3()
	{
		return _text3;
	}

	public void SetText2(string value)
	{
		_text3 = value;
	}

	public int? GetNullable()
	{
		return _nullable;
	}

	public void SetNullable(int? value)
	{
		_nullable = value;
	}

	public string GetText4()
	{
		string text = (GetNullable().HasValue ? $"{GetText3()}:{GetNullable()}" : GetText3());
		if (!string.IsNullOrWhiteSpace(text))
		{
			return $"{GetText()} {GetText2()}:{GetNumber()} -> {text} {State}".Trim();
		}
		return $"{GetText()} {GetText2()}:{GetNumber()}";
	}
}
