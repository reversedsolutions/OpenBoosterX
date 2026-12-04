using System.Linq;
using System.Runtime.CompilerServices;

namespace IGDB;

public class IdentitiesOrValues<T> where T : class
{
	private long[] _int64Array;

	private T[] _items;

	public long[] Ids
	{
		[CompilerGenerated]
		get
		{
			return _int64Array;
		}
	}

	public T[] Values
	{
		[CompilerGenerated]
		get
		{
			return _items;
		}
		[CompilerGenerated]
		private set
		{
			_items = value;
		}
	}

	public IdentitiesOrValues()
	{
	}

	public IdentitiesOrValues(long[] ids)
	{
		SetInt64(ids);
	}

	public IdentitiesOrValues(object[] values)
	{
		T[] values2 = values.Select((object value3) => (T)value3).ToArray();
		Values = values2;
	}

	public IdentitiesOrValues(T[] values)
	{
		Values = values;
	}

	private void SetInt64(long[] int64Array)
	{
		_int64Array = int64Array;
	}
}
