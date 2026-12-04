using System;
using System.Collections.Generic;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Protocol;

namespace BoosterX.Core;

internal sealed class ValueModel5
{
	private AmdPboControl _amdPboControl;

	private bool _flag;

	private bool _flag2;

	private string _text;

	private RsmuMode _rsmuMode;

	private uint? _nullable;

	private IReadOnlyList<uint> _items = Array.Empty<uint>();

	public int Value { get; set; }

	public AmdPboControl GetAmdPboControl()
	{
		return _amdPboControl;
	}

	public void SetAmdPboControl(AmdPboControl amdPboControl)
	{
		_amdPboControl = amdPboControl;
	}

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	public bool GetFlag2()
	{
		return _flag2;
	}

	public void SetFlagBoolean(bool enabled)
	{
		_flag2 = enabled;
	}

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}

	public RsmuMode GetRsmuMode()
	{
		return _rsmuMode;
	}

	public void SetRsmuMode(RsmuMode rsmuMode)
	{
		_rsmuMode = rsmuMode;
	}

	public uint? GetNullable()
	{
		return _nullable;
	}

	public void SetUInt32(uint? value)
	{
		_nullable = value;
	}

	public IReadOnlyList<uint> GetReadOnlyList()
	{
		return _items;
	}

	public void SetUInt322(IReadOnlyList<uint> items)
	{
		_items = items;
	}
}
