using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class TypeKeyedCollection : KeyedCollection<string, DefaultValueModel>
{
	private readonly Type _targetType;

	private readonly List<DefaultValueModel> _list;

	public TypeKeyedCollection(Type type)
		: base((IEqualityComparer<string>)StringComparer.Ordinal)
	{
		ValidationUtils.ArgumentNotNull(type, "type");
		_targetType = type;
		_list = (List<DefaultValueModel>)base.Items;
	}

	protected override string GetKeyForItem(DefaultValueModel defaultValueModel)
	{
		return defaultValueModel.GetText();
	}

	public void AddEntry(DefaultValueModel defaultValueModel)
	{
		if (Contains(defaultValueModel.GetText()))
		{
			if (defaultValueModel.GetFlag())
			{
				return;
			}
			DefaultValueModel defaultValueModel2 = base[defaultValueModel.GetText()];
			bool flag = true;
			if (defaultValueModel2.GetFlag())
			{
				Remove(defaultValueModel2);
				flag = false;
			}
			else if (defaultValueModel.GetType() != null && defaultValueModel2.GetType() != null)
			{
				if (defaultValueModel.GetType().IsSubclassOf(defaultValueModel2.GetType()) || (defaultValueModel2.GetType().IsValidType2() && defaultValueModel.GetType().IsValidType13(defaultValueModel2.GetType())))
				{
					Remove(defaultValueModel2);
					flag = false;
				}
				if (defaultValueModel2.GetType().IsSubclassOf(defaultValueModel.GetType()) || (defaultValueModel.GetType().IsValidType2() && defaultValueModel2.GetType().IsValidType13(defaultValueModel.GetType())) || (_targetType.IsValidType13(defaultValueModel2.GetType()) && _targetType.IsValidType13(defaultValueModel.GetType())))
				{
					return;
				}
			}
			if (flag)
			{
				throw new PathModel3("A member with the name '{0}' already exists on '{1}'. Use the JsonPropertyAttribute to specify another name.".FormatTextString(CultureInfo.InvariantCulture, defaultValueModel.GetText(), _targetType));
			}
		}
		Add(defaultValueModel);
	}

	public DefaultValueModel ResolveDefaultValueModel(string value)
	{
		DefaultValueModel defaultValueModel = ResolveDefaultValueModelString(value, StringComparison.Ordinal);
		if (defaultValueModel == null)
		{
			defaultValueModel = ResolveDefaultValueModelString(value, StringComparison.OrdinalIgnoreCase);
		}
		return defaultValueModel;
	}

	private bool TryGetValue(string value, out DefaultValueModel defaultValueModel)
	{
		if (base.Dictionary == null)
		{
			defaultValueModel = null;
			return false;
		}
		return base.Dictionary.TryGetValue(value, out defaultValueModel);
	}

	public DefaultValueModel ResolveDefaultValueModelString(string value, StringComparison stringComparison)
	{
		if (stringComparison == StringComparison.Ordinal)
		{
			if (TryGetValue(value, out var defaultValueModel))
			{
				return defaultValueModel;
			}
			return null;
		}
		int num = 0;
		DefaultValueModel defaultValueModel2;
		while (true)
		{
			if (num < _list.Count)
			{
				defaultValueModel2 = _list[num];
				if (string.Equals(value, defaultValueModel2.GetText(), stringComparison))
				{
					break;
				}
				num++;
				continue;
			}
			return null;
		}
		return defaultValueModel2;
	}
}
