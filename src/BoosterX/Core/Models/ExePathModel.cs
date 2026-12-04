using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Win32;

namespace BoosterX.Core;

internal sealed class ExePathModel
{
	private static readonly StringComparer _stringComparer = StringComparer.OrdinalIgnoreCase;

	private RegistryHive _registryHive;

	private readonly HashSet<string> _hashSet;

	public string ExePath { get; }

	public bool DisableFullscreenOptimizations { get; set; }

	public bool HighDpiAware { get; set; }

	public ExePathModel(string value, RegistryHive hive, HashSet<string> set)
	{
		ExePath = value ?? string.Empty;
		SetRegistryHive(hive);
		_hashSet = set ?? new HashSet<string>(_stringComparer);
		RunAction();
	}

	public RegistryHive GetRegistryHive()
	{
		return _registryHive;
	}

	public void SetRegistryHive(RegistryHive hive)
	{
		_registryHive = hive;
	}

	public HashSet<string> GetHashSet()
	{
		return _hashSet;
	}

	public void RunAction()
	{
		DisableFullscreenOptimizations = CreateBoolean("DISABLEDXMAXIMIZEDWINDOWEDMODE");
		HighDpiAware = CreateBoolean("HIGHDPIAWARE");
	}

	public void RunAction2()
	{
		AddEntry(DisableFullscreenOptimizations, "DISABLEDXMAXIMIZEDWINDOWEDMODE");
		AddEntry(HighDpiAware, "HIGHDPIAWARE");
	}

	private bool CreateBoolean(string value)
	{
		return GetHashSet().Any((string value2) => value2.Equals(value, StringComparison.OrdinalIgnoreCase));
	}

	private void AddEntry(bool enabled, string text)
	{
		GetHashSet().RemoveWhere((string value4) => value4.Equals(text, StringComparison.OrdinalIgnoreCase));
		if (enabled)
		{
			GetHashSet().Add(text);
		}
	}
}
