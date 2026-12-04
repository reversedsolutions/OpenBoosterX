using System.Collections;
using System.Collections.Generic;
using System.Linq;
using BoosterX.Modules.Common.Utils.GameFinder;

namespace BoosterX.Core;

internal sealed class CountModel2 : IEnumerable, IReadOnlyList<PathModel12>, IReadOnlyCollection<PathModel12>, IEnumerable<PathModel12>
{
	private AbsolutePath _absolutePath;

	private IReadOnlyList<PathModel12> _items;

	public int Count => GetReadOnlyList().Count;

	public PathModel12 this[int index] => GetReadOnlyList()[index];

	public AbsolutePath GetAbsolutePath()
	{
		return _absolutePath;
	}

	public void SetAbsolutePath(AbsolutePath absolutePath)
	{
		_absolutePath = absolutePath;
	}

	public IReadOnlyList<PathModel12> GetReadOnlyList()
	{
		return _items;
	}

	public void SetReadOnlyList(IReadOnlyList<PathModel12> items)
	{
		_items = items;
	}

	public BoosterX.Core.ValueModel<CountModel2> GetValueModel()
	{
		return ExpectedNameHelper.ResolveValueModel(GetAbsolutePath());
	}

	public bool IsValidCountModel2(CountModel2 countModel2)
	{
		if (countModel2 == null)
		{
			return false;
		}
		if (!GetReadOnlyList().SequenceEqual(countModel2.GetReadOnlyList()))
		{
			return false;
		}
		return true;
	}

	public override int GetHashCode()
	{
		Int32Data int32Data = default(Int32Data);
		int32Data.RunAction(GetReadOnlyList());
		return int32Data.GetNumber();
	}

	public IEnumerator<PathModel12> GetEnumerator()
	{
		return GetReadOnlyList().GetEnumerator();
	}

	IEnumerator<PathModel12> IEnumerable<PathModel12>.GetEnumerator()
	{

		return this.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
