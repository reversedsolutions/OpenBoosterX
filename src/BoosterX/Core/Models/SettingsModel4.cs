using System.Collections.Generic;

namespace BoosterX.Core;

public sealed class SettingsModel4
{
	private string _text = string.Empty;

	public List<KeyModel18> Settings { get; set; } = new List<KeyModel18>();


	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}
}
