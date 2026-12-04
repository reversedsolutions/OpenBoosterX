using System;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;

namespace PIManagerX;

public static class AuthenticodeVerifier
{
	public sealed class SignatureResult
	{
		public bool IsSigned { get; set; }

		public string SignerSubject { get; set; }

		public string Failure { get; set; }

		public int StatusCode { get; set; }
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	private struct WinTrustFileInfo
	{
		public uint cbStruct;

		public IntPtr pcwszFilePath;

		public IntPtr hFile;

		public IntPtr pgKnownSubject;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	private struct WinTrustData
	{
		public uint cbStruct;

		public IntPtr pPolicyCallbackData;

		public IntPtr pSIPClientData;

		public uint dwUIChoice;

		public uint fdwRevocationChecks;

		public uint dwUnionChoice;

		public IntPtr pFile;

		public uint dwStateAction;

		public IntPtr hWVTStateData;

		public IntPtr pwszURLReference;

		public uint dwProvFlags;

		public uint dwUIContext;
	}

	private static readonly Guid WinTrustActionGenericVerifyV2 = new Guid("00AAC56B-CD44-11d0-8CC2-00C04FC295EE");

	private const uint WTD_UI_NONE = 2u;

	private const uint WTD_REVOKE_NONE = 0u;

	private const uint WTD_CHOICE_FILE = 1u;

	private const uint WTD_STATEACTION_VERIFY = 1u;

	private const uint WTD_STATEACTION_CLOSE = 2u;

	private const uint WTD_REVOCATION_CHECK_NONE = 16u;

	private const uint WTD_CACHE_ONLY_URL_RETRIEVAL = 4096u;

	private const uint TRUST_E_NOSIGNATURE = 2148204800u;

	private const uint TRUST_E_SUBJECT_FORM_UNKNOWN = 2148204547u;

	private const uint TRUST_E_PROVIDER_UNKNOWN = 2148204545u;

	private const int TRUST_E_EXPLICIT_DISTRUST = -2146762479;

	public static SignatureResult Verify(string path)
	{
		SignatureResult signatureResult = new SignatureResult();
		IntPtr intPtr = IntPtr.Zero;
		IntPtr intPtr2 = IntPtr.Zero;
		try
		{
			intPtr = Marshal.StringToCoTaskMemUni(path);
			WinTrustFileInfo winTrustFileInfo = default(WinTrustFileInfo);
			winTrustFileInfo.cbStruct = (uint)Marshal.SizeOf<WinTrustFileInfo>();
			winTrustFileInfo.pcwszFilePath = intPtr;
			winTrustFileInfo.hFile = IntPtr.Zero;
			winTrustFileInfo.pgKnownSubject = IntPtr.Zero;
			WinTrustFileInfo structure = winTrustFileInfo;
			intPtr2 = Marshal.AllocHGlobal(Marshal.SizeOf<WinTrustFileInfo>());
			Marshal.StructureToPtr(structure, intPtr2, fDeleteOld: false);
			WinTrustData winTrustData = default(WinTrustData);
			winTrustData.cbStruct = (uint)Marshal.SizeOf<WinTrustData>();
			winTrustData.pPolicyCallbackData = IntPtr.Zero;
			winTrustData.pSIPClientData = IntPtr.Zero;
			winTrustData.dwUIChoice = 2u;
			winTrustData.fdwRevocationChecks = 0u;
			winTrustData.dwUnionChoice = 1u;
			winTrustData.pFile = intPtr2;
			winTrustData.dwStateAction = 1u;
			winTrustData.hWVTStateData = IntPtr.Zero;
			winTrustData.pwszURLReference = IntPtr.Zero;
			winTrustData.dwProvFlags = 4112u;
			winTrustData.dwUIContext = 0u;
			WinTrustData trustData = winTrustData;
			int num2;
			try
			{
				num2 = (signatureResult.StatusCode = WinVerifyTrust(IntPtr.Zero, WinTrustActionGenericVerifyV2, ref trustData));
			}
			finally
			{
				trustData.dwStateAction = 2u;
				WinVerifyTrust(IntPtr.Zero, WinTrustActionGenericVerifyV2, ref trustData);
			}
			signatureResult.IsSigned = num2 == 0;
			if (!signatureResult.IsSigned)
			{
				signatureResult.Failure = Describe(num2);
				return signatureResult;
			}
			signatureResult.SignerSubject = ReadSignerSubject(path, out var failure);
			if (signatureResult.SignerSubject == null)
			{
				signatureResult.IsSigned = false;
				signatureResult.Failure = failure ?? "The signer certificate could not be read.";
			}
			return signatureResult;
		}
		catch (Exception ex)
		{
			signatureResult.IsSigned = false;
			signatureResult.Failure = ex.GetType().Name + ": " + ex.Message;
			return signatureResult;
		}
		finally
		{
			if (intPtr2 != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(intPtr2);
			}
			if (intPtr != IntPtr.Zero)
			{
				Marshal.FreeCoTaskMem(intPtr);
			}
		}
	}

	private static string ReadSignerSubject(string path, out string failure)
	{
		failure = null;
		try
		{
			using X509Certificate certificate = X509Certificate.CreateFromSignedFile(path);
			using X509Certificate2 x509Certificate = new X509Certificate2(certificate);
			return x509Certificate.Subject;
		}
		catch (Exception ex)
		{
			failure = "Reading the signer certificate failed: " + ex.GetType().Name;
			return null;
		}
	}

	private static string Describe(int status)
	{
		uint num = (uint)status;
		switch (num)
		{
		case 2148204800u:
			return "The file is not signed.";
		case 2148204545u:
		case 2148204547u:
			return "The signature format is not recognised.";
		default:
			if (status == -2146762479)
			{
				return "The signature is explicitly distrusted.";
			}
			return "WinVerifyTrust reported 0x" + num.ToString("X8") + ".";
		}
	}

	[DllImport("wintrust.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
	private static extern int WinVerifyTrust(IntPtr windowHandle, [MarshalAs(UnmanagedType.LPStruct)] Guid actionId, [In][Out] ref WinTrustData trustData);
}
