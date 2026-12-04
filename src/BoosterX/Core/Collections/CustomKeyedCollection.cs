using System.Collections.ObjectModel;

namespace BoosterX.Core;

internal sealed class CustomKeyedCollection : KeyedCollection<string, ItemsModel>
{
	protected override string GetKeyForItem(ItemsModel itemsModel)
	{
		return itemsModel.Id;
	}
}
