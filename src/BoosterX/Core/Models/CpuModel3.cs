using System;
using System.Collections.Generic;
using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class CpuModel3
{
	private long _number;

	private string _text;

	private string _text2;

	private bool _flag;

	private bool? _nullable;

	private string _text3;

	private IReadOnlyList<PcBenchmarkResult> _items = Array.Empty<PcBenchmarkResult>();

	private double? _nullable2;

	private double? _nullable3;

	private double? _nullable4;

	private double? _nullable5;

	public double? Cpu { get; set; }

	public double? Gpu { get; set; }

	public BoosterX.UI.CandidateMode Kind { get; set; }

	public long GetNumber()
	{
		return _number;
	}

	public void SetNumber(long value)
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

	public bool? GetNullable()
	{
		return _nullable;
	}

	public void SetBoolean(bool? enabled)
	{
		_nullable = enabled;
	}

	public string GetText3()
	{
		return _text3;
	}

	public void SetText2(string value)
	{
		_text3 = value;
	}

	public IReadOnlyList<PcBenchmarkResult> GetReadOnlyList()
	{
		return _items;
	}

	public void SetPcBenchmarkResult(IReadOnlyList<PcBenchmarkResult> items)
	{
		_items = items;
	}

	public double? GetNullable2()
	{
		return _nullable2;
	}

	public void SetDouble(double? value)
	{
		_nullable2 = value;
	}

	public double? GetNullable3()
	{
		return _nullable3;
	}

	public void SetDouble2(double? value)
	{
		_nullable3 = value;
	}

	public double? GetNullable4()
	{
		return _nullable4;
	}

	public void SetDouble3(double? value)
	{
		_nullable4 = value;
	}

	public double? GetNullable5()
	{
		return _nullable5;
	}

	public void SetDouble4(double? value)
	{
		_nullable5 = value;
	}
}
