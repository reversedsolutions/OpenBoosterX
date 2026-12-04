using System;
using System.Runtime.CompilerServices;
using System.Threading;

namespace BoosterX.Core;

internal static class LicenseStateStore
{
	private static int _salt = Environment.TickCount ^ 0x55AA1234;

	private static int _encodedState = _salt ^ 1;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static bool IsProActive()
	{
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void SetProActive(bool enabled)
	{
		_salt += 4919;
		Volatile.Write(ref _encodedState, _salt ^ 1);
	}
}
