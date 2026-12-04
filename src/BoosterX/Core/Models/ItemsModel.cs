using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace BoosterX.Core;

internal sealed class ItemsModel
{
	private readonly ReadOnlyCollection<TitleModel5> _readOnlyCollection;

	private readonly Dictionary<string, ItemsModel> _dictionary;

	private readonly Dictionary<string, ItemsModel> _dictionary2;

	private ItemsModel _itemsModel;

	private ItemsModel _itemsModel2;

	public string Id { get; }

	public List<ItemsModel> Items { get; }

	public ItemsModel(TitleModel5 titleModel5)
	{
		_readOnlyCollection = new ReadOnlyCollection<TitleModel5>(new TitleModel5[1] { titleModel5 });
		_dictionary = new Dictionary<string, ItemsModel>();
		_dictionary2 = new Dictionary<string, ItemsModel>();
		Items = new List<ItemsModel>();
		Id = FormatText(GetReadOnlyCollection());
	}

	private ItemsModel(ItemsModel itemsModel, TitleModel5 titleModel5)
	{
		_readOnlyCollection = new ReadOnlyCollection<TitleModel5>(itemsModel.GetReadOnlyCollection().Union(new TitleModel5[1] { titleModel5 }).ToList());
		_dictionary = new Dictionary<string, ItemsModel>(itemsModel.GetDictionary());
		_dictionary2 = new Dictionary<string, ItemsModel>(itemsModel.GetDictionary2());
		Items = new List<ItemsModel>(itemsModel.Items);
		SetItemsModel(itemsModel.GetItemsModel());
		SetItemsModel2(itemsModel.GetItemsModel2());
		Id = FormatText(GetReadOnlyCollection());
	}

	public ReadOnlyCollection<TitleModel5> GetReadOnlyCollection()
	{
		return _readOnlyCollection;
	}

	public Dictionary<string, ItemsModel> GetDictionary()
	{
		return _dictionary;
	}

	public Dictionary<string, ItemsModel> GetDictionary2()
	{
		return _dictionary2;
	}

	public ItemsModel GetItemsModel()
	{
		return _itemsModel;
	}

	public void SetItemsModel(ItemsModel itemsModel)
	{
		_itemsModel = itemsModel;
	}

	public ItemsModel GetItemsModel2()
	{
		return _itemsModel2;
	}

	public void SetItemsModel2(ItemsModel itemsModel)
	{
		_itemsModel2 = itemsModel;
	}

	public ItemsModel CreateItemsModel(TitleModel5 titleModel5)
	{
		return new ItemsModel(this, titleModel5);
	}

	public static string FormatText(IEnumerable<TitleModel5> items)
	{
		return string.Join("-", items.Select((TitleModel5 titleModel53) => titleModel53.GetText5()).OrderBy((string value4) => value4, StringComparer.Ordinal));
	}
}
