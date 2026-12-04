using System;
using System.Collections.Generic;
using GFinder.RegistryUtils;
using Microsoft.Win32;

namespace BoosterX.Core;

internal sealed class RegistryService4 : IDisposable, IRegistry3
{
	private readonly RegistryKey _registryKey;

	internal RegistryService4(GFinder.RegistryUtils.RegistryHive registryHive, Registry64Mode registry64Mode)
	{
		_registryKey = RegistryKey.OpenBaseKey(RegistryHiveHelper.ResolveRegistryHive(registryHive), RegistryHiveHelper.ResolveRegistryView(registry64Mode));
	}

	private RegistryService4(RegistryKey registryKey)
	{
		_registryKey = registryKey;
	}

	public IRegistry3 ResolveIRegistry3(string value)
	{
		RegistryKey registryKey = _registryKey.OpenSubKey(value);
		if (registryKey != null)
		{
			return new RegistryService4(registryKey);
		}
		return null;
	}

	IRegistry3 IRegistry3.ResolveIRegistry3(string value)
	{

		return this.ResolveIRegistry3(value);
	}

	public IEnumerable<string> GetString()
	{
		return _registryKey.GetSubKeyNames();
	}

	IEnumerable<string> IRegistry3.GetString()
	{

		return this.GetString();
	}

	public IEnumerable<string> GetString2()
	{
		return _registryKey.GetValueNames();
	}

	IEnumerable<string> IRegistry3.GetString2()
	{

		return this.GetString2();
	}

	public RegistryResult ReadRegistryValue(string value)
	{
		return RegistryHiveHelper.ResolveRegistryResult(_registryKey.GetValueKind(value));
	}

	RegistryResult IRegistry3.ReadRegistryValue(string value)
	{

		return this.ReadRegistryValue(value);
	}

	public string GetText()
	{
		return _registryKey.Name;
	}

	string IRegistry3.GetText()
	{

		return this.GetText();
	}

	public object Compute(string value)
	{
		return _registryKey.GetValue(value);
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
		_registryKey.Dispose();
	}

	void IDisposable.Dispose()
	{

		this.Dispose();
	}
}
