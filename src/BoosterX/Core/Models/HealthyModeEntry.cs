using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class HealthyModeEntry
{
	private HealthyMode _healthyMode;

	private readonly HashSet<string> _hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

	private readonly List<CoreItem37> _list = new List<CoreItem37>();

	public HealthyMode GetHealthyMode()
	{
		return _healthyMode;
	}

	public void SetHealthyMode(HealthyMode healthyMode)
	{
		_healthyMode = healthyMode;
	}

	public bool Validate()
	{
		return GetHealthyMode() == HealthyMode.Problem;
	}

	public HashSet<string> GetHashSet()
	{
		return _hashSet;
	}

	public List<CoreItem37> GetList()
	{
		return _list;
	}
}
