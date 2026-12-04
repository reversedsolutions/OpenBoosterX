using System;
using System.Runtime.InteropServices;

namespace PIManagerX.Audio.Interop;

internal static class CoreAudioInterop
{
	internal static readonly Guid AudioClientId = new Guid("1CB9AD4C-DBFA-4C32-B178-C2F568A703B2");

	internal static readonly Guid AudioClient3Id = new Guid("7ED4EE07-8E67-4CD4-8C1A-2B7A5987AD42");

	internal static readonly Guid AudioEndpointVolumeId = new Guid("5CDF2C82-841E-4546-9722-0CF74078229A");

	internal static readonly Guid AudioEffectsManagerId = new Guid("4460B3AE-4B44-4527-8676-7548A8ACD260");

	internal static void ThrowIfFailed(int result, string operation)
	{
		if (result < 0)
		{
			throw new COMException(operation, result);
		}
	}

	internal static void Release(object instance)
	{
		if (instance != null && Marshal.IsComObject(instance))
		{
			Marshal.FinalReleaseComObject(instance);
		}
	}
}
