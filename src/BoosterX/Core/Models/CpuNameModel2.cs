using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class CpuNameModel2
{
	private CpuIdentityModel _cpuIdentityModel;

	private IReadOnlyDictionary<string, int> _readOnlyDictionary = new Dictionary<string, int>(StringComparer.Ordinal);

	private int _number;

	private int _number2;

	private int _number3;

	private int _number4;

	private string _text;

	private string _text2;

	private uint _uInt32;

	private int _number5;

	private uint _uInt322;

	private string _text3;

	private uint _uInt323;

	public string CpuName { get; set; }

	public string Scope => $"AllPhysicalCores/AllCore0x{GetUInt322():X2}/Vector{CalculateValue()}Cores/Margin{GetText4()}/ExactlyOneCommand/RebootRequiredAfterAttempt";

	public CpuIdentityModel GetCpuIdentityModel()
	{
		return _cpuIdentityModel;
	}

	internal void SetCpuIdentityModel(CpuIdentityModel cpuIdentityModel)
	{
		_cpuIdentityModel = cpuIdentityModel;
	}

	public IReadOnlyDictionary<string, int> GetReadOnlyDictionary()
	{
		return _readOnlyDictionary;
	}

	internal void SetReadOnlyDictionary(IReadOnlyDictionary<string, int> map)
	{
		_readOnlyDictionary = map;
	}

	public int CalculateValue()
	{
		return GetReadOnlyDictionary()?.Count ?? 0;
	}

	public int GetNumber()
	{
		return _number;
	}

	public void SetNumber(int value)
	{
		_number = value;
	}

	public int GetNumber2()
	{
		return _number2;
	}

	public void SetNumberInt32(int value)
	{
		_number2 = value;
	}

	public int GetNumber3()
	{
		return _number3;
	}

	public void SetNumber2(int value)
	{
		_number3 = value;
	}

	public int GetNumber4()
	{
		return _number4;
	}

	public void SetNumber3(int value)
	{
		_number4 = value;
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

	public void SetNumberUInt32(uint value)
	{
		_uInt32 = value;
	}

	public int GetNumber5()
	{
		return _number5;
	}

	public void SetNumber4(int value)
	{
		_number5 = value;
	}

	public uint GetUInt322()
	{
		return _uInt322;
	}

	public void SetNumber5(uint value)
	{
		_uInt322 = value;
	}

	public string GetText3()
	{
		return _text3;
	}

	public void SetText2(string value)
	{
		_text3 = value;
	}

	public uint GetUInt323()
	{
		return _uInt323;
	}

	public void SetNumber6(uint value)
	{
		_uInt323 = value;
	}

	public int CalculateValue2()
	{
		return 1;
	}

	public bool Validate()
	{
		return true;
	}

	private string GetText4()
	{
		if (GetNumber5() < 0)
		{
			return GetNumber5().ToString();
		}
		return $"+{GetNumber5()}";
	}
}
