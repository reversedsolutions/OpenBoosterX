using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class DisplayNameModel7
{
	private string _text = string.Empty;

	public string DisplayName { get; set; } = string.Empty;


	public RegistryMode Source { get; set; }

	public string Command { get; set; } = string.Empty;


	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}
}
