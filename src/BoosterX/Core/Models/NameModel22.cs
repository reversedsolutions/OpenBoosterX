namespace BoosterX.Core;

internal sealed class NameModel22
{
	private readonly string _text;

	public string Name { get; }

	internal NameModel22(string value, string text)
	{
		_text = value;
		Name = text;
	}

	internal string GetText()
	{
		return _text;
	}
}
