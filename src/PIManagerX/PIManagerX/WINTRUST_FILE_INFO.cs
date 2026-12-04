using System;
using System.Runtime.InteropServices;

namespace PIManagerX;

internal struct WINTRUST_FILE_INFO : IDisposable
{
	public uint cbStruct;

	[MarshalAs(UnmanagedType.LPTStr)]
	public string pcwszFilePath;

	public IntPtr hFile;

	public IntPtr pgKnownSubject;

	public WINTRUST_FILE_INFO(string fileName, Guid subject)
	{
		cbStruct = (uint)Marshal.SizeOf<WINTRUST_FILE_INFO>();
		pcwszFilePath = fileName;
		hFile = IntPtr.Zero;
		if (subject != Guid.Empty)
		{
			pgKnownSubject = Marshal.AllocHGlobal(Marshal.SizeOf<Guid>());
			Marshal.StructureToPtr(subject, pgKnownSubject, fDeleteOld: false);
		}
		else
		{
			pgKnownSubject = IntPtr.Zero;
		}
	}

	public void Dispose()
	{
		if (pgKnownSubject != IntPtr.Zero)
		{
			Marshal.DestroyStructure<Guid>(pgKnownSubject);
			Marshal.FreeHGlobal(pgKnownSubject);
			pgKnownSubject = IntPtr.Zero;
		}
	}
}
