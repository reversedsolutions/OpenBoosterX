namespace BoosterX.Core;

internal sealed class StableIdModelManagerEntry
{
	private StableIdModelManager _stableIdModelManager;

	private bool _flag;

	public StableIdModelManager GetStableIdModelManager()
	{
		return _stableIdModelManager;
	}

	public void SetStableIdModelManager(StableIdModelManager stableIdModelManager)
	{
		_stableIdModelManager = stableIdModelManager;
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
