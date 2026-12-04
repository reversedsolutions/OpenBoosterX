using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;
using System.Security;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Core;
using BoosterX.Internal.Json;

namespace BoosterX.Modules.AppFeatures.Modules.Bios;

public sealed class UEFIExtractService
{
	private sealed class SubEntry
	{
		private readonly byte[] __byte;

		private readonly byte[] _byte2;

		public SubEntry(byte[] bytes, byte[] bytes2)
		{
			__byte = bytes;
			_byte2 = bytes2;
		}

		public byte[] GetByte()
		{
			return __byte;
		}

		public byte[] GetByte2()
		{
			return _byte2;
		}
	}

	private static readonly HashSet<string> __set = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { ".bin", ".bio", ".cap", ".efi", ".fd", ".img", ".rom", ".zip" };

	public async Task<ErrorMessageModel5> ResolveErrorMessageModel5Async(string value, CancellationToken cancellationToken)
	{
		return await ResolveErrorMessageModel5Async2(value, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task<ErrorMessageModel5> ResolveErrorMessageModel5AsyncString(string value, IsSupportedModel isSupportedModel, CancellationToken cancellationToken)
	{
		return await ResolveErrorMessageModel5Async2(value, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
	}

	private async Task<ErrorMessageModel5> ResolveErrorMessageModel5Async2(string value, CancellationToken cancellationToken)
	{
		string text = null;
		FileStreamManager fileStreamManager = null;
		try
		{
			string text2 = FormatText(value);
			SubEntry subEntry = CreateSubEntry();
			string text3 = null;
			string text4;
			if (string.Equals(Path.GetExtension(text2), ".zip", StringComparison.OrdinalIgnoreCase))
			{
				text = TryResolve(out fileStreamManager);
				text3 = await FormatTextAsyncString(text2, text, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				text4 = await FormatTextAsync(text3, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			}
			else
			{
				text4 = await FormatTextAsync(text2, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			}
			if (text == null)
			{
				text = TryResolve(out fileStreamManager);
			}
			if (text3 == null)
			{
				text3 = Path.Combine(text, "firmware.bin");
				await CleanupResourcesAsync(text2, text3, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			}
			string text5 = FormatTextString(ParsedProfileDebugHelper.GetString3(), "UEFIExtract.exe", subEntry.GetByte());
			string text6 = FormatTextString(ParsedProfileDebugHelper.GetString3(), "BoosterXIfrExtractor.exe", subEntry.GetByte2());
			using (BiosService.ComputeHash(text5, subEntry.GetByte()))
			{
				using (BiosService.ComputeHash(text6, subEntry.GetByte2()))
				{
					string text7 = Path.Combine(text, "schema.json");
					int num = await ProcessHelper2.BuildTextAsync(text5, new string[1] { text3 }, text, TimeSpan.FromSeconds(90.0), cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
					if (num != 0)
					{
						throw new InvalidDataException($"UEFIExtract rejected the firmware image (exit code {num}).");
					}
					CleanupResources(text, new string[3] { text3, text5, text6 });
					string text8 = await DeletePathAsync(text3 + ".dump", text, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
					string text9 = await FormatTextAsync(text8, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
					CleanupResources(text, new string[3] { text3, text5, text6 });
					int num2 = await ProcessHelper2.BuildTextAsync(text6, new string[4] { text8, "schema", text7, "en-US" }, text, TimeSpan.FromSeconds(120.0), cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
					if (num2 != 0)
					{
						throw new InvalidDataException($"IFRExtractor could not build a BIOS schema (exit code {num2}).");
					}
					CleanupResources(text, new string[3] { text3, text5, text6 });
					ResolveSchemaVersionModel5String(text7, text9);
					WriteFile(text7, text4);
					SchemaVersionModel5 schemaVersionModel = ResolveSchemaVersionModel5String(text7, text4);
					ErrorMessageModel5 errorMessageModel = new ErrorMessageModel5();
					errorMessageModel.SetFlag(enabled: true);
					errorMessageModel.SetSchemaVersionModel5(schemaVersionModel);
					return errorMessageModel;
				}
			}
		}
		catch (OperationCanceledException)
		{
			throw;
		}
		catch (Exception ex2)
		{
			AppLogger.Warn("[BIOS Schema] Firmware import failed: " + ex2.Message);
			return new ErrorMessageModel5
			{
				ErrorMessage = ex2.Message
			};
		}
		finally
		{
			fileStreamManager?.GetFileStream()?.Dispose();
			DeletePath(text);
		}
	}

	public SchemaVersionModel5 ResolveSchemaVersionModel5(IsSupportedModel isSupportedModel)
	{
		return null;
	}

	internal static string FormatText(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			throw new ArgumentException("Firmware path is required.", "value");
		}
		string fullPath = Path.GetFullPath(value);
		if (!File.Exists(fullPath))
		{
			throw new FileNotFoundException("Firmware file was not found.", fullPath);
		}
		if (!__set.Contains(Path.GetExtension(fullPath)) && !MatchPattern(Path.GetFileName(fullPath)))
		{
			throw new InvalidDataException("Unsupported firmware file extension.");
		}
		FileInfo fileInfo = new FileInfo(fullPath);
		if ((fileInfo.Attributes & FileAttributes.ReparsePoint) != 0)
		{
			throw new SecurityException("Firmware file cannot be a reparse point.");
		}
		if (fileInfo.Length < 65536L || fileInfo.Length > 268435456L)
		{
			throw new InvalidDataException($"Firmware size must be between {64L} KB and {256L} MB.");
		}
		return fullPath;
	}

	internal static SchemaVersionModel5 ResolveSchemaVersionModel5String(string value, string text)
	{
		FileInfo fileInfo = new FileInfo(value);
		if (fileInfo.Exists && fileInfo.Length != 0L && fileInfo.Length <= 67108864L)
		{
			FileStream fileStream = new FileStream(value, FileMode.Open, FileAccess.Read, FileShare.Read);
			SchemaVersionModel5 schemaVersionModel;
			try
			{
				StreamReader streamReader = new StreamReader(fileStream, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true), detectEncodingFromByteOrderMarks: true);
				try
				{
					TextReaderJsonTextReader textReaderJsonTextReader = new TextReaderJsonTextReader(streamReader);
					textReaderJsonTextReader.RunActionInt32(128);
					using TextReaderJsonTextReader textReaderJsonTextReader2 = textReaderJsonTextReader;
					schemaVersionModel = JsonSerializer.GetInstance2().Compute2<SchemaVersionModel5>(textReaderJsonTextReader2);
					if (textReaderJsonTextReader2.Validate())
					{
						throw new InvalidDataException("Firmware schema contains trailing JSON data.");
					}
				}
				finally
				{
					((IDisposable)streamReader).Dispose();
				}
			}
			finally
			{
				((IDisposable)fileStream).Dispose();
			}
			if (schemaVersionModel != null && schemaVersionModel.SchemaVersion == 1 && string.Equals(schemaVersionModel.FirmwareSha256, text, StringComparison.OrdinalIgnoreCase))
			{
				SchemaVersionModel5 schemaVersionModel2 = schemaVersionModel;
				if (schemaVersionModel2.FormSets == null)
				{
					schemaVersionModel2.FormSets = new List<KeyModel12>();
				}
				schemaVersionModel2 = schemaVersionModel;
				if (schemaVersionModel2.Forms == null)
				{
					schemaVersionModel2.Forms = new List<KeyModel17>();
				}
				schemaVersionModel2 = schemaVersionModel;
				if (schemaVersionModel2.References == null)
				{
					schemaVersionModel2.References = new List<KeyModel7>();
				}
				schemaVersionModel2 = schemaVersionModel;
				if (schemaVersionModel2.VarStores == null)
				{
					schemaVersionModel2.VarStores = new List<KeyModel11>();
				}
				schemaVersionModel2 = schemaVersionModel;
				if (schemaVersionModel2.Questions == null)
				{
					schemaVersionModel2.Questions = new List<KeyModel14>();
				}
				schemaVersionModel2 = schemaVersionModel;
				if (schemaVersionModel2.Conditions == null)
				{
					schemaVersionModel2.Conditions = new List<EffectModel>();
				}
				schemaVersionModel2 = schemaVersionModel;
				if (schemaVersionModel2.Diagnostics == null)
				{
					schemaVersionModel2.Diagnostics = new List<SeverityModel>();
				}
				if (schemaVersionModel.Questions.Count != 0 && schemaVersionModel.Questions.Count <= 200000)
				{
					AddEntry(schemaVersionModel.FormSets.Select((KeyModel12 keyModel1224) => keyModel1224.Key), "FormSet");
					AddEntry(schemaVersionModel.Forms.Select((KeyModel17 keyModel1725) => keyModel1725.Key), "Form");
					AddEntry(schemaVersionModel.Questions.Select((KeyModel14 keyModel1426) => keyModel1426.Key), "Question");
					AddEntry(schemaVersionModel.Conditions.Select((EffectModel effectModel27) => effectModel27.Id), "Condition");
					return schemaVersionModel;
				}
				throw new InvalidDataException("Firmware schema has an invalid question count.");
			}
			throw new InvalidDataException("Firmware schema identity validation failed.");
		}
		throw new InvalidDataException("Firmware schema output is missing or exceeds the size limit.");
	}

	private static void AddEntry(IEnumerable<string> items, string text)
	{
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		foreach (string item in items)
		{
			if (string.IsNullOrWhiteSpace(item) || !hashSet.Add(item))
			{
				throw new InvalidDataException("Firmware schema contains an invalid or duplicate " + text + " key.");
			}
		}
	}

	private static async Task<string> FormatTextAsync(string value, CancellationToken cancellationToken)
	{
		return await Task.Run(delegate
		{
			cancellationToken.ThrowIfCancellationRequested();
			FileStream fileStream = new FileStream(value, FileMode.Open, FileAccess.Read, FileShare.Read, 1048576, FileOptions.SequentialScan);
			try
			{
				using SHA256 sHA = SHA256.Create();
				return BuildText(sHA.ComputeHash(fileStream));
			}
			finally
			{
				((IDisposable)fileStream).Dispose();
			}
		}, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
	}

	private static async Task CleanupResourcesAsync(string value, string text, CancellationToken cancellationToken)
	{
		using FileStream fileStream = new FileStream(value, FileMode.Open, FileAccess.Read, FileShare.Read, 1048576, useAsync: true);
		using FileStream fileStream2 = new FileStream(text, FileMode.CreateNew, FileAccess.Write, FileShare.None, 1048576, useAsync: true);
		byte[] array = new byte[1048576];
		int count;
		while ((count = await fileStream.ReadAsync(array, 0, array.Length, cancellationToken).ConfigureAwait(continueOnCapturedContext: false)) > 0)
		{
			await fileStream2.WriteAsync(array, 0, count, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	private static async Task<string> FormatTextAsyncString(string value, string text, CancellationToken cancellationToken)
	{
		using ZipArchive zipArchive = ZipFile.OpenRead(value);
		if (zipArchive.Entries.Count > 2048)
		{
			throw new InvalidDataException("Firmware archive contains too many entries.");
		}
		List<System.IO.Compression.ZipArchiveEntry> list = zipArchive.Entries.Where((System.IO.Compression.ZipArchiveEntry zipArchiveEntr28) => zipArchiveEntr28.Length >= 65536L && zipArchiveEntr28.Length <= 268435456L && MatchPattern(zipArchiveEntr28.Name) && !Matches(zipArchiveEntr28.Name)).ToList();
		if (list.Count != 1)
		{
			throw new InvalidDataException("Firmware archive must contain exactly one supported BIOS image.");
		}
		string text2 = Path.Combine(text, "firmware.bin");
		System.IO.Compression.ZipArchiveEntry zipArchiveEntry = list[0];
		byte[] array = new byte[1048576];
		long num = 0L;
		using (Stream stream = zipArchiveEntry.Open())
		{
			using FileStream fileStream = new FileStream(text2, FileMode.CreateNew, FileAccess.Write, FileShare.None, array.Length, useAsync: true);
			int num2;
			while ((num2 = await stream.ReadAsync(array, 0, array.Length, cancellationToken).ConfigureAwait(continueOnCapturedContext: false)) > 0)
			{
				num = checked(num + num2);
				if (num > 268435456L)
				{
					throw new InvalidDataException("Extracted firmware exceeds the size limit.");
				}
				await fileStream.WriteAsync(array, 0, num2, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
		if (num != zipArchiveEntry.Length || num < 65536L)
		{
			throw new InvalidDataException("Firmware archive entry size validation failed.");
		}
		return text2;
	}

	internal static bool MatchPattern(string value)
	{
		string extension = Path.GetExtension(value);
		if ((!__set.Contains(extension) || string.Equals(extension, ".zip", StringComparison.OrdinalIgnoreCase) || string.Equals(extension, ".efi", StringComparison.OrdinalIgnoreCase)) && !Regex.IsMatch(value, "^[A-Z0-9_-]+\\.F\\d+[A-Z]?$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant))
		{
			return Regex.IsMatch(value, "^E[0-9A-F]{4}[AI]MSI\\.[0-9A-Z]{3,4}$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
		}
		return true;
	}

	private static bool Matches(string value)
	{
		if (value.StartsWith("MeFwUpdate_", StringComparison.OrdinalIgnoreCase))
		{
			return string.Equals(Path.GetExtension(value), ".bin", StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	internal static async Task<string> DeletePathAsync(string value, string text, CancellationToken cancellationToken)
	{
		string fullPath = Path.GetFullPath(value);
		string value31 = Path.GetFullPath(text).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
		if (fullPath.StartsWith(value31, StringComparison.OrdinalIgnoreCase) && Directory.Exists(fullPath) && (new DirectoryInfo(fullPath).Attributes & FileAttributes.ReparsePoint) == 0)
		{
			List<string> list = ResolveString(fullPath).Where((string value29) => string.Equals(Path.GetExtension(value29), ".bin", StringComparison.OrdinalIgnoreCase)).OrderBy((string value30) => value30, StringComparer.OrdinalIgnoreCase).ToList();
			if (list.Count == 0)
			{
				throw new InvalidDataException("UEFIExtract did not find any firmware payloads.");
			}
			string text2 = Path.Combine(text, "ifr-payloads.bin");
			byte[] array = new byte[1048576];
			byte[] array2 = new byte[16];
			long num = 0L;
			using (FileStream fileStream2 = new FileStream(text2, FileMode.CreateNew, FileAccess.Write, FileShare.None, array.Length, useAsync: true))
			{
				foreach (string item in list)
				{
					cancellationToken.ThrowIfCancellationRequested();
					FileInfo fileInfo = new FileInfo(item);
					if ((fileInfo.Attributes & FileAttributes.ReparsePoint) == 0)
					{
						num = checked(num + fileInfo.Length + array2.Length);
						if (num <= 134217728L)
						{
							using (FileStream fileStream = new FileStream(item, FileMode.Open, FileAccess.Read, FileShare.Read, array.Length, useAsync: true))
							{
								int count;
								while ((count = await fileStream.ReadAsync(array, 0, array.Length, cancellationToken).ConfigureAwait(continueOnCapturedContext: false)) > 0)
								{
									await fileStream2.WriteAsync(array, 0, count, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
								}
								await fileStream2.WriteAsync(array2, 0, array2.Length, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
							}
							continue;
						}
						throw new InvalidDataException("Combined firmware payload exceeds the size limit.");
					}
					throw new SecurityException("Firmware dump cannot contain reparse points.");
				}
			}
			Directory.Delete(FormatText2(fullPath), recursive: true);
			return text2;
		}
		throw new InvalidDataException("UEFIExtract did not create a valid firmware dump.");
	}

	private static void WriteFile(string value, string text)
	{
		string text2 = File.ReadAllText(value, Encoding.UTF8);
		Group group = Regex.Match(text2, "\\\"firmwareSha256\\\"\\s*:\\s*\\\"(?<hash>[0-9a-fA-F]{64})\\\"", RegexOptions.CultureInvariant).Groups["hash"];
		if (!group.Success)
		{
			throw new InvalidDataException("Firmware schema does not contain a valid source hash.");
		}
		text2 = text2.Remove(group.Index, group.Length).Insert(group.Index, text);
		File.WriteAllText(value, text2, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
	}

	private static SubEntry CreateSubEntry()
	{
		Assembly assembly = typeof(UEFIExtractService).Assembly;
		byte[] bytes = ResolveByte(assembly, "BoosterX.Resources.BiosSchemaTools.UEFIExtract.exe");
		byte[] bytes2 = ResolveByte(assembly, "BoosterX.Resources.BiosSchemaTools.BoosterXIfrExtractor.exe");
		return new SubEntry(bytes, bytes2);
	}

	private static byte[] ResolveByte(Assembly assembly, string text)
	{
		using Stream stream = assembly.GetManifestResourceStream(text);
		if (stream == null)
		{
			throw new FileNotFoundException("Missing embedded BIOS schema tool: " + text);
		}
		using MemoryStream memoryStream = new MemoryStream();
		stream.CopyTo(memoryStream);
		return memoryStream.ToArray();
	}

	private static string FormatTextString(string value, string text, byte[] bytes)
	{
		return BiosService.FormatTextString(value, text, bytes);
	}

	private static string TryResolve(out FileStreamManager fileStreamManager)
	{
		ParsedProfileDebugHelper.EnsureDirectory();
		string text = Path.Combine(ParsedProfileDebugHelper.GetString4(), "Schema");
		BiosService biosService = new BiosService(ParsedProfileDebugHelper.GetString3(), text);
		fileStreamManager = biosService.ResolveFileStreamManager("BiosSchema");
		return fileStreamManager.GetText();
	}

	private static void CleanupResources(string value, string[] values)
	{
		HashSet<string> hashSet = values.Select(FormatText2).ToHashSet(StringComparer.OrdinalIgnoreCase);
		long num = 0L;
		foreach (string item in ResolveString(value))
		{
			FileInfo fileInfo = new FileInfo(item);
			if (!hashSet.Contains(fileInfo.FullName))
			{
				num = checked(num + fileInfo.Length);
			}
			if (num > 134217728L)
			{
				throw new InvalidDataException("Firmware parser output exceeds the size limit.");
			}
		}
	}

	private static IEnumerable<string> ResolveString(string value)
	{
		Stack<string> stack = new Stack<string>();
		stack.Push(FormatText2(value));
		while (stack.Count > 0)
		{
			string text = stack.Pop();
			if ((new DirectoryInfo(text).Attributes & FileAttributes.ReparsePoint) == 0)
			{
				foreach (string item in Directory.EnumerateFiles(text, "*", SearchOption.TopDirectoryOnly))
				{
					FileInfo fileInfo = new FileInfo(item);
					if ((fileInfo.Attributes & FileAttributes.ReparsePoint) != 0)
					{
						throw new SecurityException("Firmware parser output cannot contain reparse files: " + item + ".");
					}
					yield return fileInfo.FullName;
				}
				foreach (string item2 in Directory.EnumerateDirectories(text, "*", SearchOption.TopDirectoryOnly))
				{
					stack.Push(item2);
				}
				continue;
			}
			throw new SecurityException("Firmware parser output cannot contain reparse directories: " + text + ".");
		}
	}

	private static string FormatText2(string value)
	{
		string fullPath = Path.GetFullPath(value);
		if (fullPath.StartsWith("\\\\?\\", StringComparison.Ordinal))
		{
			return fullPath;
		}
		if (!fullPath.StartsWith("\\\\", StringComparison.Ordinal))
		{
			return "\\\\?\\" + fullPath;
		}
		return "\\\\?\\UNC\\" + fullPath.Substring(2);
	}

	private static void DeletePath(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return;
		}
		try
		{
			string b = Path.GetFullPath(Path.Combine(ParsedProfileDebugHelper.GetString4(), "Schema")).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
			string text = Path.GetFullPath(value).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
			if (!string.Equals(Path.GetDirectoryName(text), b, StringComparison.OrdinalIgnoreCase))
			{
				throw new SecurityException("Firmware parser session is outside its runtime root.");
			}
			if (Directory.Exists(text))
			{
				Directory.Delete(FormatText2(text), recursive: true);
			}
		}
		catch (Exception ex)
		{
			AppLogger.Warn("[BIOS Schema] Failed to clean parser session: " + ex.Message);
		}
	}

	private static string BuildText(byte[] bytes)
	{
		StringBuilder stringBuilder = new StringBuilder(bytes.Length * 2);
		foreach (byte b in bytes)
		{
			stringBuilder.Append(b.ToString("X2", CultureInfo.InvariantCulture));
		}
		return stringBuilder.ToString();
	}
}
