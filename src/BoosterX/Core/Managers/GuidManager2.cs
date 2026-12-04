using System;

namespace BoosterX.Core;

internal sealed class GuidManager2
{
	private Guid _guid;

	private string _text;

	private uint _uInt32;

	private uint _uInt322;

	private uint _uInt323;

	public Guid GetGuid()
	{
		return _guid;
	}

	public void SetGuid(Guid id)
	{
		_guid = id;
	}

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}

	public uint GetUInt32()
	{
		return _uInt32;
	}

	public void SetNumber(uint value)
	{
		_uInt32 = value;
	}

	public uint GetUInt322()
	{
		return _uInt322;
	}

	public void SetNumberUInt32(uint value)
	{
		_uInt322 = value;
	}

	public uint GetUInt323()
	{
		return _uInt323;
	}

	public void SetNumber2(uint value)
	{
		_uInt323 = value;
	}
}
