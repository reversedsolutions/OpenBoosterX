using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class ValuesModel3
{
	private VersionModel6 _versionModel6;

	private byte[] __byte;

	private string _text;

	public IReadOnlyDictionary<PptLimitMode, float?> Values { get; set; }

	public VersionModel6 GetVersionModel6()
	{
		return _versionModel6;
	}

	public void SetVersionModel6(VersionModel6 versionModel6)
	{
		_versionModel6 = versionModel6;
	}

	public byte[] GetByte()
	{
		return __byte;
	}

	public void SetByte(byte[] bytes)
	{
		__byte = bytes;
	}

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}

	internal float? ResolveSingle(PptLimitMode pptLimitMode)
	{
		if (!Values.TryGetValue(pptLimitMode, out var value))
		{
			return null;
		}
		return value;
	}
}
