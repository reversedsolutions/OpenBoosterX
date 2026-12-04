namespace BoosterX.Core;

internal sealed class TextModel2
{
	private readonly string _text;

	public string Text { get; }

	public TextModel2(string value, string text)
	{
		Text = value;
		_text = text;
	}

	public string GetText()
	{
		return _text;
	}
}
