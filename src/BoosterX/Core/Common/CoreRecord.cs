using System;

namespace BoosterX.Core;

internal struct CoreRecord<T, T1> : IEquatable<BoosterX.Core.CoreRecord<T, T1>>
{
	public readonly T _value;

	public readonly T1 T12;

	public CoreRecord(T item, T1 item2)
	{
		_value = item;
		T12 = item2;
	}

	public override int GetHashCode()
	{
		T value = _value;
		int num = ((value != null) ? value.GetHashCode() : 0);
		T1 t = T12;
		return num ^ ((t != null) ? t.GetHashCode() : 0);
	}

	public override bool Equals(object value)
	{
		if (value is BoosterX.Core.CoreRecord<T, T1> coreRecord)
		{
			return Equals(coreRecord);
		}
		return false;
	}

	public bool Equals(BoosterX.Core.CoreRecord<T, T1> coreRecord)
	{
		if (object.Equals(_value, coreRecord._value))
		{
			return object.Equals(T12, coreRecord.T12);
		}
		return false;
	}

	bool IEquatable<BoosterX.Core.CoreRecord<T, T1>>.Equals(BoosterX.Core.CoreRecord<T, T1> coreRecord)
	{

		return this.Equals(coreRecord);
	}
}
