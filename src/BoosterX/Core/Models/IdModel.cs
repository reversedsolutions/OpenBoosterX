namespace BoosterX.Core;

public sealed class IdModel
{
	private string _text = string.Empty;

	private string _text2 = string.Empty;

	public string Id { get; set; } = string.Empty;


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
}
