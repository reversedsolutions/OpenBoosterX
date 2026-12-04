using System.IO;
using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class BoosterXException2 : IOException
{
	private readonly CurrentMode _currentMode;

	private readonly string _text;

	internal BoosterXException2(string value, CurrentMode currentMode, string text2)
		: base(string.Format("AMD tuning document '{0}' was rejected ({1}: {2}); the original file is preserved.", value, currentMode, text2 ?? "unknown"))
	{
		_currentMode = currentMode;
		_text = text2;
	}

	internal CurrentMode GetCurrentMode()
	{
		return _currentMode;
	}

	internal string GetText()
	{
		return _text;
	}
}
