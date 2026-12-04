using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;

namespace BoosterX.Core;

internal static class ByteHelper2
{
	internal static string FormatText(string value)
	{
		if (!string.IsNullOrWhiteSpace(value))
		{
			return Path.ChangeExtension(value, ".buxzl");
		}
		return string.Empty;
	}

	internal static void DeletePath(string value, byte[] bytes, byte[] bytes2, byte[] bytes3)
	{
		string text = FormatText(value);
		string text2 = text + ".tmp";
		List<(string, byte[])> list = new List<(string, byte[])> { ("BOOSTER.bux", bytes) };
		if (bytes2 != null && bytes2.Length != 0)
		{
			list.Add(("NVIDIA.nvx", bytes2));
		}
		if (bytes3 != null && bytes3.Length != 0)
		{
			list.Add(("SYSTEM.bxs", bytes3));
		}
		try
		{
			if (File.Exists(text2))
			{
				File.Delete(text2);
			}
			ZipArchiveEntry zipArchiveEntry = new ZipArchiveEntry(text2);
			try
			{
				zipArchiveEntry.CleanupResources(list);
			}
			finally
			{
				((IDisposable)zipArchiveEntry).Dispose();
			}
			if (File.Exists(text))
			{
				File.Delete(text);
			}
			File.Move(text2, text);
		}
		finally
		{
			if (File.Exists(text2))
			{
				File.Delete(text2);
			}
		}
	}

	internal static Dictionary<string, byte[]> ResolveDictionary(string value)
	{
		FileStream fileStream = new FileStream(value, FileMode.Open, FileAccess.Read, FileShare.Read);
		try
		{
			if (fileStream.Length > 1048576L)
			{
				throw new InvalidDataException($"Backup archive exceeds {1048576} bytes.");
			}
			Dictionary<string, byte[]> dictionary = new Dictionary<string, byte[]>(StringComparer.OrdinalIgnoreCase);
			ZipArchive zipArchive = new ZipArchive(fileStream, ZipArchiveMode.Read);
			try
			{
				long num = 0L;
				int count = 0;
				foreach (System.IO.Compression.ZipArchiveEntry entry in zipArchive.Entries)
				{
					if (entry.Length <= 1048576L && num <= 1048576L - entry.Length)
					{
						num += entry.Length;
						if (string.IsNullOrWhiteSpace(entry.Name))
						{
							continue;
						}
						using (Stream stream = entry.Open())
						{
							MemoryStream memoryStream = new MemoryStream((int)entry.Length);
							try
							{
								ApplyStream(stream, memoryStream, ref count);
								dictionary[entry.Name] = memoryStream.ToArray();
							}
							finally
							{
								((IDisposable)memoryStream).Dispose();
							}
						}
						continue;
					}
					throw new InvalidDataException($"Uncompressed backup content exceeds {1048576} bytes.");
				}
				return dictionary;
			}
			finally
			{
				((IDisposable)zipArchive).Dispose();
			}
		}
		finally
		{
			((IDisposable)fileStream).Dispose();
		}
	}

	private static void ApplyStream(Stream stream, Stream stream2, ref int count2)
	{
		byte[] array = new byte[8192];
		int num = 0;
		while (true)
		{
			int num2;
			if ((num2 = stream.Read(array, 0, array.Length)) != 0)
			{
				if (num > 1048576 - num2 || count2 > 1048576 - num2)
				{
					break;
				}
				num += num2;
				count2 += num2;
				stream2.Write(array, 0, num2);
				continue;
			}
			return;
		}
		throw new InvalidDataException($"Uncompressed backup content exceeds {1048576} bytes.");
	}

	internal static byte[] ResolveByte(string value)
	{
		Dictionary<string, byte[]> map = ResolveDictionary(value);
		MemoryStream memoryStream = new MemoryStream();
		try
		{
			ZipArchive zipArchive = new ZipArchive(memoryStream, ZipArchiveMode.Create, leaveOpen: true);
			try
			{
				CleanupResources(map, zipArchive, "BOOSTER.bux", flag3: true);
				CleanupResources(map, zipArchive, "NVIDIA.nvx", flag3: false);
			}
			finally
			{
				((IDisposable)zipArchive).Dispose();
			}
			return memoryStream.ToArray();
		}
		finally
		{
			((IDisposable)memoryStream).Dispose();
		}
	}

	private static void CleanupResources(IReadOnlyDictionary<string, byte[]> map, ZipArchive zipArchive, string text2, bool flag3)
	{
		if (map.TryGetValue(text2, out var value) && (value == null || value.Length != 0))
		{
			using (Stream stream = zipArchive.CreateEntry(text2).Open())
			{
				stream.Write(value, 0, value.Length);
				return;
			}
		}
		if (flag3)
		{
			throw new InvalidDataException("Backup entry " + text2 + " is missing.");
		}
	}

	internal static void CopyFile(string value, string text)
	{
		string text2 = FormatText(value);
		string text3 = FormatText(text);
		bool flag = false;
		if (!File.Exists(text) && !File.Exists(text3))
		{
			try
			{
				if (File.Exists(text2))
				{
					File.Move(text2, text3);
					flag = true;
				}
				File.Move(value, text);
				return;
			}
			catch
			{
				if (flag && File.Exists(text3) && !File.Exists(text2))
				{
					File.Move(text3, text2);
				}
				throw;
			}
		}
		throw new IOException("A backup with this name already exists.");
	}

	internal static void DeletePathString(string value)
	{
		File.Delete(value);
		string path = FormatText(value);
		if (File.Exists(path))
		{
			File.Delete(path);
		}
	}
}
