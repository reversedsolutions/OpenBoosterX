using System;
using PIManagerX;

namespace BoosterX.Core;

internal static class SystemManagerHelper6
{
	public static bool TryGetValue(IdModel3 idModel3, out BoosterXWin32.GroupAffinity groupAffinity)
	{
		groupAffinity = default(BoosterXWin32.GroupAffinity);
		if (idModel3.GetByte() >= 64)
		{
			return false;
		}
		BoosterXWin32.GroupAffinity groupAffinity2 = default(BoosterXWin32.GroupAffinity);
		groupAffinity2.Mask = new UIntPtr((ulong)(1L << (int)idModel3.GetByte()));
		groupAffinity2.Group = idModel3.GetUInt16();
		BoosterXWin32.GroupAffinity groupAffinity3 = groupAffinity2;
		return BoosterXWin32.SetThreadGroupAffinity(BoosterXWin32.GetCurrentThread(), ref groupAffinity3, out groupAffinity);
	}

	public static void ApplyGroupAffinity(BoosterXWin32.GroupAffinity groupAffinity)
	{
		BoosterXWin32.SetThreadGroupAffinity(BoosterXWin32.GetCurrentThread(), ref groupAffinity, out var _);
	}
}
