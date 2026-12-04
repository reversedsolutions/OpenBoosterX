namespace BoosterX.Core;

internal sealed class CoreItem3
{
	internal static readonly CoreItem3 _coreItem3;

	private bool _flag;

	public CoreItem3()
	{
		SetFlag(enabled: true);
	}

	static CoreItem3()
	{
		CoreItem3 coreItem = new CoreItem3();
		coreItem.SetFlag(enabled: false);
		_coreItem3 = coreItem;
	}

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}
}
