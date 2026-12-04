namespace BoosterX.Core;

internal sealed class CanResumeModel
{
	private string _text;

	public bool CanResume { get; set; }

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}
}
