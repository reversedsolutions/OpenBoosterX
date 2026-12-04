using System.Collections.Generic;

namespace BoosterX.Core;

internal static class CoreUtility4
{
	public static UInt64Manager ResolveUInt64Manager(this IEnumerable<UInt64Manager> items)
	{
		ulong num = 0uL;
		foreach (UInt64Manager item in items)
		{
			if (item != null)
			{
				num += item.GetUInt64();
			}
		}
		return new UInt64Manager(num);
	}
}
