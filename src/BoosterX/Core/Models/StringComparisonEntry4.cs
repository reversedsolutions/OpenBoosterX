using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class StringComparisonEntry4 : IEqualityComparer<ValueRecord5>
{
	private static StringComparisonEntry4 _stringComparisonEntry4;

	private readonly StringComparison _stringComparison;

	public static StringComparisonEntry4 StringComparisonEntry42 => _stringComparisonEntry4 ?? (_stringComparisonEntry4 = new StringComparisonEntry4());

	public StringComparisonEntry4()
		: this(StringComparison.OrdinalIgnoreCase)
	{
	}

	public StringComparisonEntry4(StringComparison stringComparison)
	{
		_stringComparison = stringComparison;
	}

	public bool Equals(ValueRecord5 valueRecord5, ValueRecord5 valueRecord52)
	{
		return string.Equals(valueRecord5.Value, valueRecord52.Value, _stringComparison);
	}

	bool IEqualityComparer<ValueRecord5>.Equals(ValueRecord5 valueRecord5, ValueRecord5 valueRecord52)
	{

		return this.Equals(valueRecord5, valueRecord52);
	}

	public int GetHashCode(ValueRecord5 valueRecord5)
	{
		return (_stringComparison switch
		{
			StringComparison.InvariantCulture => StringComparer.InvariantCulture,
			StringComparison.InvariantCultureIgnoreCase => StringComparer.InvariantCultureIgnoreCase,
			StringComparison.OrdinalIgnoreCase => StringComparer.OrdinalIgnoreCase,
			_ => StringComparer.Ordinal,
		}).GetHashCode(valueRecord5.Value ?? string.Empty);
	}

	int IEqualityComparer<ValueRecord5>.GetHashCode(ValueRecord5 valueRecord5)
	{

		return this.GetHashCode(valueRecord5);
	}
}
