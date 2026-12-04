using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class ScalarModel
{
	private MissingMode? _missingMode;

	private long? _nullable2;

	private long? _nullable3;

	private long? _nullable4;

	private long? _nullable5;

	private DisabledMode2? _nullable6;

	private int? _nullable7;

	private IReadOnlyDictionary<string, int> _readOnlyDictionary = new Dictionary<string, int>(StringComparer.Ordinal);

	public long? Scalar { get; set; }

	public long? BoostOverrideMhz { get; set; }

	public MissingMode? GetNullable()
	{
		return _missingMode;
	}

	public void SetMissingMode(MissingMode? missingMode)
	{
		_missingMode = missingMode;
	}

	public long? GetNullable2()
	{
		return _nullable2;
	}

	public void SetInt64(long? value)
	{
		_nullable2 = value;
	}

	public long? GetNullable3()
	{
		return _nullable3;
	}

	public void SetInt642(long? value)
	{
		_nullable3 = value;
	}

	public long? GetNullable4()
	{
		return _nullable4;
	}

	public void SetInt643(long? value)
	{
		_nullable4 = value;
	}

	public long? GetNullable5()
	{
		return _nullable5;
	}

	public void SetInt644(long? value)
	{
		_nullable5 = value;
	}

	public DisabledMode2? GetNullable6()
	{
		return _nullable6;
	}

	public void SetDisabledMode2(DisabledMode2? disabledMode2)
	{
		_nullable6 = disabledMode2;
	}

	public int? GetNullable7()
	{
		return _nullable7;
	}

	public void SetInt32(int? value)
	{
		_nullable7 = value;
	}

	public IReadOnlyDictionary<string, int> GetReadOnlyDictionary()
	{
		return _readOnlyDictionary;
	}

	public void SetReadOnlyDictionary(IReadOnlyDictionary<string, int> map)
	{
		_readOnlyDictionary = map;
	}

	internal bool Validate()
	{
		if (!GetNullable().HasValue && !GetNullable2().HasValue && !GetNullable3().HasValue && !GetNullable4().HasValue && !GetNullable5().HasValue && !Scalar.HasValue && !BoostOverrideMhz.HasValue && !GetNullable6().HasValue && !GetNullable7().HasValue)
		{
			return GetReadOnlyDictionary().Count > 0;
		}
		return true;
	}
}
