using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class StringComparisonEntry3 : IEqualityComparer<ValueRecord3>
{
	private static StringComparisonEntry3 _stringComparisonEntry3;

	private readonly StringComparison _stringComparison;

	public static StringComparisonEntry3 StringComparisonEntry32 => _stringComparisonEntry3 ?? (_stringComparisonEntry3 = new StringComparisonEntry3());

	public StringComparisonEntry3()
		: this(StringComparison.OrdinalIgnoreCase)
	{
	}

	public StringComparisonEntry3(StringComparison stringComparison)
	{
		_stringComparison = stringComparison;
	}

	public bool Equals(ValueRecord3 valueRecord3, ValueRecord3 valueRecord32)
	{
		return string.Equals(valueRecord3.Value, valueRecord32.Value, _stringComparison);
	}

	bool IEqualityComparer<ValueRecord3>.Equals(ValueRecord3 valueRecord3, ValueRecord3 valueRecord32)
	{

		return this.Equals(valueRecord3, valueRecord32);
	}

	public int GetHashCode(ValueRecord3 valueRecord3)
	{
		return (_stringComparison switch
		{
			StringComparison.CurrentCulture => StringComparer.CurrentCulture,
			StringComparison.CurrentCultureIgnoreCase => StringComparer.CurrentCultureIgnoreCase,
			StringComparison.InvariantCulture => StringComparer.InvariantCulture,
			StringComparison.InvariantCultureIgnoreCase => StringComparer.InvariantCultureIgnoreCase,
			StringComparison.OrdinalIgnoreCase => StringComparer.OrdinalIgnoreCase,
			_ => StringComparer.Ordinal,
		}).GetHashCode(valueRecord3.Value ?? string.Empty);
	}

	int IEqualityComparer<ValueRecord3>.GetHashCode(ValueRecord3 valueRecord3)
	{

		return this.GetHashCode(valueRecord3);
	}
}
