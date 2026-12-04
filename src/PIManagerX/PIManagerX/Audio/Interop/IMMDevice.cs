using System;
using System.Runtime.InteropServices;

namespace PIManagerX.Audio.Interop;

[ComImport]
[Guid("D666063F-1587-4E43-81F1-B948E807363F")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IMMDevice
{
	[PreserveSig]
	int Activate(ref Guid interfaceId, ClsContext context, IntPtr activationParameters, [MarshalAs(UnmanagedType.IUnknown)] out object instance);

	[PreserveSig]
	int OpenPropertyStore(int storageAccessMode, out IPropertyStore properties);

	[PreserveSig]
	int GetId([MarshalAs(UnmanagedType.LPWStr)] out string id);

	[PreserveSig]
	int GetState(out uint state);
}
