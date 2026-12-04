using System;

namespace BoosterX.Core;

internal sealed class StringComparisonManager
{
	private BoosterXOptionKind32 _boosterXOptionKind32;

	private BoosterXOptionKind34 _boosterXOptionKind34;

	private StringComparison _stringComparison;

	public StringComparisonManager()
	{
		_stringComparison = StringComparison.Ordinal;
	}

	public BoosterXOptionKind32 GetBoosterXOptionKind32()
	{
		return _boosterXOptionKind32;
	}

	public void ApplyBoosterXOptionKind32(BoosterXOptionKind32 boosterXOptionKind32)
	{
		if (boosterXOptionKind32 < (BoosterXOptionKind32)0 || boosterXOptionKind32 > (BoosterXOptionKind32)3)
		{
			throw new ArgumentOutOfRangeException("value");
		}
		_boosterXOptionKind32 = boosterXOptionKind32;
	}

	public BoosterXOptionKind34 GetBoosterXOptionKind34()
	{
		return _boosterXOptionKind34;
	}

	public void ApplyBoosterXOptionKind34(BoosterXOptionKind34 boosterXOptionKind34)
	{
		if (boosterXOptionKind34 < (BoosterXOptionKind34)0 || boosterXOptionKind34 > (BoosterXOptionKind34)1)
		{
			throw new ArgumentOutOfRangeException("value");
		}
		_boosterXOptionKind34 = boosterXOptionKind34;
	}

	public StringComparison GetStringComparison()
	{
		return _stringComparison;
	}

	public void ApplyStringComparison(StringComparison stringComparison)
	{
		if (stringComparison < StringComparison.CurrentCulture || stringComparison > StringComparison.OrdinalIgnoreCase)
		{
			throw new ArgumentOutOfRangeException("stringComparison");
		}
		_stringComparison = stringComparison;
	}
}
