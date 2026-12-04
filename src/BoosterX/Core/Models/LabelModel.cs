using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class LabelModel
{
	private uint _uInt32;

	private AllowedValuesMode _allowedValuesMode;

	private CoreController30 _coreController30;

	private IReadOnlyList<uint> _items = Array.Empty<uint>();

	private CoreController30 _coreController302;

	public string Label { get; set; }

	public int? Minimum { get; set; }

	public int? Maximum { get; set; }

	public int? Step { get; set; }

	public uint GetUInt32()
	{
		return _uInt32;
	}

	public void SetNumber(uint value)
	{
		_uInt32 = value;
	}

	public AllowedValuesMode GetAllowedValuesMode()
	{
		return _allowedValuesMode;
	}

	public void SetAllowedValuesMode(AllowedValuesMode allowedValuesMode)
	{
		_allowedValuesMode = allowedValuesMode;
	}

	public CoreController30 GetCoreController30()
	{
		return _coreController30;
	}

	public void SetCoreController30(CoreController30 coreController30)
	{
		_coreController30 = coreController30;
	}

	public IReadOnlyList<uint> GetReadOnlyList()
	{
		return _items;
	}

	public void SetUInt32(IReadOnlyList<uint> items)
	{
		_items = items;
	}

	public CoreController30 GetCoreController302()
	{
		return _coreController302;
	}

	public void SetCoreController302(CoreController30 coreController30)
	{
		_coreController302 = coreController30;
	}

	public bool Validate()
	{
		return false;
	}
}
