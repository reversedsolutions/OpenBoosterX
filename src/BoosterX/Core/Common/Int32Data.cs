using System.Collections.Generic;

namespace BoosterX.Core;

internal struct Int32Data
{
	private int _number;

	public void RunAction<T>(T item)
	{
		int hashCode = EqualityComparer<T>.Default.GetHashCode(item);
		_number = _number * 31 + hashCode;
	}

	public int GetNumber()
	{
		return _number;
	}

	public static int CalculateValue<T1>(T1 item)
	{
		Int32Data int32Data = default(Int32Data);
		int32Data.RunAction(item);
		return int32Data.GetNumber();
	}

	public static int CalculateValue2<T1, T2>(T1 item, T2 item2)
	{
		Int32Data int32Data = default(Int32Data);
		int32Data.RunAction(item);
		int32Data.RunAction(item2);
		return int32Data.GetNumber();
	}

	public static int CalculateValue3<T1, T2, T3>(T1 item, T2 item2, T3 item3)
	{
		Int32Data int32Data = default(Int32Data);
		int32Data.RunAction(item);
		int32Data.RunAction(item2);
		int32Data.RunAction(item3);
		return int32Data.GetNumber();
	}
}
