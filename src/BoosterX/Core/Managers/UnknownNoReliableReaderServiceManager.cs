using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class UnknownNoReliableReaderServiceManager
{
	private string _text;

	private IReadOnlyList<UnknownNoReliableReaderService> _items = Array.Empty<UnknownNoReliableReaderService>();

	private IReadOnlyDictionary<string, int> _readOnlyDictionary = new Dictionary<string, int>();

	private string _text2 = "Unknown";

	private double? _nullable;

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}

	public IReadOnlyList<UnknownNoReliableReaderService> GetReadOnlyList()
	{
		return _items;
	}

	public void SetUnknownNoReliableReaderService(IReadOnlyList<UnknownNoReliableReaderService> items)
	{
		_items = items;
	}

	public IReadOnlyDictionary<string, int> GetReadOnlyDictionary()
	{
		return _readOnlyDictionary;
	}

	public void SetReadOnlyDictionary(IReadOnlyDictionary<string, int> map)
	{
		_readOnlyDictionary = map;
	}

	public string GetText2()
	{
		return _text2;
	}

	public void SetTextString(string value)
	{
		_text2 = value;
	}

	public double? GetNullable()
	{
		return _nullable;
	}

	public void SetDouble(double? value)
	{
		_nullable = value;
	}
}
