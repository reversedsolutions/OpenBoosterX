using System.Collections.Generic;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Protocol;

namespace BoosterX.Core;

internal sealed class SourceModel3
{
	private IReadOnlyDictionary<AmdPboControl, int> _readOnlyDictionary = new Dictionary<AmdPboControl, int>();

	private IReadOnlyDictionary<string, int> _readOnlyDictionary2 = new Dictionary<string, int>();

	private bool _flag;

	private bool _flag2;

	public string Name { get; set; }

	public string Source { get; set; }

	public IReadOnlyDictionary<AmdPboControl, int> GetReadOnlyDictionary()
	{
		return _readOnlyDictionary;
	}

	public void SetReadOnlyDictionary(IReadOnlyDictionary<AmdPboControl, int> map)
	{
		_readOnlyDictionary = map;
	}

	public IReadOnlyDictionary<string, int> GetReadOnlyDictionary2()
	{
		return _readOnlyDictionary2;
	}

	public void SetReadOnlyDictionary2(IReadOnlyDictionary<string, int> map)
	{
		_readOnlyDictionary2 = map;
	}

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	public bool GetFlag2()
	{
		return _flag2;
	}

	public void SetFlagBoolean(bool enabled)
	{
		_flag2 = enabled;
	}

	internal bool Validate()
	{
		return false;
	}
}
