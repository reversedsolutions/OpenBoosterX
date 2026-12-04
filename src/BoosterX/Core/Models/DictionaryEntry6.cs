using System;
using System.Collections.Generic;
using System.Linq;
using GFinder.RegistryUtils;

namespace BoosterX.Core;

internal sealed class DictionaryEntry6 : IBoosterXService
{
	private readonly Dictionary<RegistryHive, RegistryHiveManager> _cache;

	public DictionaryEntry6()
	{
		_cache = Enum.GetValues(typeof(RegistryHive)).Cast<RegistryHive>().ToDictionary((RegistryHive registryHive3) => registryHive3, (RegistryHive registryHive4) => new RegistryHiveManager(registryHive4, registryHive4.FormatText()));
	}

	public RegistryHiveManager ResolveRegistryHiveManager(RegistryHive registryHive, string text)
	{
		text = text.Replace('/', '\\');
		IEnumerable<string> enumerable = text.Split('\\').Select((string value5) => value5.Trim()).Where((string value6) => !string.IsNullOrEmpty(value6));
		RegistryHiveManager registryHiveManager = _cache[registryHive];
		foreach (string item in enumerable)
		{
			registryHiveManager = registryHiveManager.ResolveRegistryHiveManager(item);
		}
		return registryHiveManager;
	}

	public IRegistry3 ResolveIRegistry3(RegistryHive registryHive, Registry64Mode registry64Mode = Registry64Mode.Default)
	{
		return _cache[registryHive];
	}

	IRegistry3 IBoosterXService.ResolveIRegistry3(RegistryHive registryHive, Registry64Mode registry64Mode = Registry64Mode.Default)
	{

		return this.ResolveIRegistry3(registryHive, registry64Mode);
	}
}
