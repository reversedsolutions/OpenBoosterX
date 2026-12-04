using System;
using System.IO;

namespace BoosterX.Core;

internal sealed class ByteEntry
{
	private readonly byte[] _buffer;

	private readonly string _name;

	private readonly string _name2;

	private readonly bool _isEnabled;

	private ByteEntry(byte[] bytes, string text)
	{
		_buffer = bytes ?? throw new ArgumentNullException("bytes");
		_name = (string.IsNullOrWhiteSpace(text) ? "image/png" : text);
		_isEnabled = false;
	}

	private ByteEntry(string value)
	{
		_name2 = value ?? throw new ArgumentNullException("value");
		_isEnabled = true;
	}

	internal static ByteEntry ReadFile(string value, string text)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			throw new ArgumentException("Image path cannot be null or empty.", "path");
		}
		return new ByteEntry(File.ReadAllBytes(value), text);
	}

	internal static ByteEntry Create(byte[] bytes, string text)
	{
		if (bytes == null || bytes.Length == 0)
		{
			throw new ArgumentException("Image bytes cannot be empty.", "data");
		}
		return new ByteEntry(bytes, text);
	}

	internal static ByteEntry CreateString(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			throw new ArgumentException("Image url cannot be null or empty.", "url");
		}
		return new ByteEntry(value);
	}

	internal CancellationTokenHandler.MimeTypeItem GetMimeTypeItem()
	{
		if (_isEnabled)
		{
			return new CancellationTokenHandler.MimeTypeItem
			{
				Url = (_name2 ?? string.Empty)
			};
		}
		try
		{
			return new CancellationTokenHandler.MimeTypeItem
			{
				MimeType = _name,
				Data = Convert.ToBase64String(_buffer)
			};
		}
		catch
		{
			return null;
		}
	}
}
