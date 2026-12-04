using BoosterX.Modules.Tweaking.Modules.Nvidia;

namespace BoosterX.Core;

public sealed class SourceModelManager
{
	private BoosterX.Modules.Tweaking.Modules.Nvidia.SourceModel4 _sourceModel4;

	private uint _uInt32;

	private uint _uInt322;

	public BoosterX.Modules.Tweaking.Modules.Nvidia.SourceModel4 GetSourceModel4()
	{
		return _sourceModel4;
	}

	public void SetSourceModel4(BoosterX.Modules.Tweaking.Modules.Nvidia.SourceModel4 sourceModel4)
	{
		_sourceModel4 = sourceModel4;
	}

	public uint GetUInt32()
	{
		return _uInt32;
	}

	public void SetUInt32(uint value)
	{
		_uInt32 = value;
	}

	public uint GetUInt322()
	{
		return _uInt322;
	}

	public void SetUInt322(uint value)
	{
		_uInt322 = value;
	}
}
