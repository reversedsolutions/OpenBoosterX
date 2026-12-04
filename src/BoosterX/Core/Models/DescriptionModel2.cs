using System;

namespace BoosterX.Core;

internal sealed class DescriptionModel2
{
	private uint _uInt32;

	public string Description { get; set; }

	public DateTime DateCreated { get; set; }

	public uint RestorePointType { get; set; }

	public uint GetUInt32()
	{
		return _uInt32;
	}

	public void SetUInt32(uint value)
	{
		_uInt32 = value;
	}
}
