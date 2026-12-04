using System;

namespace BoosterX.Core;

internal sealed class LocalModeEntry
{
	private readonly LocalMode _localMode;

	private readonly string _text;

	private readonly long _number;

	private readonly DateTime _dateTime;

	internal LocalModeEntry(LocalMode localMode, string text, long count2, DateTime timestamp)
	{
		_localMode = localMode;
		_text = text;
		_number = count2;
		_dateTime = timestamp;
	}

	internal LocalMode GetLocalMode()
	{
		return _localMode;
	}

	internal string GetText()
	{
		return _text;
	}

	internal long GetNumber()
	{
		return _number;
	}

	internal DateTime GetDateTime()
	{
		return _dateTime;
	}
}
