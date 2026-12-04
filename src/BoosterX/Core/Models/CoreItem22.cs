using BoosterX.Modules.AppFeatures.Modules.ProcessX;

namespace BoosterX.Core;

internal sealed class CoreItem22
{
	private static readonly ReadOnlyCollectionHandler _readOnlyCollectionHandler = new ReadOnlyCollectionHandler();

	public void RunAction(string value)
	{
		if (!string.IsNullOrWhiteSpace(value))
		{
			_readOnlyCollectionHandler.RunAction(value);
		}
	}

	public void RunActionString(string value)
	{
		if (!string.IsNullOrWhiteSpace(value))
		{
			_readOnlyCollectionHandler.RunActionString(value);
		}
	}
}
