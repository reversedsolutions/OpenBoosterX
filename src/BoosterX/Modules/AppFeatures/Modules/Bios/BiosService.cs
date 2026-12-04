using System;
using System.Diagnostics;
using System.IO;
using System.Security;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Core;

namespace BoosterX.Modules.AppFeatures.Modules.Bios;

public sealed class BiosService : IBios4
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

	private static readonly object _syncRoot = new object();

	private readonly string _name;

	private readonly string _name2;

	private readonly string _name3 = "BIOS";

	public BiosService()
	{
		ParsedProfileDebugHelper.EnsureDirectory();
		_name = ParsedProfileDebugHelper.GetString3();
		_name2 = ParsedProfileDebugHelper.GetString4();
	}

	internal BiosService(string value)
		: this()
	{
		_name3 = value;
	}

	internal BiosService(string value, string text)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			throw new ArgumentException("BIOS tools directory is required.", "value");
		}
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new ArgumentException("BIOS sessions directory is required.", "text");
		}
		_name = Path.GetFullPath(value);
		_name2 = Path.GetFullPath(text);
	}

	public Task<FileStreamManager> ResolveFileStreamManagerAsync(CancellationToken cancellationToken)
	{
		cancellationToken.ThrowIfCancellationRequested();
		EnsureDirectory(_name);
		EnsureDirectory(_name2);
		FileStreamManager fileStreamManager = ResolveFileStreamManager(_name3);
		string text = fileStreamManager.GetText();
		try
		{
			lock (_syncRoot)
			{
				cancellationToken.ThrowIfCancellationRequested();
				fileStreamManager.SetTextString(FormatText("SCEWIN_64.exe"));
				fileStreamManager.SetText2(FormatText("amifldrv64.sys"));
				fileStreamManager.SetText3(FormatText("amigendrv64.sys"));
			}
			RunAction(fileStreamManager.GetText2(), text);
			AppLogger.Info("[BIOS] Prepared BIOS session at " + text + "; owner=" + _name3 + "; tools=" + _name);
			return Task.FromResult(fileStreamManager);
		}
		catch
		{
			DeletePathAsync(fileStreamManager).GetAwaiter().GetResult();
			throw;
		}
	}

	Task<FileStreamManager> IBios4.ResolveFileStreamManagerAsync(CancellationToken cancellationToken)
	{

		return this.ResolveFileStreamManagerAsync(cancellationToken);
	}

	internal FileStreamManager ResolveFileStreamManager(string value)
	{
		EnsureDirectory(_name2);
		DeletePath();
		FileStreamManager fileStreamManager = new FileStreamManager();
		fileStreamManager.SetText(Path.Combine(_name2, $"{DateTime.UtcNow:yyyyMMdd_HHmmss}_{Guid.NewGuid():N}"));
		FileStreamManager fileStreamManager2 = fileStreamManager;
		try
		{
			EnsureDirectory(fileStreamManager2.GetText());
			fileStreamManager2.SetFileStream(new FileStream(Path.Combine(fileStreamManager2.GetText(), ".lease"), FileMode.CreateNew, FileAccess.ReadWrite, FileShare.None));
			using Process process = Process.GetCurrentProcess();
			byte[] bytes = Encoding.UTF8.GetBytes($"owner={value}; pid={process.Id}; createdUtc={DateTime.UtcNow:O}; tools={_name}");
			fileStreamManager2.GetFileStream().Write(bytes, 0, bytes.Length);
			fileStreamManager2.GetFileStream().Flush();
			return fileStreamManager2;
		}
		catch
		{
			DeletePathAsync(fileStreamManager2).GetAwaiter().GetResult();
			throw;
		}
	}

	public Task DeletePathAsync(FileStreamManager fileStreamManager)
	{
		if (fileStreamManager != null && !string.IsNullOrWhiteSpace(fileStreamManager.GetText()))
		{
			try
			{
				RunAction3(fileStreamManager.GetText());
				fileStreamManager.GetFileStream()?.Dispose();
				fileStreamManager.SetFileStream(null);
				if (TryGetValue(fileStreamManager.GetText(), out var _))
				{
					CleanupResources(fileStreamManager.GetText());
					Directory.Delete(fileStreamManager.GetText(), recursive: true);
				}
			}
			catch (Exception ex)
			{
				AppLogger.Warn("[BIOS] Failed to cleanup BIOS runtime folder " + fileStreamManager.GetText() + ": " + ex.Message);
			}
			return Task.CompletedTask;
		}
		return Task.CompletedTask;
	}

	Task IBios4.DeletePathAsync(FileStreamManager fileStreamManager)
	{

		return this.DeletePathAsync(fileStreamManager);
	}

	internal static void RunAction(string value, string text)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			throw new SecurityException("BIOS executable path is missing.");
		}
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new SecurityException("BIOS working directory is missing.");
		}
		string text2 = Path.GetFullPath(text).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
		string fullPath = Path.GetFullPath(value);
		string text3 = Path.Combine(Path.GetDirectoryName(Path.GetDirectoryName(text2)), "Tools");
		string b = Path.Combine(text3, "SCEWIN_64.exe");
		if (!string.Equals(fullPath, b, StringComparison.OrdinalIgnoreCase))
		{
			throw new SecurityException("BIOS executable is outside the shared tools directory.");
		}
		RunAction4(text2);
		RunAction2(text3, "SCEWIN_64.exe", ResolveSubEntry("SCEWIN_64.exe"));
		RunAction2(text3, "amifldrv64.sys", ResolveSubEntry("amifldrv64.sys"));
		RunAction2(text3, "amigendrv64.sys", ResolveSubEntry("amigendrv64.sys"));
	}

	private string FormatText(string value)
	{
		SubEntry subEntry = ResolveSubEntry(value);
		RunActionString(value, subEntry);
		return Path.Combine(_name, value);
	}

	internal static string FormatTextString(string value, string text, byte[] bytes)
	{
		if (!string.IsNullOrWhiteSpace(text) && text.IndexOf(':') < 0 && !(Path.GetFileName(text) != text))
		{
			lock (_syncRoot)
			{
				EnsureDirectory(value);
				SubEntry subEntry = new SubEntry(bytes, ComputeHashByte(bytes));
				if (!Validate(value, text, subEntry))
				{
					DeletePathString(Path.Combine(value, text), value, subEntry);
				}
				RunAction2(value, text, subEntry);
				return Path.Combine(value, text);
			}
		}
		throw new ArgumentException("A tool file name is required.", "text");
	}

	internal static FileStream ComputeHash(string value, byte[] bytes)
	{
		RunAction5(value, Path.GetDirectoryName(value));
		FileStream fileStream = new FileStream(value, FileMode.Open, FileAccess.Read, FileShare.Read);
		try
		{
			using SHA256 sHA = SHA256.Create();
			if (!IsValidByte(sHA.ComputeHash(fileStream), ComputeHashByte(bytes)))
			{
				throw new SecurityException("BIOS tool changed before execution: " + value);
			}
			return fileStream;
		}
		catch
		{
			fileStream.Dispose();
			throw;
		}
	}

	internal void DeletePath()
	{
		string[] array = new string[3] { "SCEWIN_64", "UEFIExtract", "BoosterXIfrExtractor" };
		int num = 0;
		while (true)
		{
			if (num < array.Length)
			{
				Process[] processesByName = Process.GetProcessesByName(array[num]);
				Process[] array2 = processesByName;
				for (int i = 0; i < array2.Length; i++)
				{
					array2[i].Dispose();
				}
				if (processesByName.Length == 0)
				{
					num++;
					continue;
				}
				break;
			}
			foreach (string item in Directory.EnumerateDirectories(_name2))
			{
				try
				{
					RunAction3(item);
					string text = Path.Combine(item, ".lease");
					if (File.Exists(text))
					{
						RunAction5(text, item);
						FileStream fileStream = new FileStream(text, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
						try
						{
						}
						finally
						{
							((IDisposable)fileStream).Dispose();
						}
						CleanupResources(item);
						Directory.Delete(item, recursive: true);
					}
				}
				catch (IOException ex) when ((ex.HResult & 0xFFFF) == 32 || (ex.HResult & 0xFFFF) == 33)
				{
					AppLogger.Info("[BIOS] Keeping active session " + item);
				}
				catch (Exception exception)
				{
					AppLogger.WarnString("[BIOS] Could not clean abandoned session " + item, exception);
				}
			}
			break;
		}
	}

	private static void CleanupResources(string value)
	{
		RunAction4(value);
		foreach (string item in Directory.EnumerateFiles(value))
		{
			RunAction5(item, value);
		}
		foreach (string item2 in Directory.EnumerateDirectories(value))
		{
			CleanupResources(item2);
		}
	}

	private void RunActionString(string value, SubEntry subEntry)
	{
		string text = Path.Combine(_name, value);
		if (!Validate(_name, value, subEntry))
		{
			DeletePathString(text, _name, subEntry);
			RunAction2(_name, value, subEntry);
			AppLogger.Info("[BIOS] Refreshed verified BIOS runtime tool at " + text);
		}
	}

	private static SubEntry ResolveSubEntry(string value)
	{
		string text = "BoosterX.Resources.BiosTools." + value;
		using Stream stream = typeof(BiosService).Assembly.GetManifestResourceStream(text);
		if (stream == null)
		{
			throw new FileNotFoundException("Missing embedded BIOS resource: " + text);
		}
		using MemoryStream memoryStream = new MemoryStream();
		stream.CopyTo(memoryStream);
		byte[] bytes = memoryStream.ToArray();
		return new SubEntry(bytes, ComputeHashByte(bytes));
	}

	private static bool Validate(string value, string text, SubEntry subEntry)
	{
		string value2 = Path.Combine(value, text);
		RunAction5(value2, value);
		if (!TryGetValue(value2, out var _))
		{
			return false;
		}
		return ComputeHashString(value2, subEntry);
	}

	private static void RunAction2(string value, string text, SubEntry subEntry)
	{
		string text2 = Path.Combine(value, text);
		RunAction5(text2, value);
		if (!TryGetValue(text2, out var _))
		{
			throw new FileNotFoundException("Verified BIOS runtime tool is missing: " + text2, text2);
		}
		if (!ComputeHashString(text2, subEntry))
		{
			throw new SecurityException("BIOS runtime tool failed integrity verification: " + text);
		}
	}

	private static bool ComputeHashString(string value, SubEntry subEntry)
	{
		if (new FileInfo(value).Length != subEntry.GetByte().LongLength)
		{
			return false;
		}
		FileStream fileStream = new FileStream(value, FileMode.Open, FileAccess.Read, FileShare.Read);
		try
		{
			using SHA256 sHA = SHA256.Create();
			return IsValidByte(sHA.ComputeHash(fileStream), subEntry.GetByte2());
		}
		finally
		{
			((IDisposable)fileStream).Dispose();
		}
	}

	private static void DeletePathString(string value, string text, SubEntry subEntry)
	{
		RunAction4(text);
		RunAction5(value, text);
		string text2 = Path.Combine(text, $".{Path.GetFileName(value)}.{Guid.NewGuid():N}.tmp");
		try
		{
			FileStream fileStream = new FileStream(text2, FileMode.CreateNew, FileAccess.Write, FileShare.None, 4096, FileOptions.WriteThrough);
			try
			{
				fileStream.Write(subEntry.GetByte(), 0, subEntry.GetByte().Length);
				fileStream.Flush(flushToDisk: true);
			}
			finally
			{
				((IDisposable)fileStream).Dispose();
			}
			RunAction5(text2, text);
			if (!ComputeHashString(text2, subEntry))
			{
				throw new SecurityException("Extracted BIOS runtime tool failed integrity verification: " + Path.GetFileName(value));
			}
			if (TryGetValue(value, out var fileAttributes))
			{
				if ((fileAttributes & FileAttributes.ReadOnly) != 0)
				{
					File.SetAttributes(value, fileAttributes & ~FileAttributes.ReadOnly);
				}
				File.Replace(text2, value, null);
			}
			else
			{
				try
				{
					File.Move(text2, value);
				}
				catch (IOException) when (Validate(text, Path.GetFileName(value), subEntry))
				{
					AppLogger.Info("[BIOS] Shared tool was already prepared by another process: " + value);
				}
			}
			RunAction5(value, text);
		}
		finally
		{
			if (TryGetValue(text2, out var fileAttributes2) && (fileAttributes2 & FileAttributes.Directory) == 0)
			{
				File.Delete(text2);
			}
		}
	}

	private static void EnsureDirectory(string value)
	{
		RunAction4(value);
		Directory.CreateDirectory(value);
		RunAction4(value);
	}

	private void RunAction3(string value)
	{
		string text = Path.GetFullPath(_name2).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
		string text2 = Path.GetFullPath(value).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
		string b = Path.GetDirectoryName(text2)?.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
		if (!string.Equals(text, b, StringComparison.OrdinalIgnoreCase))
		{
			throw new SecurityException("BIOS session directory is outside the runtime sessions directory: " + value);
		}
		RunAction4(text);
		RunAction4(text2);
	}

	private static void RunAction4(string value)
	{
		string fullPath = Path.GetFullPath(value);
		string pathRoot = Path.GetPathRoot(fullPath);
		if (string.IsNullOrWhiteSpace(pathRoot))
		{
			throw new SecurityException("BIOS runtime path is not rooted: " + value);
		}
		string text = pathRoot;
		string[] array = fullPath.Substring(pathRoot.Length).Split(new char[2]
		{
			Path.DirectorySeparatorChar,
			Path.AltDirectorySeparatorChar
		}, StringSplitOptions.RemoveEmptyEntries);
		int num = 0;
		while (true)
		{
			if (num >= array.Length)
			{
				return;
			}
			string path = array[num];
			text = Path.Combine(text, path);
			if (TryGetValue(text, out var fileAttributes))
			{
				if ((fileAttributes & FileAttributes.ReparsePoint) != 0)
				{
					throw new SecurityException("BIOS runtime path contains a reparse point: " + text);
				}
				if ((fileAttributes & FileAttributes.Directory) == 0)
				{
					break;
				}
			}
			num++;
		}
		throw new IOException("BIOS runtime path component is not a directory: " + text);
	}

	private static void RunAction5(string value, string text)
	{
		string fullPath = Path.GetFullPath(value);
		string text2 = Path.GetFullPath(text).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
		string b = Path.GetDirectoryName(fullPath)?.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
		if (!string.Equals(text2, b, StringComparison.OrdinalIgnoreCase))
		{
			throw new SecurityException("BIOS runtime file is outside the expected directory: " + value);
		}
		RunAction4(text2);
		if (TryGetValue(fullPath, out var fileAttributes))
		{
			if ((fileAttributes & FileAttributes.ReparsePoint) != 0)
			{
				throw new SecurityException("BIOS runtime file is a reparse point: " + fullPath);
			}
			if ((fileAttributes & FileAttributes.Directory) != 0)
			{
				throw new IOException("BIOS runtime tool path is a directory: " + fullPath);
			}
		}
	}

	private static bool TryGetValue(string value, out FileAttributes fileAttributes)
	{
		try
		{
			fileAttributes = File.GetAttributes(value);
			return true;
		}
		catch (FileNotFoundException)
		{
			fileAttributes = (FileAttributes)0;
			return false;
		}
		catch (DirectoryNotFoundException)
		{
			fileAttributes = (FileAttributes)0;
			return false;
		}
	}

	private static byte[] ComputeHashByte(byte[] bytes)
	{
		using SHA256 sHA = SHA256.Create();
		return sHA.ComputeHash(bytes);
	}

	private static bool IsValidByte(byte[] bytes, byte[] bytes2)
	{
		if (bytes.Length != bytes2.Length)
		{
			return false;
		}
		int num = 0;
		for (int i = 0; i < bytes.Length; i++)
		{
			num |= bytes[i] ^ bytes2[i];
		}
		return num == 0;
	}
}
