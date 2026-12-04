using System;
using System.Collections.Generic;
using System.Linq;
using GFinder.RegistryUtils;

namespace BoosterX.Core;

internal sealed class RegistryHiveManager : IDisposable, IRegistry3
{
	private readonly RegistryHive _registryHive;

	private readonly string _text2;

	private readonly string _name;

	private readonly RegistryHiveManager _registryHiveManager;

	private readonly Dictionary<string, RegistryHiveManager> _cache = new Dictionary<string, RegistryHiveManager>(StringComparer.OrdinalIgnoreCase);

	private readonly Dictionary<string, object> _cache2 = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);

	internal RegistryHiveManager(RegistryHive registryHive, string text)
	{
		_registryHive = registryHive;
		_text2 = text;
		_name = _text2;
		_registryHiveManager = this;
	}

	internal RegistryHiveManager(RegistryHive registryHive, RegistryHiveManager registryHiveManager, string text2)
	{
		_registryHive = registryHive;
		_registryHiveManager = registryHiveManager;
		_text2 = text2;
		_name = registryHiveManager._name + "\\" + _text2;
	}

	public RegistryHiveManager GetRegistryHiveManager()
	{
		return _registryHiveManager;
	}

	public RegistryHiveManager ResolveRegistryHiveManager(string value)
	{
		if (_cache.TryGetValue(value, out var value2))
		{
			return value2;
		}
		value2 = new RegistryHiveManager(_registryHive, this, value);
		_cache.Add(value, value2);
		return value2;
	}

	public void AddEntry(string value, object target)
	{
		if (!_cache2.ContainsKey(value))
		{
			_cache2.Add(value, target);
		}
	}

	public IRegistry3 ResolveIRegistry3(string value)
	{
		value = value.Replace('/', '\\');
		string[] array = value.Split('\\').Select((string value3) => value3.Trim()).Where((string value4) => !string.IsNullOrEmpty(value4))
			.ToArray();
		if (_cache.TryGetValue(array[0], out var value6))
		{
			if (array.Length != 1)
			{
				return value6.ResolveIRegistry3(array.Skip(1).Aggregate((string value5, string text5P1) => value5 + "\\" + text5P1));
			}
			return value6;
		}
		if (string.Equals(_text2, "Software", StringComparison.OrdinalIgnoreCase) && _cache.TryGetValue("Wow6432Node", out var value7))
		{
			return value7.ResolveIRegistry3(value);
		}
		return null;
	}

	IRegistry3 IRegistry3.ResolveIRegistry3(string value)
	{

		return this.ResolveIRegistry3(value);
	}

	public IEnumerable<string> GetString()
	{
		return _cache.Keys;
	}

	IEnumerable<string> IRegistry3.GetString()
	{

		return this.GetString();
	}

	public IEnumerable<string> GetString2()
	{
		return _cache2.Keys;
	}

	IEnumerable<string> IRegistry3.GetString2()
	{

		return this.GetString2();
	}

	public RegistryResult ReadRegistryValue(string value)
	{
		throw new NotSupportedException();
	}

	RegistryResult IRegistry3.ReadRegistryValue(string value)
	{

		return this.ReadRegistryValue(value);
	}

	public string GetText()
	{
		return _name;
	}

	string IRegistry3.GetText()
	{

		return this.GetText();
	}

	public string GetText2()
	{
		return _text2;
	}

	public object Compute(string value)
	{
		if (value == null)
		{
			return _registryHiveManager.Compute(_text2);
		}
		_cache2.TryGetValue(value, out var value2);
		return value2;
	}

	object IRegistry3.Compute(string value)
	{

		return this.Compute(value);
	}

	public bool TryGetValue(string value, out object target)
	{
		target = Compute(value);
		return target != null;
	}

	bool IRegistry3.TryGetValue(string value, out object target)
	{

		return this.TryGetValue(value, out target);
	}

	public string FormatText(string value)
	{
		return Compute(value) as string;
	}

	string IRegistry3.FormatText(string value)
	{

		return this.FormatText(value);
	}

	public bool TryGetValue2(string value, out string text)
	{
		text = null;
		if (Compute(value) is string text2)
		{
			text = text2;
			return true;
		}
		return false;
	}

	bool IRegistry3.TryGetValue2(string value, out string text)
	{

		return this.TryGetValue2(value, out text);
	}

	public void Dispose()
	{
	}

	void IDisposable.Dispose()
	{

		this.Dispose();
	}
}
