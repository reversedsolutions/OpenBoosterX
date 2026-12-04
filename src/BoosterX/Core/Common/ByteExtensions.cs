using System;
using System.IO;
using System.IO.Compression;

namespace BoosterX.Core;

public static class ByteExtensions
{
	public static byte[] ResolveByte(this byte[] bytes)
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

	public static byte[] ResolveByte2(this byte[] bytes)
	{
		if (bytes == null)
		{
			throw new ArgumentNullException("bytes");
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
					int count;
					while ((count = gZipStream.Read(array, 0, array.Length)) != 0)
					{
						memoryStream2.Write(array, 0, count);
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
