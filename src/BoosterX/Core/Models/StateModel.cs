namespace BoosterX.Core;

internal sealed class StateModel
{
	private string _text;

	public string State { get; set; }

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}
}
