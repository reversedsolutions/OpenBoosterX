using System;
using System.Runtime.InteropServices;

namespace PIManagerX.Audio.Interop;

internal static class CoreAudioNativeMethods
{
	[DllImport("ole32.dll")]
	internal static extern int CoInitializeEx(IntPtr reserved, uint coInit);

	[DllImport("ole32.dll")]
	internal static extern void CoUninitialize();

	[DllImport("ole32.dll")]
	internal static extern void CoTaskMemFree(IntPtr pointer);

	[DllImport("ole32.dll")]
	internal static extern int PropVariantClear(ref PropVariant value);
}
