using System;
using System.Collections.Generic;

namespace BoosterX.Core;

public sealed class DictionaryManager : ITweakQueue
{
	private readonly List<string> _items;

	private string _text = string.Empty;

	private Dictionary<Type, StringData2> _cache;

	public DictionaryManager(List<string> items)
	{
		_items = items;
		RunAction2();
	}

	public string GetText()
	{
		return _text;
	}

	private void SetText(string value)
	{
		_text = value;
	}

	public void RunAction()
	{
		if (_items.Count != 0)
		{
			_items.ForEach(RunActionString);
		}
	}

	void ITweakQueue.RunAction()
	{

		this.RunAction();
	}

	public void ResetState()
	{
		BackEndService.List6.Clear();
		SetText(string.Empty);
	}

	public bool ContainsItem<T>() where T : IBoosterXService4, new()
	{
		if (_cache.TryGetValue(typeof(T), out var value) && value.Text != null)
		{
			return GetText().Contains(value.Text);
		}
		return false;
	}

	public bool ContainsItem2<T>() where T : IBoosterXService4, new()
	{
		if (_cache.TryGetValue(typeof(T), out var value) && value.Text2 != null)
		{
			return GetText().Contains(value.Text2);
		}
		return false;
	}

	public bool Validate<T>(string value) where T : IBoosterXService4, new()
	{
		if (!_cache.TryGetValue(typeof(T), out var value2))
		{
			return false;
		}
		return new List<StringData>(value2.StringDataArray).Exists((StringData stringData2) => (stringData2.Text2 == null || stringData2.Text2 == value) && GetText().Contains(stringData2.Text));
	}

	private void RunAction2()
	{
		_cache = new Dictionary<Type, StringData2>();
		AddEntryStringData<GetTypeService>(new StringData[2]
		{
			new StringData
			{
				Text = GetTypeService.Name2,
				Text2 = GetTypeService.Name2
			},
			new StringData
			{
				Text = GetTypeService.Name3,
				Text2 = GetTypeService.Name3
			}
		});
	}

	private void AddEntry<T>(string value, string text) where T : IBoosterXService4, new()
	{
		_cache.Add(typeof(T), new StringData2
		{
			Text = value,
			Text2 = text
		});
	}

	private void AddEntryStringData<T>(StringData[] stringDataArray) where T : IBoosterXService4, new()
	{
		_cache.Add(typeof(T), new StringData2
		{
			StringDataArray = stringDataArray
		});
	}

	public T Compute<T>() where T : class, IBoosterXService4, new()
	{
		return new T();
	}

	private void RunActionString(string value)
	{
		SetText(GetText() + value);
	}
}
