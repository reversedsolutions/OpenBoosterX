namespace BoosterX.Core;

internal sealed class SourceModel6
{
	private string _text;

	public string Source { get; set; }

	public string Value { get; set; }

	public string DisplayValue => Value ?? GetText();

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}
}
