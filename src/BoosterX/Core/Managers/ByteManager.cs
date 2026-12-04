namespace BoosterX.Core;

internal sealed class ByteManager
{
	private byte[] __byte;

	private byte[] _bytes;

	private string _text;

	internal byte[] GetByte()
	{
		return __byte;
	}

	internal void SetByte(byte[] bytes)
	{
		__byte = bytes;
	}

	internal byte[] GetByte2()
	{
		return _bytes;
	}

	internal void SetByte2(byte[] bytes)
	{
		_bytes = bytes;
	}

	internal string GetText()
	{
		return _text;
	}

	internal void SetText(string value)
	{
		_text = value;
	}
}
