namespace BoosterX.Core;

public sealed class CustomValueModel2
{
	private string _text;

	private byte[] __byte;

	public string CustomValue { get; set; }

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}

	public byte[] GetByte()
	{
		return __byte;
	}

	public void SetByte(byte[] bytes)
	{
		__byte = bytes;
	}
}
