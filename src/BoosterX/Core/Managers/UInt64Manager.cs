using System;

namespace BoosterX.Core;

internal sealed class UInt64Manager : IEquatable<UInt64Manager>
{
	private readonly ulong _uInt64;

	private static readonly UInt64Manager _uInt64Manager = new UInt64Manager(0uL);

	public UInt64Manager(ulong value)
	{
		_uInt64 = value;
	}

	public ulong GetUInt64()
	{
		return _uInt64;
	}

	public static UInt64Manager Create(ulong value)
	{
		return new UInt64Manager(value);
	}

	public static UInt64Manager GetInstance()
	{
		return _uInt64Manager;
	}

	public static UInt64Manager operator +(UInt64Manager uInt64Manager, UInt64Manager uInt64Manager2)
	{
		return new UInt64Manager(uInt64Manager.GetUInt64() + uInt64Manager2.GetUInt64());
	}

	public static UInt64Manager operator -(UInt64Manager uInt64Manager, UInt64Manager uInt64Manager2)
	{
		return new UInt64Manager((uInt64Manager.GetUInt64() >= uInt64Manager2.GetUInt64()) ? (uInt64Manager.GetUInt64() - uInt64Manager2.GetUInt64()) : 0uL);
	}

	public bool Equals(UInt64Manager uInt64Manager)
	{
		if (uInt64Manager != null)
		{
			return GetUInt64() == uInt64Manager.GetUInt64();
		}
		return false;
	}

	bool IEquatable<UInt64Manager>.Equals(UInt64Manager uInt64Manager)
	{

		return this.Equals(uInt64Manager);
	}

	public override bool Equals(object value)
	{
		if (value is UInt64Manager uInt64Manager)
		{
			return Equals(uInt64Manager);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return GetUInt64().GetHashCode();
	}

	public override string ToString()
	{
		return GetUInt64().ToString();
	}
}
