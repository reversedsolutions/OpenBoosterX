using System.Runtime.CompilerServices;

namespace IGDB;

public class IdentityOrValue<T> where T : class
{
	private long? _length;

	private T __value;

	public long? Id
	{
		[CompilerGenerated]
		get
		{
			return _length;
		}
		[CompilerGenerated]
		private set
		{
			_length = value;
		}
	}

	public T Value
	{
		[CompilerGenerated]
		get
		{
			return __value;
		}
		[CompilerGenerated]
		private set
		{
			__value = value;
		}
	}

	public IdentityOrValue()
	{
	}

	public IdentityOrValue(long id)
	{
		Id = id;
	}

	public IdentityOrValue(T item)
	{
		Value = item;
	}

	public IdentityOrValue(object value2)
	{
		Value = value2 as T;
	}
}
