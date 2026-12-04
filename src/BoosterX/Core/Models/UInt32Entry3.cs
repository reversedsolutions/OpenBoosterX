using System.Text;

namespace BoosterX.Core;

public sealed class UInt32Entry3
{
	public string Text = string.Empty;

	public uint Count;

	public ulong Length;

	public byte[] Buffer = new byte[0];

	public StringBuilder Builder;

	public uint Count2;

	public UInt32Entry3()
	{
	}

	public UInt32Entry3(uint value, string text)
	{
		Count = value;
		Builder = new StringBuilder(text);
		Count2 = 1u;
	}

	public UInt32Entry3(ulong value, string text)
	{
		Length = value;
		Builder = new StringBuilder(text);
		Count2 = 1u;
	}

	public UInt32Entry3(string value, string text)
	{
		Text = value;
		Builder = new StringBuilder(text);
		Count2 = 1u;
	}

	public UInt32Entry3(byte[] bytes, string text)
	{
		Buffer = bytes;
		Builder = new StringBuilder(text);
		Count2 = 1u;
	}
}
