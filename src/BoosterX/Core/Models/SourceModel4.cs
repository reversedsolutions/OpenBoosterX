using System;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Protocol;

namespace BoosterX.Core;

internal sealed class SourceModel4
{
	private AmdPboControl _amdPboControl;

	private string _text;

	private string _text2;

	private uint _uInt32;

	private ulong _uInt64;

	private DateTime _dateTime;

	private bool _flag;

	private bool _flag2;

	private string _text3;

	private float? _nullable;

	private float? _nullable2;

	private float? _nullable3;

	private float? _nullable4;

	private float? _nullable5;

	private string _text4;

	private string _text5;

	public string Source { get; set; }

	public AmdPboControl GetAmdPboControl()
	{
		return _amdPboControl;
	}

	public void SetAmdPboControl(AmdPboControl amdPboControl)
	{
		_amdPboControl = amdPboControl;
	}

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

	public ulong GetUInt64()
	{
		return _uInt64;
	}

	public void SetNumberUInt64(ulong value)
	{
		_uInt64 = value;
	}

	public DateTime GetDateTime()
	{
		return _dateTime;
	}

	public void SetDateTime(DateTime timestamp)
	{
		_dateTime = timestamp;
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

	public string GetText3()
	{
		return _text3;
	}

	public void SetText2(string value)
	{
		_text3 = value;
	}

	public float? GetNullable()
	{
		return _nullable;
	}

	public void SetSingle(float? value)
	{
		_nullable = value;
	}

	public float? GetNullable2()
	{
		return _nullable2;
	}

	public void SetSingle2(float? value)
	{
		_nullable2 = value;
	}

	public float? GetNullable3()
	{
		return _nullable3;
	}

	public void SetSingle3(float? value)
	{
		_nullable3 = value;
	}

	public float? GetNullable4()
	{
		return _nullable4;
	}

	public void SetSingle4(float? value)
	{
		_nullable4 = value;
	}

	public float? GetNullable5()
	{
		return _nullable5;
	}

	public void SetSingle5(float? value)
	{
		_nullable5 = value;
	}

	public string GetText4()
	{
		return _text4;
	}

	public void SetText3(string value)
	{
		_text4 = value;
	}

	public string GetText5()
	{
		return _text5;
	}

	public void SetText4(string value)
	{
		_text5 = value;
	}

	internal float? GetSingle()
	{
		return GetAmdPboControl() switch
		{
			AmdPboControl.ThermalLimit => GetNullable4(), 
			AmdPboControl.Edc => GetNullable(), 
			_ => null, 
		};
	}

	internal bool Validate()
	{
		if (IsValidSingle(GetSingle()))
		{
			return GetFlag2();
		}
		return false;
	}

	internal float? ResolveSingle(AmdPboControl amdPboControl)
	{
		return amdPboControl switch
		{
			AmdPboControl.Ppt => GetNullable2(), 
			AmdPboControl.Tdc => GetNullable3(), 
			AmdPboControl.Edc => GetNullable(), 
			AmdPboControl.ThermalLimit => GetNullable4(), 
			_ => null, 
		};
	}

	private static bool IsValidSingle(float? value)
	{
		if (value.HasValue && !float.IsNaN(value.Value))
		{
			return !float.IsInfinity(value.Value);
		}
		return false;
	}
}
