using System;

namespace BoosterX.Core;

internal sealed class FormatProviderHandler
{
	private readonly object _syncRoot;

	public FormatProviderHandler(object value)
	{
		_syncRoot = value;
	}

	public override string ToString()
	{
		return FormatText(null);
	}

	public string FormatText(IFormatProvider formatProvider)
	{
		object syncRoot = _syncRoot;
		string text;
		if (syncRoot != null)
		{
			text = syncRoot.ToString();
			if (text != null)
			{
				goto IL_001b;
			}
		}
		text = string.Empty;
		goto IL_001b;
		IL_001b:
		return text;
	}
}
