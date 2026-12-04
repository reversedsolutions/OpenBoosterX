using System.Collections.Generic;

namespace BoosterX.Core;

internal readonly struct IssuesRecord
{
	private readonly bool _flag;

	private readonly int _number;

	public IReadOnlyList<TitleModel11> Issues { get; }

	public IssuesRecord(IReadOnlyList<TitleModel11> items, bool flag, int count2)
	{
		Issues = items;
		_flag = flag;
		_number = count2;
	}

	public bool GetFlag()
	{
		return _flag;
	}

	public int GetNumber()
	{
		return _number;
	}
}
