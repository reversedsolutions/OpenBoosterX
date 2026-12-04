using System;
using System.IO;
using System.Text;
using BoosterX.Core;
using BoosterX.Internal.Json;
using BoosterX.Modules.AppFeatures.Modules.StoreX;
using PIManagerX;

namespace BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

internal sealed class StresserXService2
{
	private static readonly object _syncRoot = new object();

	private readonly string _name;

	private readonly Func<string, byte[]> _factory;

	private readonly Func<string, CoreItem39> _factory2;

	private readonly bool _isEnabled;

	internal StresserXService2(string value = null, Func<string, byte[]> selector = null, Func<string, CoreItem39> selector2 = null, bool flag3 = true, bool flag4 = false)
	{
		_isEnabled = flag4;
		_factory = selector ?? new Func<string, byte[]>(ResolveByte);
		_factory2 = selector2 ?? new Func<string, CoreItem39>(CreateCoreItem39);
		_name = null;
	}

	private bool Validate()
	{
		return true;
	}

	private bool Validate2()
	{
		return false;
	}

	private static string GetText()
	{
		return "9F5017A8F79430B85A8F534CB65061A93650583C5F42CC8909B5ABF9FE86637D";
	}

	internal static string GetText2()
	{
		return Path.Combine(DisabledDevicesService.Text9, "AmdPboTuner", "StresserX");
	}

	internal DevelopmentUnsignedService GetDevelopmentUnsignedService()
	{
		if (!string.IsNullOrWhiteSpace(_name))
		{
			return ResolveDevelopmentUnsignedService(_name);
		}
		if (!Validate())
		{
			return GetDevelopmentUnsignedService2();
		}
		return GetDevelopmentUnsignedService3();
	}

	private static DevelopmentUnsignedService GetDevelopmentUnsignedService2()
	{
		return DevelopmentUnsignedService.Create(AvailableMode2.PackageNotImported, "This BoosterX build contains no signed StresserX package. Import a signed StresserX.exe with scripts/Import-StresserXPackage.ps1 and rebuild. The in-process workload remains available only as an explicit legacy selection.", null);
	}

	private DevelopmentUnsignedService GetDevelopmentUnsignedService3()
	{
		string text;
		try
		{
			text = FormatText(null);
		}
		catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException || ex is InvalidDataException) ? 1 : 0) != 0)
		{
			return DevelopmentUnsignedService.Create(AvailableMode2.EnvironmentInvalid, "The worker package directory could not be prepared: " + ex.Message, null);
		}
		Path.Combine(text, "StresserX.exe");
		Path.Combine(text, "stresserx-package.json");
		try
		{
			byte[] array = _factory("BoosterX.Resources.Embedded.StresserX.StresserX.exe");
			if (array == null || array.Length == 0)
			{
				return DevelopmentUnsignedService.Create(AvailableMode2.PackageMissing, "The embedded StresserX executable resource is missing. Import a signed worker before packaging this build.", text);
			}
			byte[] array2 = _factory("BoosterX.Resources.Embedded.StresserX.stresserx-package.json");
			if (array2 == null || array2.Length == 0)
			{
				return DevelopmentUnsignedService.Create(AvailableMode2.PackageMissing, "The embedded StresserX package manifest is missing.", text);
			}
			DevelopmentUnsignedModel developmentUnsignedModel = ResolveDevelopmentUnsignedModel(array2);
			if (developmentUnsignedModel == null)
			{
				return DevelopmentUnsignedService.Create(AvailableMode2.IntegrityFailure, "The embedded StresserX package manifest could not be read.", text);
			}
			string text2 = CryptoHelper9.ComputeHash(new MemoryStream(array));
			if (!ValidateString(text2, developmentUnsignedModel.Sha256))
			{
				return DevelopmentUnsignedService.Create(AvailableMode2.IntegrityFailure, "The embedded StresserX executable does not match the hash recorded at import.", text);
			}
			if (!Validate())
			{
				return DevelopmentUnsignedService.Create(AvailableMode2.PackageNotImported, "No signed StresserX package has been imported into this build.", text);
			}
			if (developmentUnsignedModel.DevelopmentUnsigned != Validate2())
			{
				return DevelopmentUnsignedService.Create(AvailableMode2.SignatureInvalid, "Development package policy does not match this build.", text);
			}
			if (!ValidateString(GetText(), developmentUnsignedModel.Sha256) && !_isEnabled)
			{
				return DevelopmentUnsignedService.Create(AvailableMode2.IntegrityFailure, "The embedded StresserX executable does not match the hash recorded at import.", text);
			}
			if (!Validate2() && !_isEnabled && !ValidateString(developmentUnsignedModel.SignerSubject, "E=pro@boosterx.ru, CN=IP Ksenofontov Iosif Yurievich, O=IP Ksenofontov Iosif Yurievich, L=Churapcha, S=Republic of Sakha (Yakutia), C=RU"))
			{
				return DevelopmentUnsignedService.Create(AvailableMode2.SignatureInvalid, "The embedded package manifest records a different signer than this build expects.", text);
			}
			string value = Path.Combine(text, FormatTextString(text2));
			value = FormatText(value);
			string text3 = Path.Combine(value, "StresserX.exe");
			DeletePath(text3, array, text2, text);
			string text4 = CryptoHelper9.FormatText(text3);
			if (!ValidateString(text4, text2))
			{
				return DevelopmentUnsignedService.Create(AvailableMode2.IntegrityFailure, "The extracted StresserX executable failed hash verification after writing.", value);
			}
			CoreItem39 coreItem = _factory2(text3);
			if (!coreItem.GetFlag())
			{
				return DevelopmentUnsignedService.Create(AvailableMode2.SignatureInvalid, "The extracted StresserX executable is not validly signed: " + coreItem.GetText2(), value);
			}
			if (!string.IsNullOrWhiteSpace(developmentUnsignedModel.SignerSubject) && !string.Equals(coreItem.GetText(), developmentUnsignedModel.SignerSubject, StringComparison.Ordinal))
			{
				return DevelopmentUnsignedService.Create(AvailableMode2.SignatureInvalid, "The extracted StresserX executable is signed by '" + coreItem.GetText() + "' but the package was imported as '" + developmentUnsignedModel.SignerSubject + "'.", value);
			}
			DevelopmentUnsignedService developmentUnsignedService = new DevelopmentUnsignedService();
			developmentUnsignedService.SetAvailableMode2(Validate2() ? AvailableMode2.AvailableDevelopment : AvailableMode2.Available);
			developmentUnsignedService.SetText6("Embedded");
			developmentUnsignedService.SetText7(text2);
			developmentUnsignedService.SetText8(text4);
			developmentUnsignedService.SetText2(value);
			developmentUnsignedService.SetTextString(text3);
			developmentUnsignedService.SetText3(text2);
			developmentUnsignedService.SetText4(developmentUnsignedModel.WorkerVersion);
			developmentUnsignedService.SetText5(developmentUnsignedModel.KernelSet);
			return developmentUnsignedService;
		}
		catch (Exception ex2) when (((ex2 is IOException || ex2 is UnauthorizedAccessException || ex2 is InvalidDataException || ex2 is BoosterXException3) ? 1 : 0) != 0)
		{
			return DevelopmentUnsignedService.Create(AvailableMode2.EnvironmentInvalid, "StresserX package validation failed: " + ex2.Message, text);
		}
	}

	private DevelopmentUnsignedService ResolveDevelopmentUnsignedService(string value)
	{
		if (!Path.IsPathRooted(value))
		{
			return DevelopmentUnsignedService.Create(AvailableMode2.DevelopmentOverrideInvalid, "STRESSERX_WORKER_PATH must be an absolute path.", null);
		}
		string fullPath;
		try
		{
			fullPath = Path.GetFullPath(value);
		}
		catch (Exception ex)
		{
			return DevelopmentUnsignedService.Create(AvailableMode2.DevelopmentOverrideInvalid, "STRESSERX_WORKER_PATH is not a valid path: " + ex.Message, null);
		}
		if (!string.Equals(Path.GetFileName(fullPath), "StresserX.exe", StringComparison.OrdinalIgnoreCase))
		{
			return DevelopmentUnsignedService.Create(AvailableMode2.DevelopmentOverrideInvalid, "STRESSERX_WORKER_PATH must point at StresserX.exe.", null);
		}
		if (!File.Exists(fullPath))
		{
			return DevelopmentUnsignedService.Create(AvailableMode2.DevelopmentOverrideInvalid, "The development override points at a file that does not exist: " + fullPath, null);
		}
		string text = CryptoHelper9.FormatText(fullPath);
		DevelopmentUnsignedService developmentUnsignedService = new DevelopmentUnsignedService();
		developmentUnsignedService.SetAvailableMode2(AvailableMode2.AvailableDevelopment);
		developmentUnsignedService.SetText6("DevelopmentOverride");
		developmentUnsignedService.SetText2(Path.GetDirectoryName(fullPath));
		developmentUnsignedService.SetTextString(fullPath);
		developmentUnsignedService.SetText3(text);
		developmentUnsignedService.SetText4("development");
		developmentUnsignedService.SetText5("ks3");
		return developmentUnsignedService;
	}

	private static string FormatText(string value)
	{
		return CryptoHelper9.EnsureDirectory(value ?? GetText2());
	}

	private static string FormatTextString(string value)
	{
		if (!string.IsNullOrWhiteSpace(value) && value.Length >= 16)
		{
			return value.Substring(0, 16);
		}
		return "unknown";
	}

	private static void DeletePath(string value, byte[] bytes, string text2, string text3)
	{
		if (File.Exists(value))
		{
			RunAction(value);
			if (ValidateString(CryptoHelper9.FormatText(value), text2))
			{
				return;
			}
		}
		string text4 = value + "." + Guid.NewGuid().ToString("N") + ".tmp";
		try
		{
			FileStream fileStream = new FileStream(text4, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, FileOptions.WriteThrough);
			try
			{
				fileStream.Write(bytes, 0, bytes.Length);
				fileStream.Flush(flushToDisk: true);
			}
			finally
			{
				((IDisposable)fileStream).Dispose();
			}
			if (!ValidateString(CryptoHelper9.FormatText(text4), text2))
			{
				throw new InvalidDataException("Extracted StresserX resource failed SHA-256 verification before install.");
			}
			RunAction(text3);
			if (File.Exists(value))
			{
				File.Replace(text4, value, null, ignoreMetadataErrors: true);
			}
			else
			{
				File.Move(text4, value);
			}
		}
		finally
		{
			if (File.Exists(text4))
			{
				File.Delete(text4);
			}
		}
	}

	private static void RunAction(string value)
	{
		if ((File.GetAttributes(value) & FileAttributes.ReparsePoint) != 0)
		{
			throw new InvalidDataException("Reparse points are not allowed for the worker package: " + value);
		}
	}

	private static bool ValidateString(string value, string text)
	{
		return CryptoHelper9.Matches(value, text);
	}

	internal static DevelopmentUnsignedModel ResolveDevelopmentUnsignedModel(byte[] bytes)
	{
		MemoryStream memoryStream = new MemoryStream(bytes);
		try
		{
			StreamReader streamReader = new StreamReader(memoryStream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
			try
			{
				return JsonConvert.DeserializeObject<DevelopmentUnsignedModel>(streamReader.ReadToEnd());
			}
			finally
			{
				((IDisposable)streamReader).Dispose();
			}
		}
		finally
		{
			((IDisposable)memoryStream).Dispose();
		}
	}

	private static byte[] ResolveByte(string value)
	{
		using Stream stream = typeof(StresserXService2).Assembly.GetManifestResourceStream(value);
		if (stream != null)
		{
			using (MemoryStream memoryStream = new MemoryStream())
			{
				stream.CopyTo(memoryStream);
				return memoryStream.ToArray();
			}
		}
		return null;
	}

	private static CoreItem39 CreateCoreItem39(string value)
	{
		AuthenticodeVerifier.SignatureResult signatureResult = AuthenticodeVerifier.Verify(value);
		return new CoreItem39(signatureResult.IsSigned, signatureResult.SignerSubject, signatureResult.Failure);
	}

	private static string GetText3()
	{
		return null;
	}
}
