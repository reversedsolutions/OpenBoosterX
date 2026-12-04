using System;

namespace BoosterX.Core;

internal sealed class TimeSpanManager
{
	private bool _flag;

	private bool _flag2;

	private int _workingSetKib = 256;

	internal static readonly TimeSpan _duration = TimeSpan.FromSeconds(2.0);

	private TimeSpan _timeSpan = TimeSpan.FromMinutes(1.0);

	private TimeSpan _timeSpan2 = TimeSpan.FromMilliseconds(500.0);

	private TimeSpan _timeSpan3 = TimeSpan.FromSeconds(5.0);

	private float? _nullable;

	private float? _nullable2;

	private IntegerMode _integerMode = IntegerMode.Mixed;

	private string _text;

	private CoreController31 _coreController31;

	private string _text2;

	private TimeSpan? _timeout;

	private int _seed = 1511502785;

	private TimeSpan _timeSpan4 = TimeSpan.FromMilliseconds(40.0);

	private TimeSpan _timeSpan5 = TimeSpan.FromMilliseconds(20.0);

	private TimeSpan _timeSpan6 = TimeSpan.FromMilliseconds(40.0);

	private TimeSpan _timeSpan7 = _duration;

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

	public int GetWorkingSetKib()
	{
		return _workingSetKib;
	}

	public void SetNumber(int value)
	{
		_workingSetKib = value;
	}

	public TimeSpan GetTimeSpan()
	{
		return _timeSpan;
	}

	public void SetTimeSpan(TimeSpan timeout)
	{
		_timeSpan = timeout;
	}

	public TimeSpan GetTimeSpan2()
	{
		return _timeSpan2;
	}

	public void SetTimeSpan2(TimeSpan timeout)
	{
		_timeSpan2 = timeout;
	}

	public TimeSpan GetTimeSpan3()
	{
		return _timeSpan3;
	}

	public void SetTimeSpan3(TimeSpan timeout)
	{
		_timeSpan3 = timeout;
	}

	public float? GetNullable()
	{
		return _nullable;
	}

	public void SetSingle(float? value)
	{
		_nullable = value;
	}

	public float? GetNullable2()
	{
		return _nullable2;
	}

	public void SetSingle2(float? value)
	{
		_nullable2 = value;
	}

	public IntegerMode GetIntegerMode()
	{
		return _integerMode;
	}

	public void SetIntegerMode(IntegerMode integerMode)
	{
		_integerMode = integerMode;
	}

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}

	internal CoreController31 GetCoreController31()
	{
		return _coreController31;
	}

	internal void SetCoreController31(CoreController31 coreController31)
	{
		_coreController31 = coreController31;
	}

	internal string GetText2()
	{
		return _text2;
	}

	internal void SetTextString(string value)
	{
		_text2 = value;
	}

	internal TimeSpan? GetNullable3()
	{
		return _timeout;
	}

	internal void SetTimeSpan4(TimeSpan? timeout)
	{
		_timeout = timeout;
	}

	public int GetSeed()
	{
		return _seed;
	}

	public void SetNumberInt32(int value)
	{
		_seed = value;
	}

	public TimeSpan GetTimeSpan4()
	{
		return _timeSpan4;
	}

	public void SetTimeSpan5(TimeSpan timeout)
	{
		_timeSpan4 = timeout;
	}

	public TimeSpan GetTimeSpan5()
	{
		return _timeSpan5;
	}

	public void SetTimeSpan6(TimeSpan timeout)
	{
		_timeSpan5 = timeout;
	}

	public TimeSpan GetTimeSpan6()
	{
		return _timeSpan6;
	}

	public void SetTimeSpan7(TimeSpan timeout)
	{
		_timeSpan6 = timeout;
	}

	public TimeSpan GetTimeSpan7()
	{
		return _timeSpan7;
	}

	public void SetTimeSpan8(TimeSpan timeout)
	{
		_timeSpan7 = timeout;
	}
}
