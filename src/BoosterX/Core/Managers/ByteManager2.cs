using System.Drawing;

namespace BoosterX.Core;

public sealed class ByteManager2
{
	private byte __byte;

	private byte _byte2;

	private byte _byte3;

	private byte _byte4;

	public ByteManager2()
	{
	}

	public ByteManager2(byte data, byte byteValue1, byte byteValue2, byte byteValue3)
	{
		SetByte(data);
		SetByte2(byteValue1);
		SetByte3(byteValue2);
		SetByte4(byteValue3);
	}

	public byte GetByte()
	{
		return __byte;
	}

	public void SetByte(byte data)
	{
		__byte = data;
	}

	public byte GetByte2()
	{
		return _byte2;
	}

	public void SetByte2(byte data)
	{
		_byte2 = data;
	}

	public byte GetByte3()
	{
		return _byte3;
	}

	public void SetByte3(byte data)
	{
		_byte3 = data;
	}

	public byte GetByte4()
	{
		return _byte4;
	}

	public void SetByte4(byte data)
	{
		_byte4 = data;
	}

	public static string FormatText(ByteManager2 byteManager2)
	{
		return Color.FromArgb(byteManager2.GetByte(), byteManager2.GetByte2(), byteManager2.GetByte3(), byteManager2.GetByte4()).ToArgb().ToString("X8");
	}

	public static ByteManager2 Create(string value)
	{
		Color color = ColorTranslator.FromHtml(value);
		ByteManager2 byteManager = new ByteManager2();
		byteManager.SetByte(color.A);
		byteManager.SetByte2(color.R);
		byteManager.SetByte3(color.G);
		byteManager.SetByte4(color.B);
		return byteManager;
	}

	public string GetText()
	{
		return FormatText(this);
	}
}
