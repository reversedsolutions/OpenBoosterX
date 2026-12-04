using System.Collections.Generic;
using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class WindowsModeEntry
{
	private readonly string _text;

	private readonly string _text2;

	private readonly string _text3;

	private readonly IReadOnlyList<WindowsMode> _windowsModeArray;

	public WindowsModeEntry(string value, string text, string text2, params WindowsMode[] windowsModeArray)
	{
		_text = value;
		_text2 = text;
		_text3 = text2;
		_windowsModeArray = windowsModeArray;
	}

	public string GetText()
	{
		return _text;
	}

	public string GetText2()
	{
		return _text2;
	}

	public string GetText3()
	{
		return _text3;
	}

	public IReadOnlyList<WindowsMode> GetReadOnlyList()
	{
		return _windowsModeArray;
	}
}
