using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class StringComparisonEntry : IEqualityComparer<ValueRecord2>
{
	private static StringComparisonEntry _stringComparisonEntry;

	private readonly StringComparison _stringComparison;

	public static StringComparisonEntry StringComparisonEntry2 => _stringComparisonEntry ?? (_stringComparisonEntry = new StringComparisonEntry());

	public StringComparisonEntry()
		: this(StringComparison.OrdinalIgnoreCase)
	{
	}

	public StringComparisonEntry(StringComparison stringComparison)
	{
		_stringComparison = stringComparison;
	}

	public bool Equals(ValueRecord2 valueRecord2, ValueRecord2 valueRecord22)
	{
		return string.Equals(valueRecord2.Value, valueRecord22.Value, _stringComparison);
	}

	bool IEqualityComparer<ValueRecord2>.Equals(ValueRecord2 valueRecord2, ValueRecord2 valueRecord22)
	{

		return this.Equals(valueRecord2, valueRecord22);
	}

	public int GetHashCode(ValueRecord2 valueRecord2)
	{
		return (_stringComparison switch
		{
			StringComparison.InvariantCulture => StringComparer.InvariantCulture,
			StringComparison.InvariantCultureIgnoreCase => StringComparer.InvariantCultureIgnoreCase,
			StringComparison.OrdinalIgnoreCase => StringComparer.OrdinalIgnoreCase,
			_ => StringComparer.Ordinal,
		}).GetHashCode(valueRecord2.Value ?? string.Empty);
	}

	int IEqualityComparer<ValueRecord2>.GetHashCode(ValueRecord2 valueRecord2)
	{

		return this.GetHashCode(valueRecord2);
	}
}
