using System;
using System.IO;
using System.IO.Compression;

namespace BoosterX.Core;

public static class ByteHelper3
{
	public static byte[] ResolveByte(byte[] bytes)
	{
		if (bytes == null)
		{
			throw new ArgumentNullException("bytes");
		}
		using MemoryStream memoryStream = new MemoryStream();
		GZipStream gZipStream = new GZipStream(memoryStream, CompressionMode.Compress);
		try
		{
			gZipStream.Write(bytes, 0, bytes.Length);
		}
		finally
		{
			((IDisposable)gZipStream).Dispose();
		}
		return memoryStream.ToArray();
	}

	public static byte[] ResolveByte2(byte[] bytes)
	{
		return ResolveByte3(bytes, int.MaxValue);
	}

	public static byte[] ResolveByte3(byte[] bytes, int count)
	{
		if (bytes == null)
		{
			throw new ArgumentNullException("bytes");
		}
		if (count < 0)
		{
			throw new ArgumentOutOfRangeException("count");
		}
		MemoryStream memoryStream = new MemoryStream(bytes);
		try
		{
			GZipStream gZipStream = new GZipStream(memoryStream, CompressionMode.Decompress);
			try
			{
				MemoryStream memoryStream2 = new MemoryStream();
				try
				{
					byte[] array = new byte[8192];
					int num;
					while ((num = gZipStream.Read(array, 0, array.Length)) != 0)
					{
						if (memoryStream2.Length <= count - num)
						{
							memoryStream2.Write(array, 0, num);
							continue;
						}
						throw new InvalidDataException($"Decompressed payload exceeds {count} bytes.");
					}
					return memoryStream2.ToArray();
				}
				finally
				{
					((IDisposable)memoryStream2).Dispose();
				}
			}
			finally
			{
				((IDisposable)gZipStream).Dispose();
			}
		}
		finally
		{
			((IDisposable)memoryStream).Dispose();
		}
	}
}
