namespace BoosterX.Core;

internal sealed class NameModel17
{
	private readonly string _text;

	private readonly string _text2;

	public string Name { get; }

	public NameModel17(string value, string text, string text2)
	{
		Name = value;
		_text = text;
		_text2 = text2;
	}

	public string GetText()
	{
		return _text;
	}

	public string GetText2()
	{
		return _text2;
	}
}
