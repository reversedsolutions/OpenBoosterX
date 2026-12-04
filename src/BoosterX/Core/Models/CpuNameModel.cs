using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Protocol;

namespace BoosterX.Core;

internal sealed class CpuNameModel
{
	private Am4V2Mode _am4V2Mode;

	private AmdPboControl _amdPboControl;

	private float _single;

	private uint _uInt32;

	private string _text;

	private RsmuMode _rsmuMode;

	private uint _uInt322;

	private uint _uInt323;

	private uint _uInt324;

	private ulong _uInt64;

	private string _text2;

	private bool _flag;

	private float? _nullable;

	private float? _nullable2;

	public string CpuName { get; set; }

	public Am4V2Mode GetAm4V2Mode()
	{
		return _am4V2Mode;
	}

	public void SetAm4V2Mode(Am4V2Mode am4V2Mode)
	{
		_am4V2Mode = am4V2Mode;
	}

	public AmdPboControl GetAmdPboControl()
	{
		return _amdPboControl;
	}

	public void SetAmdPboControl(AmdPboControl amdPboControl)
	{
		_amdPboControl = amdPboControl;
	}

	public float GetSingle()
	{
		return _single;
	}

	public void SetAmount(float value)
	{
		_single = value;
	}

	public uint GetUInt32()
	{
		return _uInt32;
	}

	public void SetNumber(uint value)
	{
		_uInt32 = value;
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

	public uint GetUInt322()
	{
		return _uInt322;
	}

	public void SetNumberUInt32(uint value)
	{
		_uInt322 = value;
	}

	public uint GetUInt323()
	{
		return _uInt323;
	}

	public void SetNumber2(uint value)
	{
		_uInt323 = value;
	}

	public uint GetUInt324()
	{
		return _uInt324;
	}

	public void SetNumber3(uint value)
	{
		_uInt324 = value;
	}

	public ulong GetUInt64()
	{
		return _uInt64;
	}

	public void SetNumberUInt64(ulong value)
	{
		_uInt64 = value;
	}

	public string GetText2()
	{
		return _text2;
	}

	public void SetTextString(string value)
	{
		_text2 = value;
	}

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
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
}
