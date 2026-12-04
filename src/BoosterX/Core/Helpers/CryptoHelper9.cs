using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;

namespace BoosterX.Core;

internal static class CryptoHelper9
{
	internal static string EnsureDirectory(string value)
	{
		string fullPath = Path.GetFullPath(value);
		Directory.CreateDirectory(fullPath);
		if ((File.GetAttributes(fullPath) & FileAttributes.ReparsePoint) != 0)
		{
			throw new InvalidDataException("Reparse points are not allowed for integration storage: " + fullPath);
		}
		return fullPath;
	}

	internal static string FormatText(string value)
	{
		FileStream fileStream = new FileStream(value, FileMode.Open, FileAccess.Read, FileShare.Read);
		try
		{
			return ComputeHash(fileStream);
		}
		finally
		{
			((IDisposable)fileStream).Dispose();
		}
	}

	internal static string ComputeHash(Stream stream)
	{
		using SHA256 sHA = SHA256.Create();
		return BitConverter.ToString(sHA.ComputeHash(stream)).Replace("-", string.Empty);
	}

	internal static bool Matches(string value, string text)
	{
		if (!string.IsNullOrWhiteSpace(value) && !string.IsNullOrWhiteSpace(text))
		{
			return string.Equals(value, text, StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	internal static bool Validate(string value)
	{
		if (value != null && value.Length == 64)
		{
			return value.All((char ch3) => Uri.IsHexDigit(ch3));
		}
		return false;
	}

	internal static string FormatTextString(string value, string text, string text2)
	{
		if (!string.IsNullOrWhiteSpace(value) && !string.IsNullOrWhiteSpace(text) && !string.IsNullOrWhiteSpace(text2))
		{
			string b = Path.GetFullPath(value).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
			string fullPath = Path.GetFullPath(text);
			if (!string.Equals(Path.GetDirectoryName(fullPath), b, StringComparison.OrdinalIgnoreCase) || !string.Equals(Path.GetFileName(fullPath), text2, StringComparison.OrdinalIgnoreCase))
			{
				throw new InvalidDataException("The engine returned a bundle outside the requested output root.");
			}
			return fullPath;
		}
		throw new InvalidDataException("The engine returned an incomplete bundle identity.");
	}
}
