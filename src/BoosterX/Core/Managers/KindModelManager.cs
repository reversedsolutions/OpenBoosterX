using System;

namespace BoosterX.Core;

internal sealed class KindModelManager
{
	private bool _flag;

	private KindModel5 _kindModel5 = new KindModel5();

	private TimeSpan _timeSpan = TimeSpan.FromSeconds(15.0);

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	public KindModel5 GetKindModel5()
	{
		return _kindModel5;
	}

	public void SetKindModel5(KindModel5 kindModel5)
	{
		_kindModel5 = kindModel5;
	}

	public TimeSpan GetTimeSpan()
	{
		return _timeSpan;
	}

	public void SetTimeSpan(TimeSpan timeout)
	{
		_timeSpan = timeout;
	}
}
