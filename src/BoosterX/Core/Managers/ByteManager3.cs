using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class ByteManager3
{
	private string _text;

	private string _text2;

	private int _number;

	private byte? _nullable;

	private DateTime _dateTime;

	private long? _nullable2;

	private IReadOnlyDictionary<string, string> _readOnlyDictionary;

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}

	public string GetText2()
	{
		return _text2;
	}

	public void SetTextString(string value)
	{
		_text2 = value;
	}

	public int GetNumber()
	{
		return _number;
	}

	public void SetNumber(int value)
	{
		_number = value;
	}

	public byte? GetNullable()
	{
		return _nullable;
	}

	public void SetByte(byte? data)
	{
		_nullable = data;
	}

	public DateTime GetDateTime()
	{
		return _dateTime;
	}

	public void SetDateTime(DateTime timestamp)
	{
		_dateTime = timestamp;
	}

	public long? GetNullable2()
	{
		return _nullable2;
	}

	public void SetInt64(long? value)
	{
		_nullable2 = value;
	}

	public IReadOnlyDictionary<string, string> GetReadOnlyDictionary()
	{
		return _readOnlyDictionary;
	}

	public void SetReadOnlyDictionary(IReadOnlyDictionary<string, string> map)
	{
		_readOnlyDictionary = map;
	}

	public string FormatText(string[] values)
	{
		if (GetReadOnlyDictionary() != null && values != null)
		{
			int num = 0;
			string value;
			while (true)
			{
				if (num < values.Length)
				{
					string text = values[num];
					if (!string.IsNullOrWhiteSpace(text) && GetReadOnlyDictionary().TryGetValue(text, out value) && !string.IsNullOrWhiteSpace(value))
					{
						break;
					}
					num++;
					continue;
				}
				return null;
			}
			return value.Trim();
		}
		return null;
	}
}
