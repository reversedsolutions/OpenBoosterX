namespace BoosterX.Core;

internal sealed class CustomNameModel2 : NameModel16
{
	protected override void DeletePath(object value)
	{
		if (value is StableIdModelManagerEntry stableIdModelManagerEntry && stableIdModelManagerEntry.GetStableIdModelManager()?.GetStableIdModel() != null)
		{
			if (stableIdModelManagerEntry.GetFlag())
			{
				CryptoHelper5.WriteFile(stableIdModelManagerEntry.GetStableIdModelManager());
			}
			else
			{
				CryptoHelper5.DeletePath(stableIdModelManagerEntry.GetStableIdModelManager().GetStableIdModel().StableId);
			}
		}
	}
}
