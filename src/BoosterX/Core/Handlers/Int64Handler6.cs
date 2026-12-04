using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class Int64Handler6
{
	private readonly long _number;

	private readonly long _number2;

	private readonly bool _flag;

	private readonly IReadOnlyList<ProcessEntry> _readOnlyList;

	internal Int64Handler6(long value, bool flag, IReadOnlyList<ProcessEntry> items = null, long count3 = 0L)
	{
		_number = value;
		_flag = flag;
		_readOnlyList = items ?? Array.Empty<ProcessEntry>();
		_number2 = Math.Max(count3, value);
	}

	internal long GetNumber()
	{
		return _number;
	}

	internal long GetNumber2()
	{
		return _number2;
	}

	internal bool GetFlag()
	{
		return _flag;
	}

	internal bool Validate()
	{
		return GetNumber() > 0L;
	}

	internal IReadOnlyList<ProcessEntry> GetReadOnlyList()
	{
		return _readOnlyList;
	}
}
