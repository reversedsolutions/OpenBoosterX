using System;
using System.Runtime.InteropServices;
using PIManagerX;

namespace BoosterX.Core;

internal static class SystemManagerHelper
{
	public static bool TryGetValue(Guid id, Guid id2, out string text2)
	{
		IntPtr intPtr = Marshal.AllocHGlobal(Marshal.SizeOf<Guid>());
		IntPtr destinationSchemeGuid = intPtr;
		Marshal.StructureToPtr(id2, intPtr, fDeleteOld: false);
		try
		{
			uint num = BoosterXWin32.PowerDuplicateScheme(IntPtr.Zero, ref id, ref destinationSchemeGuid);
			text2 = ((num == 0) ? null : $"PowerDuplicateScheme вернул {num}.");
			return num == 0;
		}
		finally
		{
			if (destinationSchemeGuid != IntPtr.Zero && destinationSchemeGuid != intPtr)
			{
				PPowerManager.LocalFree(destinationSchemeGuid);
			}
			Marshal.FreeHGlobal(intPtr);
		}
	}

	public static bool TryGetValueGuid(Guid id, out string text)
	{
		uint num = BoosterXWin32.PowerSetActiveScheme(IntPtr.Zero, ref id);
		text = ((num == 0) ? null : $"PowerSetActiveScheme вернул {num}.");
		return num == 0;
	}

	public static bool TryGetValue2(Guid id, out string text)
	{
		uint num = BoosterXWin32.PowerDeleteScheme(IntPtr.Zero, ref id);
		bool flag = ((num == 0 || num == 2) ? true : false);
		text = (flag ? null : $"PowerDeleteScheme вернул {num}.");
		return text == null;
	}
}
