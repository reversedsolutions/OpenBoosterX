using System;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;

namespace PIManagerX;

public class SigTools
{
	public static uint WinVerifyTrust(string fileName)
	{
		Guid structure = new Guid("{00AAC56B-CD44-11d0-8CC2-00C04FC295EE}");
		using WINTRUST_FILE_INFO fileInfo = new WINTRUST_FILE_INFO(fileName, Guid.Empty);
		using UnmanagedPointer unmanagedPointer = new UnmanagedPointer(Marshal.AllocHGlobal(Marshal.SizeOf<Guid>()), AllocMethod.HGlobal);
		using UnmanagedPointer unmanagedPointer2 = new UnmanagedPointer(Marshal.AllocHGlobal(Marshal.SizeOf<WINTRUST_DATA>()), AllocMethod.HGlobal);
		WINTRUST_DATA structure2 = new WINTRUST_DATA(fileInfo);
		structure2.dwProvFlags |= TrustProviderFlags.RevocationCheckNone;
		Marshal.StructureToPtr(structure, unmanagedPointer, fDeleteOld: false);
		Marshal.StructureToPtr(structure2, unmanagedPointer2, fDeleteOld: false);
		return PManagerX.WinVerifyTrust(IntPtr.Zero, unmanagedPointer, unmanagedPointer2);
	}

	public static bool IsTrusted(string fileName)
	{
		return WinVerifyTrust(fileName) == 0;
	}

	public static bool IsCodeSigned(string fileName)
	{
		X509Certificate x509Certificate;
		try
		{
			x509Certificate = X509Certificate.CreateFromSignedFile(fileName);
		}
		catch
		{
			return false;
		}
		using (x509Certificate)
		{
			X509Certificate2 x509Certificate2 = new X509Certificate2(x509Certificate.Handle);
			if (x509Certificate2 == null)
			{
				return false;
			}
			if (!x509Certificate2.Subject.Contains("IP Ksenofontov Iosif Yurievich"))
			{
				return false;
			}
			using X509Chain x509Chain = new X509Chain
			{
				ChainPolicy = 
				{
					RevocationMode = X509RevocationMode.NoCheck,
					RevocationFlag = X509RevocationFlag.ExcludeRoot,
					VerificationFlags = X509VerificationFlags.NoFlag
				}
			};
			return x509Chain.Build(x509Certificate2);
		}
	}
}
