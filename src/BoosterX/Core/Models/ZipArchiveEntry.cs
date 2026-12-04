using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;

namespace BoosterX.Core;

public sealed class ZipArchiveEntry : IDisposable
{
	private ZipArchive _zipArchive;

	public ZipArchiveEntry(string value)
	{
		FileStream stream = new FileStream(value, FileMode.Create);
		_zipArchive = new ZipArchive(stream, ZipArchiveMode.Create);
	}

	public void ApplyValueTuple((string, byte[])[] valueTupleArray)
	{
		CleanupResources(valueTupleArray);
	}

	public void CleanupResources(IEnumerable<(string, byte[])> items)
	{
		foreach (var item in items)
		{
			using Stream stream = _zipArchive.CreateEntry(item.Item1).Open();
			stream.Write(item.Item2, 0, item.Item2.Length);
		}
	}

	public void Dispose()
	{
		_zipArchive?.Dispose();
	}

	void IDisposable.Dispose()
	{

		this.Dispose();
	}
}
