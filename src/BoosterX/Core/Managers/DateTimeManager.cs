using System;

namespace BoosterX.Core;

internal sealed class DateTimeManager
{
	private string _text;

	private bool _flag;

	private bool _flag2;

	private bool _flag3;

	private DateTime? _timestamp;

	private DateTime? _nullable2;

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	public bool GetFlag2()
	{
		return _flag2;
	}

	public void SetFlagBoolean(bool enabled)
	{
		_flag2 = enabled;
	}

	public bool GetFlag3()
	{
		return _flag3;
	}

	public void SetFlag2(bool enabled)
	{
		_flag3 = enabled;
	}

	public DateTime? GetNullable()
	{
		return _timestamp;
	}

	public void SetDateTime(DateTime? timestamp)
	{
		_timestamp = timestamp;
	}

	public DateTime? GetNullable2()
	{
		return _nullable2;
	}

	public void SetDateTime2(DateTime? timestamp)
	{
		_nullable2 = timestamp;
	}

	internal bool Matches()
	{
		if (!string.IsNullOrWhiteSpace(GetText()))
		{
			return !string.Equals(GetText(), "unknown", StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	internal bool Validate()
	{
		if (Matches() && !GetFlag2())
		{
			return GetFlag3();
		}
		return true;
	}
}
