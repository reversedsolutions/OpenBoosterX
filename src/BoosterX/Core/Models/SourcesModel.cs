using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class SourcesModel
{
	private SourceModel2 _sourceModel2;

	private LowMode _lowMode;

	public IReadOnlyList<string> Sources { get; set; } = Array.Empty<string>();


	public SourceModel2 GetSourceModel2()
	{
		return _sourceModel2;
	}

	public void SetSourceModel2(SourceModel2 sourceModel2)
	{
		_sourceModel2 = sourceModel2;
	}

	public LowMode GetLowMode()
	{
		return _lowMode;
	}

	public void SetLowMode(LowMode lowMode)
	{
		_lowMode = lowMode;
	}

	public bool Validate()
	{
		LowMode lowMode = GetLowMode();
		if ((uint)(lowMode - 2) <= 1u)
		{
			return true;
		}
		return false;
	}
}
