using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class PackagesModel3
{
	private CSummitCPUMode _cSummitCPUMode;

	private int _number;

	private int _number2;

	private int _number3;

	private IReadOnlyList<int> _items = Array.Empty<int>();

	private RsmuG1Mode _rsmuG1Mode;

	private int? _nullable;

	private bool _flag;

	private IReadOnlyList<int> _readOnlyList2 = Array.Empty<int>();

	public IReadOnlyList<int> Packages { get; set; } = Array.Empty<int>();


	public CSummitCPUMode GetCSummitCPUMode()
	{
		return _cSummitCPUMode;
	}

	public void SetCSummitCPUMode(CSummitCPUMode cSummitCPUMode)
	{
		_cSummitCPUMode = cSummitCPUMode;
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

	public IReadOnlyList<int> GetReadOnlyList()
	{
		return _items;
	}

	public void SetInt32(IReadOnlyList<int> items)
	{
		_items = items;
	}

	public RsmuG1Mode GetRsmuG1Mode()
	{
		return _rsmuG1Mode;
	}

	public void SetRsmuG1Mode(RsmuG1Mode rsmuG1Mode)
	{
		_rsmuG1Mode = rsmuG1Mode;
	}

	public int? GetNullable()
	{
		return _nullable;
	}

	public void SetInt322(int? value)
	{
		_nullable = value;
	}

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	public IReadOnlyList<int> GetReadOnlyList2()
	{
		return _readOnlyList2;
	}

	public void SetInt323(IReadOnlyList<int> items)
	{
		_readOnlyList2 = items;
	}
}
