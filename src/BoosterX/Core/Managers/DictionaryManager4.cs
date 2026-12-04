using System.Collections.Generic;
using System.Linq;

namespace BoosterX.Core;

internal sealed class DictionaryManager4
{
	private CustomKeyedCollection _customKeyedCollection = new CustomKeyedCollection();

	private Dictionary<ItemsModel, MinimumModel4> _cache = new Dictionary<ItemsModel, MinimumModel4>();

	private ItemsModel _itemsModel;

	public MinimumModel4 ResolveMinimumModel4(TitleModel5 titleModel5)
	{
		_customKeyedCollection = new CustomKeyedCollection();
		_itemsModel = ResolveItemsModel(null, titleModel5);
		_cache = new Dictionary<ItemsModel, MinimumModel4>();
		return ResolveMinimumModel4ItemsModel(_itemsModel);
	}

	public ItemsModel ResolveItemsModel(ItemsModel itemsModel, TitleModel5 titleModel5)
	{
		string key;
		if (itemsModel != null)
		{
			if (itemsModel.GetReadOnlyCollection().Contains(titleModel5))
			{
				return itemsModel;
			}
			key = ItemsModel.FormatText(itemsModel.GetReadOnlyCollection().Union(new TitleModel5[1] { titleModel5 }));
		}
		else
		{
			key = ItemsModel.FormatText(new TitleModel5[1] { titleModel5 });
		}
		if (_customKeyedCollection.Contains(key))
		{
			return _customKeyedCollection[key];
		}
		ItemsModel itemsModel2 = ((itemsModel != null) ? itemsModel.CreateItemsModel(titleModel5) : new ItemsModel(titleModel5));
		_customKeyedCollection.Add(itemsModel2);
		CleanupResources(titleModel5.GetDictionary(), itemsModel2.GetDictionary());
		CleanupResources(titleModel5.GetDictionary2(), itemsModel2.GetDictionary2());
		if (titleModel5.Items != null)
		{
			for (int i = 0; i < titleModel5.Items.Count; i++)
			{
				AddEntry(itemsModel2, i, titleModel5.Items[i]);
			}
		}
		if (titleModel5.GetTitleModel5() != null)
		{
			ApplyItemsModel2(itemsModel2, titleModel5.GetTitleModel5());
		}
		if (titleModel5.GetTitleModel52() != null)
		{
			ApplyItemsModel(itemsModel2, titleModel5.GetTitleModel52());
		}
		if (titleModel5.GetList2() != null)
		{
			foreach (TitleModel5 item in titleModel5.GetList2())
			{
				itemsModel2 = ResolveItemsModel(itemsModel2, item);
			}
		}
		return itemsModel2;
	}

	public void CleanupResources(IDictionary<string, TitleModel5> map, IDictionary<string, ItemsModel> map2)
	{
		if (map == null)
		{
			return;
		}
		foreach (KeyValuePair<string, TitleModel5> item in map)
		{
			ApplyDictionary(map2, item.Key, item.Value);
		}
	}

	public void ApplyDictionary(IDictionary<string, ItemsModel> map, string text, TitleModel5 titleModel5)
	{
		map.TryGetValue(text, out var value);
		map[text] = ResolveItemsModel(value, titleModel5);
	}

	public void AddEntry(ItemsModel itemsModel, int count, TitleModel5 titleModel5)
	{
		ItemsModel itemsModel2 = ((itemsModel.Items.Count > count) ? itemsModel.Items[count] : null);
		ItemsModel itemsModel3 = ResolveItemsModel(itemsModel2, titleModel5);
		if (itemsModel.Items.Count <= count)
		{
			itemsModel.Items.Add(itemsModel3);
		}
		else
		{
			itemsModel.Items[count] = itemsModel3;
		}
	}

	public void ApplyItemsModel(ItemsModel itemsModel, TitleModel5 titleModel5)
	{
		itemsModel.SetItemsModel(ResolveItemsModel(itemsModel.GetItemsModel(), titleModel5));
	}

	public void ApplyItemsModel2(ItemsModel itemsModel, TitleModel5 titleModel5)
	{
		itemsModel.SetItemsModel2(ResolveItemsModel(itemsModel.GetItemsModel2(), titleModel5));
	}

	private MinimumModel4 ResolveMinimumModel4ItemsModel(ItemsModel itemsModel)
	{
		if (_cache.TryGetValue(itemsModel, out var value))
		{
			return value;
		}
		value = MinimumModel4.Create(itemsModel.GetReadOnlyCollection());
		_cache[itemsModel] = value;
		foreach (KeyValuePair<string, ItemsModel> item in itemsModel.GetDictionary())
		{
			if (value.GetDictionary() == null)
			{
				value.SetDictionary(new Dictionary<string, MinimumModel4>());
			}
			value.GetDictionary()[item.Key] = ResolveMinimumModel4ItemsModel(item.Value);
		}
		foreach (KeyValuePair<string, ItemsModel> item2 in itemsModel.GetDictionary2())
		{
			if (value.GetDictionary2() == null)
			{
				value.SetDictionary2(new Dictionary<string, MinimumModel4>());
			}
			value.GetDictionary2()[item2.Key] = ResolveMinimumModel4ItemsModel(item2.Value);
		}
		foreach (ItemsModel item3 in itemsModel.Items)
		{
			if (value.Items == null)
			{
				value.Items = new List<MinimumModel4>();
			}
			value.Items.Add(ResolveMinimumModel4ItemsModel(item3));
		}
		if (itemsModel.GetItemsModel() != null)
		{
			value.SetMinimumModel4(ResolveMinimumModel4ItemsModel(itemsModel.GetItemsModel()));
		}
		if (itemsModel.GetItemsModel2() != null)
		{
			value.SetMinimumModel42(ResolveMinimumModel4ItemsModel(itemsModel.GetItemsModel2()));
		}
		return value;
	}
}
