using System;
using System.Collections.Generic;
using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class VersionModelManager
{
	private bool _flag;

	private VersionModel17 _versionModel17;

	private CurrentMode _currentMode;

	private IReadOnlyList<string> _items = Array.Empty<string>();

	internal bool GetFlag()
	{
		return _flag;
	}

	internal void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	internal VersionModel17 GetVersionModel17()
	{
		return _versionModel17;
	}

	internal void SetVersionModel17(VersionModel17 versionModel17)
	{
		_versionModel17 = versionModel17;
	}

	internal CurrentMode GetCurrentMode()
	{
		return _currentMode;
	}

	internal void SetCurrentMode(CurrentMode currentMode)
	{
		_currentMode = currentMode;
	}

	internal IReadOnlyList<string> GetReadOnlyList()
	{
		return _items;
	}

	internal void SetString(IReadOnlyList<string> items)
	{
		_items = items;
	}
}
