using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace BoosterX.Core;

internal sealed class KeysModel : Collection<ParentModel>
{
	private static readonly IEqualityComparer<string> _equalityComparer = StringComparer.Ordinal;

	private Dictionary<string, ParentModel> _keys;

	public ParentModel this[string key]
	{
		get
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			if (_keys == null)
			{
				throw new KeyNotFoundException();
			}
			return _keys[key];
		}
	}

	public ICollection<string> Keys
	{
		get
		{
			RunAction2();
			return _keys.Keys;
		}
	}

	public ICollection<ParentModel> Values
	{
		get
		{
			RunAction2();
			return _keys.Values;
		}
	}

	public KeysModel()
		: base((IList<ParentModel>)new List<ParentModel>())
	{
	}

	private void RunAction(string value, ParentModel parentModel)
	{
		RunAction2();
		_keys[value] = parentModel;
	}

	protected void ApplyParentModel(ParentModel parentModel, string text)
	{
		if (!IsValidParentModel(parentModel))
		{
			throw new ArgumentException("The specified item does not exist in this KeyedCollection.");
		}
		string text2 = FormatText(parentModel);
		if (!_equalityComparer.Equals(text2, text))
		{
			if (text != null)
			{
				RunAction(text, parentModel);
			}
			if (text2 != null)
			{
				RemoveEntry(text2);
			}
		}
	}

	protected override void ClearItems()
	{
		base.ClearItems();
		_keys?.Clear();
	}

	public bool CreateBoolean(string value)
	{
		if (value == null)
		{
			throw new ArgumentNullException("value");
		}
		if (_keys != null)
		{
			return _keys.ContainsKey(value);
		}
		return false;
	}

	private bool IsValidParentModel(ParentModel parentModel)
	{
		if (_keys == null)
		{
			return false;
		}
		string key = FormatText(parentModel);
		ParentModel value;
		return _keys.TryGetValue(key, out value);
	}

	private void RunAction2()
	{
		if (_keys == null)
		{
			_keys = new Dictionary<string, ParentModel>(_equalityComparer);
		}
	}

	private string FormatText(ParentModel parentModel)
	{
		return ((NameModel4)parentModel).Name;
	}

	protected override void InsertItem(int value, ParentModel parentModel)
	{
		RunAction(FormatText(parentModel), parentModel);
		base.InsertItem(value, parentModel);
	}

	public bool Validate(string value)
	{
		if (value == null)
		{
			throw new ArgumentNullException("value");
		}
		if (_keys != null)
		{
			if (_keys.TryGetValue(value, out var value2))
			{
				return Remove(value2);
			}
			return false;
		}
		return false;
	}

	protected override void RemoveItem(int value)
	{
		string value2 = FormatText(base.Items[value]);
		RemoveEntry(value2);
		base.RemoveItem(value);
	}

	private void RemoveEntry(string value)
	{
		_keys?.Remove(value);
	}

	protected override void SetItem(int value, ParentModel parentModel)
	{
		string text = FormatText(parentModel);
		string text2 = FormatText(base.Items[value]);
		if (_equalityComparer.Equals(text2, text))
		{
			if (_keys != null)
			{
				_keys[text] = parentModel;
			}
		}
		else
		{
			RunAction(text, parentModel);
			if (text2 != null)
			{
				RemoveEntry(text2);
			}
		}
		base.SetItem(value, parentModel);
	}

	public bool TryGetValue(string value, out ParentModel parentModel)
	{
		if (_keys == null)
		{
			parentModel = null;
			return false;
		}
		return _keys.TryGetValue(value, out parentModel);
	}

	public int CalculateValue(ParentModel parentModel)
	{
		return ((List<ParentModel>)base.Items).CalculateValue2(parentModel);
	}

	public bool IsValidKeysModel(KeysModel keysModel)
	{
		if (this == keysModel)
		{
			return true;
		}
		Dictionary<string, ParentModel> keys = _keys;
		Dictionary<string, ParentModel> keys2 = keysModel._keys;
		if (keys == null && keys2 == null)
		{
			return true;
		}
		if (keys == null)
		{
			return keys2.Count == 0;
		}
		if (keys2 == null)
		{
			return keys.Count == 0;
		}
		if (keys.Count != keys2.Count)
		{
			return false;
		}
		foreach (KeyValuePair<string, ParentModel> item in keys)
		{
			if (keys2.TryGetValue(item.Key, out var value))
			{
				NameModel4 nameModel = (NameModel4)item.Value;
				NameModel4 nameModel2 = (NameModel4)value;
				if (nameModel.Value != null)
				{
					if (!nameModel.Value.IsValidParentModel(nameModel2.Value))
					{
						return false;
					}
					continue;
				}
				return nameModel2.Value == null;
			}
			return false;
		}
		return true;
	}
}
