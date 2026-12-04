using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class CommandModel4
{
	private CSummitCPUMode? _cSummitCPUMode;

	private Zen3ModeManager _zen3ModeManager;

	private MarginKind _marginKind;

	private Mp1Mode _mp1Mode;

	private uint _uInt32;

	private uint _uInt322;

	private int _number;

	private IReadOnlyList<uint> _items = Array.Empty<uint>();

	public uint Command { get; set; }

	public CSummitCPUMode? GetNullable()
	{
		return _cSummitCPUMode;
	}

	public void SetCSummitCPUMode(CSummitCPUMode? cSummitCPUMode)
	{
		_cSummitCPUMode = cSummitCPUMode;
	}

	public Zen3ModeManager GetZen3ModeManager()
	{
		return _zen3ModeManager;
	}

	public void SetZen3ModeManager(Zen3ModeManager zen3ModeManager)
	{
		_zen3ModeManager = zen3ModeManager;
	}

	public MarginKind GetMarginKind()
	{
		return _marginKind;
	}

	public void SetMarginKind(MarginKind marginKind)
	{
		_marginKind = marginKind;
	}

	public Mp1Mode GetMp1Mode()
	{
		return _mp1Mode;
	}

	public void SetMp1Mode(Mp1Mode mp1Mode)
	{
		_mp1Mode = mp1Mode;
	}

	public uint GetUInt32()
	{
		return _uInt32;
	}

	public void SetNumber(uint value)
	{
		_uInt32 = value;
	}

	public uint GetUInt322()
	{
		return _uInt322;
	}

	public void SetNumberUInt32(uint value)
	{
		_uInt322 = value;
	}

	public int GetNumber()
	{
		return _number;
	}

	public void SetNumberInt32(int value)
	{
		_number = value;
	}

	public IReadOnlyList<uint> GetReadOnlyList()
	{
		return _items;
	}

	public void SetUInt32(IReadOnlyList<uint> items)
	{
		_items = items;
	}

	public bool Validate()
	{
		return false;
	}
}
