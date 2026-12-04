using System;
using System.IO;
using System.Xml.Serialization;
using BoosterX.UI;

namespace BoosterX.Core;

public sealed class XmlService4
{
	internal static SNIDtoManagerEntry ResolveSNIDtoManagerEntry(string value)
	{
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(SNIDtoManagerEntry));
		StringReader stringReader = new StringReader(value);
		try
		{
			return (SNIDtoManagerEntry)xmlSerializer.Deserialize(stringReader);
		}
		finally
		{
			((IDisposable)stringReader).Dispose();
		}
	}

	internal static string FormatText(SNIDtoManagerEntry sNIDtoManagerEntry)
	{
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(SNIDtoManagerEntry));
		StringWriter stringWriter = new StringWriter();
		try
		{
			xmlSerializer.Serialize(stringWriter, sNIDtoManagerEntry);
			return stringWriter.ToString();
		}
		finally
		{
			((IDisposable)stringWriter).Dispose();
		}
	}
}
