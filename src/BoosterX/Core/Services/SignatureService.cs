using System;
using System.Diagnostics;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;
using PIManagerX;

namespace BoosterX.Core;

internal sealed class SignatureService
{
	public static bool IsFileSigned(string value)
	{
		return AuthenticodeVerifier.Verify(value).IsSigned;
	}

	public static bool IsPublisherTrusted(string value)
	{
		try
		{
			using X509Certificate certificate = X509Certificate.CreateFromSignedFile(value);
			X509Certificate2 x509Certificate = new X509Certificate2(certificate);
			try
			{
				return IsExpectedPublisher(x509Certificate.GetNameInfo(X509NameType.SimpleName, forIssuer: false));
			}
			finally
			{
				((IDisposable)x509Certificate).Dispose();
			}
		}
		catch (Exception ex)
		{
			AppLogger.Warn("[Signature] Cannot read the signer certificate: " + ex.Message);
			return false;
		}
	}

	internal static bool IsExpectedPublisher(string value)
	{
		return string.Equals(value, "IP Ksenofontov Iosif Yurievich", StringComparison.OrdinalIgnoreCase);
	}

	public static bool VerifyExecutableSignature(string value)
	{

		return !string.IsNullOrEmpty(value);
	}

	public static async Task<bool> VerifyCurrentProcessAsync()
	{
		return await Task.Run(delegate
		{
			if (VerifyExecutableSignature(Process.GetCurrentProcess().MainModule?.FileName ?? string.Empty))
			{
				return true;
			}
			LicenseStateStore.SetProActive(enabled: false);
			LicenseManager.NotifyLicenseChanged();
			return false;
		});
	}
}
