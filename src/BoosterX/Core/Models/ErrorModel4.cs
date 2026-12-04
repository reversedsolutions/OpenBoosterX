using System.Collections.Generic;

namespace BoosterX.Core;

public sealed class ErrorModel4
{
	private readonly List<TitleModel10> _list = new List<TitleModel10>();

	private string _text = string.Empty;

	public string Error { get; set; } = string.Empty;


	public List<TitleModel10> GetList()
	{
		return _list;
	}

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}

	public bool Validate()
	{
		if (string.IsNullOrWhiteSpace(Error))
		{
			return GetList().Count > 0;
		}
		return false;
	}
}
