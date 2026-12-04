namespace BoosterX.Core;

internal readonly struct TotalRecord
{
	private readonly string _text;

	private readonly int _number;

	public int Total { get; }

	public TotalRecord(string value, int count, int count2)
	{
		_text = value;
		_number = count;
		Total = count2;
	}

	public string GetText()
	{
		return _text;
	}

	public int GetNumber()
	{
		return _number;
	}
}
