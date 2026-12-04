using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class VersionModel15
{
	private static readonly VersionModel15 _versionModel15 = new VersionModel15();

	private int _number = 128;

	private int _number2 = 16;

	private int _number3;

	private bool _flag = true;

	private float _single = 5f;

	private bool _flag2 = true;

	private int _number4 = 1;

	private bool _flag3;

	private bool _flag4;

	private Func<string> _selector;

	private string _text;

	private IReadOnlyList<int> _items = Array.Empty<int>();

	private bool _flag5;

	private TimeSpan _timeSpan = TimeSpan.FromHours(4.0);

	private DateTime? _timestamp;

	private Func<DateTime> _func2 = () => DateTime.UtcNow;

	public string Version { get; set; } = "autoco-session-1";


	internal static VersionModel15 GetInstance()
	{
		return _versionModel15;
	}

	public int GetNumber()
	{
		return _number;
	}

	public void SetNumber(int value)
	{
		_number = value;
	}

	public int GetNumber2()
	{
		return _number2;
	}

	public void SetNumberInt32(int value)
	{
		_number2 = value;
	}

	public int GetNumber3()
	{
		return _number3;
	}

	public void SetNumber2(int value)
	{
		_number3 = value;
	}

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	public float GetSingle()
	{
		return _single;
	}

	public void SetAmount(float value)
	{
		_single = value;
	}

	public bool GetFlag2()
	{
		return _flag2;
	}

	public void SetFlagBoolean(bool enabled)
	{
		_flag2 = enabled;
	}

	public int GetNumber4()
	{
		return _number4;
	}

	public void SetNumber3(int value)
	{
		_number4 = value;
	}

	public bool GetFlag3()
	{
		return _flag3;
	}

	public void SetFlag2(bool enabled)
	{
		_flag3 = enabled;
	}

	public bool GetFlag4()
	{
		return _flag4;
	}

	public void SetFlag3(bool enabled)
	{
		_flag4 = enabled;
	}

	internal Func<string> GetFunc()
	{
		return _selector;
	}

	internal void SetString(Func<string> selector)
	{
		_selector = selector;
	}

	internal string GetText()
	{
		return _text;
	}

	internal void SetText(string value)
	{
		_text = value;
	}

	internal IReadOnlyList<int> GetReadOnlyList()
	{
		return _items;
	}

	internal void SetInt32(IReadOnlyList<int> items)
	{
		_items = items;
	}

	internal bool GetFlag5()
	{
		return _flag5;
	}

	internal void SetFlag4(bool enabled)
	{
		_flag5 = enabled;
	}

	internal TimeSpan GetTimeSpan()
	{
		return _timeSpan;
	}

	internal void SetTimeSpan(TimeSpan timeout)
	{
		_timeSpan = timeout;
	}

	internal DateTime? GetNullable()
	{
		return _timestamp;
	}

	internal void SetDateTime(DateTime? timestamp)
	{
		_timestamp = timestamp;
	}

	internal Func<DateTime> GetFunc2()
	{
		return _func2;
	}

	internal void SetDateTime2(Func<DateTime> selector)
	{
		_func2 = selector;
	}

	internal void RunAction()
	{
		if (string.IsNullOrWhiteSpace(Version) || GetNumber() < 1 || GetNumber2() < 1 || GetNumber3() < 0 || GetNumber4() < 1 || GetSingle() < 0f || GetTimeSpan() <= TimeSpan.Zero || GetTimeSpan() > AlgorithmVersionModel._duration)
		{
			throw new ArgumentOutOfRangeException("AmdAutoCoSessionPolicy");
		}
	}
}
