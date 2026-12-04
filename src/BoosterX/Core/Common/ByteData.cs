using System;

namespace BoosterX.Core;

internal readonly struct ByteData<T, T1, T2>
{
	private readonly T __value;

	private readonly T1 _t1;

	private readonly T2 _t2;

	private readonly byte _byteValue;

	public ByteData(T item)
	{
		__value = item;
		_t1 = default(T1);
		_t2 = default(T2);
		_byteValue = 0;
	}

	public ByteData(T1 item)
	{
		_t1 = item;
		__value = default(T);
		_t2 = default(T2);
		_byteValue = 1;
	}

	public ByteData(T2 item)
	{
		_t2 = item;
		__value = default(T);
		_t1 = default(T1);
		_byteValue = 2;
	}

	public bool Validate()
	{
		return _byteValue == 0;
	}

	public bool Validate2()
	{
		return _byteValue == 1;
	}

	public bool Validate3()
	{
		return _byteValue == 2;
	}

	public T Compute()
	{
		if (!Validate())
		{
			throw new InvalidOperationException();
		}
		return __value;
	}

	public T1 Compute2()
	{
		if (!Validate2())
		{
			throw new InvalidOperationException();
		}
		return _t1;
	}

	public T2 Compute3()
	{
		if (!Validate3())
		{
			throw new InvalidOperationException();
		}
		return _t2;
	}

	public static implicit operator BoosterX.Core.ByteData<T, T1, T2>(T item)
	{
		return new BoosterX.Core.ByteData<T, T1, T2>(item);
	}

	public static implicit operator BoosterX.Core.ByteData<T, T1, T2>(T1 item)
	{
		return new BoosterX.Core.ByteData<T, T1, T2>(item);
	}

	public static implicit operator BoosterX.Core.ByteData<T, T1, T2>(T2 item)
	{
		return new BoosterX.Core.ByteData<T, T1, T2>(item);
	}
}
