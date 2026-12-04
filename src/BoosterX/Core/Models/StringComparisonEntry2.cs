using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class StringComparisonEntry2 : IEqualityComparer<ValueRecord>
{
	private static StringComparisonEntry2 _stringComparisonEntry2;

	private readonly StringComparison _stringComparison;

	public static StringComparisonEntry2 StringComparisonEntry22 => _stringComparisonEntry2 ?? (_stringComparisonEntry2 = new StringComparisonEntry2());

	public StringComparisonEntry2()
		: this(StringComparison.OrdinalIgnoreCase)
	{
	}

	public StringComparisonEntry2(StringComparison stringComparison)
	{
		_stringComparison = stringComparison;
	}

	public bool Equals(ValueRecord valueRecord, ValueRecord valueRecord2)
	{
		return string.Equals(valueRecord.Value, valueRecord2.Value, _stringComparison);
	}

	bool IEqualityComparer<ValueRecord>.Equals(ValueRecord valueRecord, ValueRecord valueRecord2)
	{

		return this.Equals(valueRecord, valueRecord2);
	}

	public int GetHashCode(ValueRecord valueRecord)
	{
		return (_stringComparison switch
		{
			StringComparison.InvariantCulture => StringComparer.InvariantCulture,
			StringComparison.InvariantCultureIgnoreCase => StringComparer.InvariantCultureIgnoreCase,
			StringComparison.OrdinalIgnoreCase => StringComparer.OrdinalIgnoreCase,
			_ => StringComparer.Ordinal,
		}).GetHashCode(valueRecord.Value ?? string.Empty);
	}

	int IEqualityComparer<ValueRecord>.GetHashCode(ValueRecord valueRecord)
	{

		return this.GetHashCode(valueRecord);
	}
}
