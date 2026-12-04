using System;
using System.Collections.Generic;
using BoosterX.UI;
using LibreHardwareMonitor.PawnIo;

namespace BoosterX.Modules.Common.Utils.Hardware;

internal sealed class ReasonModel4
{
	private string _text;

	private string _text2;

	private uint _uInt32;

	private uint? _nullable;

	private RyzenSmuCommandStatus? _ryzenSmuCommandStatus;

	private RyzenSmuResponseStatus? _ryzenSmuResponseStatus;

	private bool _flag;

	private IReadOnlyList<StatusModel2> _items = Array.Empty<StatusModel2>();

	public string Reason { get; set; }

	public BlockedMode3 Status { get; set; }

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

	public RyzenSmuCommandStatus? GetNullable2()
	{
		return _ryzenSmuCommandStatus;
	}

	public void SetRyzenSmuCommandStatus(RyzenSmuCommandStatus? ryzenSmuCommandStatus)
	{
		_ryzenSmuCommandStatus = ryzenSmuCommandStatus;
	}

	public RyzenSmuResponseStatus? GetNullable3()
	{
		return _ryzenSmuResponseStatus;
	}

	public void SetRyzenSmuResponseStatus(RyzenSmuResponseStatus? ryzenSmuResponseStatus)
	{
		_ryzenSmuResponseStatus = ryzenSmuResponseStatus;
	}

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	public IReadOnlyList<StatusModel2> GetReadOnlyList()
	{
		return _items;
	}

	public void SetStatusModel2(IReadOnlyList<StatusModel2> items)
	{
		_items = items;
	}
}
