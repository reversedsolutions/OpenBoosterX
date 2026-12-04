using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class VersionModel6
{
	private uint _uInt32;

	private uint? _nullable;

	private IReadOnlyDictionary<PptLimitMode, PptLimitModeManager> _readOnlyDictionary;

	private string _text;

	private IReadOnlyList<CSummitCPUMode> _items = Array.Empty<CSummitCPUMode>();

	public uint Version { get; set; }

	public State2 State { get; set; }

	public uint GetUInt32()
	{
		return _uInt32;
	}

	public void SetNumber(uint value)
	{
		_uInt32 = value;
	}

	public uint? GetNullable()
	{
		return _nullable;
	}

	public void SetUInt32(uint? value)
	{
		_nullable = value;
	}

	public IReadOnlyDictionary<PptLimitMode, PptLimitModeManager> GetReadOnlyDictionary()
	{
		return _readOnlyDictionary;
	}

	public void SetReadOnlyDictionary(IReadOnlyDictionary<PptLimitMode, PptLimitModeManager> map)
	{
		_readOnlyDictionary = map;
	}

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}

	public IReadOnlyList<CSummitCPUMode> GetReadOnlyList()
	{
		return _items;
	}

	public void SetCSummitCPUMode(IReadOnlyList<CSummitCPUMode> items)
	{
		_items = items;
	}

	internal bool TryGetValue(PptLimitMode pptLimitMode, out PptLimitModeManager pptLimitModeManager)
	{
		return GetReadOnlyDictionary().TryGetValue(pptLimitMode, out pptLimitModeManager);
	}

	internal string FormatText(PptLimitMode pptLimitMode)
	{
		if (!GetReadOnlyDictionary().TryGetValue(pptLimitMode, out var value))
		{
			return "Unavailable";
		}
		return value.GetText3();
	}
}
