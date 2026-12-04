using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class UInt32Manager4
{
	private uint _uInt32;

	private int _number;

	private string _text;

	private PptLimitMode _pptLimitMode;

	private string _text2;

	private string _text3;

	private IReadOnlyList<string> _items = Array.Empty<string>();

	public uint GetUInt32()
	{
		return _uInt32;
	}

	public void SetNumber(uint value)
	{
		_uInt32 = value;
	}

	public int GetNumber()
	{
		return _number;
	}

	public void SetNumberInt32(int value)
	{
		_number = value;
	}

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}

	public PptLimitMode GetPptLimitMode()
	{
		return _pptLimitMode;
	}

	public void SetPptLimitMode(PptLimitMode pptLimitMode)
	{
		_pptLimitMode = pptLimitMode;
	}

	public string GetText2()
	{
		return _text2;
	}

	public void SetTextString(string value)
	{
		_text2 = value;
	}

	public string GetText3()
	{
		return _text3;
	}

	public void SetText2(string value)
	{
		_text3 = value;
	}

	public IReadOnlyList<string> GetReadOnlyList()
	{
		return _items;
	}

	public void SetString(IReadOnlyList<string> items)
	{
		_items = items;
	}

	internal string GetText4()
	{
		return $"PMTV 0x{GetUInt32():X8}/ObservedOffset0x{GetNumber():X}";
	}

	internal string GetText5()
	{
		return $"ObservedOffset0x{GetNumber():X};ReclassifiedSemantic={GetPptLimitMode()}";
	}
}
