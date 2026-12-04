using System;
using System.IO;
using System.Reflection;

namespace BoosterX.Core;

public sealed class CoreItem45
{
	public static string FormatText(string value)
	{
		using Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(value);
		if (stream == null)
		{
			return null;
		}
		StreamReader streamReader = new StreamReader(stream);
		try
		{
			return streamReader.ReadToEnd();
		}
		finally
		{
			((IDisposable)streamReader).Dispose();
		}
	}
}
