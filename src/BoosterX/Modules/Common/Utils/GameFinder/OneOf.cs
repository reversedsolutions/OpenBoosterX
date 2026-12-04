using System;

namespace BoosterX.Modules.Common.Utils.GameFinder;

internal readonly struct OneOf<T, T1>
{
	private readonly T __value;

	private readonly T1 _t1;

	private readonly bool _isEnabled;

	public OneOf(T item)
	{
		__value = item;
		_t1 = default(T1);
		_isEnabled = true;
	}

	public OneOf(T1 item)
	{
		_t1 = item;
		__value = default(T);
		_isEnabled = false;
	}

	public bool GetFlag()
	{
		return _isEnabled;
	}

	public bool Validate()
	{
		return !GetFlag();
	}

	public T Compute()
	{
		if (!GetFlag())
		{
			throw new InvalidOperationException("Value is not T0");
		}
		return __value;
	}

	public T1 Compute2()
	{
		if (!Validate())
		{
			throw new InvalidOperationException("Value is not T1");
		}
		return _t1;
	}

	public TResult ResolveTResult<TResult>(Func<T, TResult> selector, Func<T1, TResult> selector2)
	{
		if (!GetFlag())
		{
			return selector2(_t1);
		}
		return selector(__value);
	}

	public void RunAction(Action<T> callback, Action<T1> callback2)
	{
		if (GetFlag())
		{
			callback(__value);
		}
		else
		{
			callback2(_t1);
		}
	}

	public bool TryGetValue(out T1 item, out T item2)
	{
		if (Validate())
		{
			item = _t1;
			item2 = __value;
			return true;
		}
		item = default(T1);
		item2 = __value;
		return false;
	}

	public BoosterX.Modules.Common.Utils.GameFinder.OneOf<TNew0, T1> CreateOneOf<TNew0>(Func<T, TNew0> selector)
	{
		if (!GetFlag())
		{
			return new BoosterX.Modules.Common.Utils.GameFinder.OneOf<TNew0, T1>(_t1);
		}
		return new BoosterX.Modules.Common.Utils.GameFinder.OneOf<TNew0, T1>(selector(__value));
	}

	public BoosterX.Modules.Common.Utils.GameFinder.OneOf<T, TNew1> CreateOneOf2<TNew1>(Func<T1, TNew1> selector)
	{
		if (!GetFlag())
		{
			return new BoosterX.Modules.Common.Utils.GameFinder.OneOf<T, TNew1>(selector(_t1));
		}
		return new BoosterX.Modules.Common.Utils.GameFinder.OneOf<T, TNew1>(__value);
	}

	public static implicit operator BoosterX.Modules.Common.Utils.GameFinder.OneOf<T, T1>(T item)
	{
		return new BoosterX.Modules.Common.Utils.GameFinder.OneOf<T, T1>(item);
	}

	public static implicit operator BoosterX.Modules.Common.Utils.GameFinder.OneOf<T, T1>(T1 item)
	{
		return new BoosterX.Modules.Common.Utils.GameFinder.OneOf<T, T1>(item);
	}
}
