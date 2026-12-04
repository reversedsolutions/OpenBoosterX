using System;
using System.Runtime.InteropServices;

namespace PIManagerX;

internal struct WINTRUST_DATA : IDisposable
{
	public uint cbStruct;

	public IntPtr pPolicyCallbackData;

	public IntPtr pSIPCallbackData;

	public UiChoice dwUIChoice;

	public RevocationCheckFlags fdwRevocationChecks;

	public UnionChoice dwUnionChoice;

	public IntPtr pInfoStruct;

	public StateAction dwStateAction;

	public IntPtr hWVTStateData;

	private IntPtr pwszURLReference;

	public TrustProviderFlags dwProvFlags;

	public UIContext dwUIContext;

	public WINTRUST_DATA(WINTRUST_FILE_INFO fileInfo)
	{
		cbStruct = (uint)Marshal.SizeOf<WINTRUST_DATA>();
		pPolicyCallbackData = IntPtr.Zero;
		pSIPCallbackData = IntPtr.Zero;
		dwUIChoice = UiChoice.NoUI;
		fdwRevocationChecks = RevocationCheckFlags.None;
		dwUnionChoice = UnionChoice.File;
		pInfoStruct = Marshal.AllocHGlobal(Marshal.SizeOf<WINTRUST_FILE_INFO>());
		Marshal.StructureToPtr(fileInfo, pInfoStruct, fDeleteOld: false);
		dwStateAction = StateAction.Ignore;
		hWVTStateData = IntPtr.Zero;
		pwszURLReference = IntPtr.Zero;
		dwProvFlags = TrustProviderFlags.Safer;
		dwUIContext = UIContext.Execute;
	}

	public void Dispose()
	{
		if (dwUnionChoice == UnionChoice.File && pInfoStruct != IntPtr.Zero)
		{
			Marshal.PtrToStructure<WINTRUST_FILE_INFO>(pInfoStruct).Dispose();
			Marshal.DestroyStructure<WINTRUST_FILE_INFO>(pInfoStruct);
			Marshal.FreeHGlobal(pInfoStruct);
			pInfoStruct = IntPtr.Zero;
		}
	}
}
