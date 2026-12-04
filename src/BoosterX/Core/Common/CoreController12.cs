namespace BoosterX.Core;

internal sealed class CoreController12
{
	private bool _flag;

	private bool _flag2;

	private static readonly CoreController12 _coreController12 = new CoreController12();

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

	public static CoreController12 GetInstance()
	{
		return _coreController12;
	}
}
