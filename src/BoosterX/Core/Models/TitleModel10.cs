using System.Collections.Generic;

namespace BoosterX.Core;

public sealed class TitleModel10
{
	private string _text = string.Empty;

	private string _text2 = string.Empty;

	public string Title { get; set; } = string.Empty;


	public bool IsSeparator { get; set; }

	public bool IsEnabled { get; set; } = true;


	public List<TitleModel10> Children { get; } = new List<TitleModel10>();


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
