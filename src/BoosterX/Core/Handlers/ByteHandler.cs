using System.Text;
using BoosterX.UI;

namespace BoosterX.Core;

public sealed class ByteHandler
{
	public static byte[] ResolveByte(string value, Encoding encoding)
	{
		return ByteHandler2.ResolveByte(XmlService4.ResolveSNIDtoManagerEntry(value), encoding);
	}

	public static string FormatText(byte[] bytes, Encoding encoding)
	{
		return XmlService4.FormatText(ByteHandler2.Compute<SNIDtoManagerEntry>(bytes, encoding));
	}
}
