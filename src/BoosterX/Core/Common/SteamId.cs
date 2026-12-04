using System;
using System.Globalization;

namespace BoosterX.Core;

internal readonly struct SteamId : IEquatable<SteamId>, IComparable<SteamId>
{
	public static readonly SteamId SteamId2 = new SteamId(0uL);

	public readonly ulong Length;

	public SteamId(ulong value)
	{
		Length = value;
	}

	public static SteamId Create(ulong value)
	{
		return new SteamId(value);
	}

	public static SteamId CreateUInt32(uint value, NameKind4 nameKind4, BoosterXOptionKind40 boosterXOptionKind40)
	{
		long num = value;
		ulong num2 = (ulong)nameKind4 << 56;
		ulong num3 = (ulong)boosterXOptionKind40 << 52;
		return Create((ulong)num | num2 | num3);
	}

	public NameKind4 GetNameKind4()
	{
		return (NameKind4)(Length >> 56);
	}

	public BoosterXOptionKind40 GetBoosterXOptionKind40()
	{
		return (BoosterXOptionKind40)((byte)(Length >> 52) & 0xFu);
	}

	public uint CalculateValue()
	{
		return (uint)(Length << 32 >> 32);
	}

	public uint CalculateValue2()
	{
		return (uint)(Length << 32 >> 33);
	}

	public string GetText()
	{
		return "STEAM_" + ((byte)GetNameKind4()).ToString(CultureInfo.InvariantCulture) + ":" + ((byte)(Length << 63 >> 63)).ToString(CultureInfo.InvariantCulture) + ":" + CalculateValue2().ToString(CultureInfo.InvariantCulture);
	}

	public string GetText2()
	{
		return $"[{GetBoosterXOptionKind40().ResolveChar()}:1:{CalculateValue().ToString(CultureInfo.InvariantCulture)}]";
	}

	public string GetText3()
	{
		return string.Format("{0}/profiles/{1}", "https://steamcommunity.com", Length);
	}

	public string GetText4()
	{
		return "https://steamcommunity.com/profiles/" + GetText2();
	}

	public override string ToString()
	{
		return GetText2();
	}

	public bool Equals(SteamId steamId)
	{
		return Length == steamId.Length;
	}

	bool IEquatable<SteamId>.Equals(SteamId steamId)
	{

		return this.Equals(steamId);
	}

	public int CompareTo(SteamId steamId)
	{
		return Length.CompareTo(steamId.Length);
	}

	int IComparable<SteamId>.CompareTo(SteamId steamId)
	{

		return this.CompareTo(steamId);
	}

	public override bool Equals(object value)
	{
		if (value is SteamId steamId)
		{
			return Equals(steamId);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return Length.GetHashCode();
	}

	public static bool operator ==(SteamId steamId, SteamId steamId2)
	{
		return steamId.Equals(steamId2);
	}

	public static bool operator !=(SteamId steamId, SteamId steamId2)
	{
		return !steamId.Equals(steamId2);
	}
}
