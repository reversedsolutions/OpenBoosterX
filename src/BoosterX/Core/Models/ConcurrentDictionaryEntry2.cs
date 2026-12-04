using System;
using System.Collections.Concurrent;
using BoosterX.Modules.AppFeatures.Modules.StoreX.Domain.Models;

namespace BoosterX.Core;

public sealed class ConcurrentDictionaryEntry2 : IAppXPackageProvider
{
	private readonly ConcurrentDictionary<string, AppXPackage> _cache = new ConcurrentDictionary<string, AppXPackage>(StringComparer.OrdinalIgnoreCase);

	public AppXPackage ResolveAppXPackage(string value)
	{
		if (!_cache.TryGetValue(value, out var value2))
		{
			return null;
		}
		return value2;
	}

	AppXPackage IAppXPackageProvider.ResolveAppXPackage(string value)
	{

		return this.ResolveAppXPackage(value);
	}

	public void ApplyAppXPackage(AppXPackage appXPackage)
	{
		if (appXPackage != null && appXPackage.ProductId != null)
		{
			_cache[appXPackage.ProductId] = appXPackage;
		}
	}

	void IAppXPackageProvider.ApplyAppXPackage(AppXPackage appXPackage)
	{

		this.ApplyAppXPackage(appXPackage);
	}

	public void ResetState()
	{
		_cache.Clear();
	}

	void IAppXPackageProvider.ResetState()
	{

		this.ResetState();
	}

	public bool ContainsItem(string value)
	{
		return _cache.ContainsKey(value);
	}

	bool IAppXPackageProvider.ContainsItem(string value)
	{

		return this.ContainsItem(value);
	}
}
