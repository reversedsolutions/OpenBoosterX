using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Win32;

namespace BoosterX.Core;

public sealed class RegistryHiveHandler : IBoosterXService6
{
	private readonly IRegistry5 _registry5;

	public RegistryHiveHandler()
		: this(new RegistryService())
	{
	}

	internal RegistryHiveHandler(IRegistry5 registry5)
	{
		_registry5 = registry5 ?? throw new ArgumentNullException("registry");
	}

	public IReadOnlyList<string> ResolveString(RegistryHive hive, string text, RegistryView registryView = RegistryView.Default)
	{
		return _registry5.ResolveString(hive, text, registryView);
	}

	IReadOnlyList<string> IBoosterXService6.ResolveString(RegistryHive hive, string text, RegistryView registryView = RegistryView.Default)
	{

		return this.ResolveString(hive, text, registryView);
	}

	public IReadOnlyDictionary<string, KindModel2> ResolveReadOnlyDictionary(RegistryHive hive, string text, RegistryView registryView = RegistryView.Default)
	{
		return _registry5.ReadRegistryValue(hive, text, registryView).ToDictionary((KeyValuePair<string, NameModel3> keyValuePair3) => keyValuePair3.Key, (KeyValuePair<string, NameModel3> keyValuePair4) => CreateKindModel2(keyValuePair4.Value), StringComparer.OrdinalIgnoreCase);
	}

	IReadOnlyDictionary<string, KindModel2> IBoosterXService6.ResolveReadOnlyDictionary(RegistryHive hive, string text, RegistryView registryView = RegistryView.Default)
	{

		return this.ResolveReadOnlyDictionary(hive, text, registryView);
	}

	public object Compute(RegistryHive hive, string text, string text2, RegistryView registryView = RegistryView.Default)
	{
		return _registry5.ReadRegistryValue2(hive, text, text2, registryView);
	}

	object IBoosterXService6.Compute(RegistryHive hive, string text, string text2, RegistryView registryView = RegistryView.Default)
	{

		return this.Compute(hive, text, text2, registryView);
	}

	public RegistryValueKind? ResolveRegistryValueKind(RegistryHive hive, string text, string text2, RegistryView registryView = RegistryView.Default)
	{
		return _registry5.ReadRegistryValue3(hive, text, text2, registryView);
	}

	RegistryValueKind? IBoosterXService6.ResolveRegistryValueKind(RegistryHive hive, string text, string text2, RegistryView registryView = RegistryView.Default)
	{

		return this.ResolveRegistryValueKind(hive, text, text2, registryView);
	}

	public bool IsValidRegistryHive(RegistryHive hive, string text, RegistryView registryView = RegistryView.Default)
	{
		return _registry5.IsValidRegistryHive(hive, text, registryView);
	}

	bool IBoosterXService6.IsValidRegistryHive(RegistryHive hive, string text, RegistryView registryView = RegistryView.Default)
	{

		return this.IsValidRegistryHive(hive, text, registryView);
	}

	public void ApplyRegistryHive(RegistryHive hive, string text, string text2, object obj3, RegistryValueKind registryValueKind, RegistryView registryView = RegistryView.Default)
	{
		_registry5.WriteRegistryValue(hive, text, text2, obj3, registryValueKind, registryView);
	}

	void IBoosterXService6.ApplyRegistryHive(RegistryHive hive, string text, string text2, object obj3, RegistryValueKind registryValueKind, RegistryView registryView = RegistryView.Default)
	{

		this.ApplyRegistryHive(hive, text, text2, obj3, registryValueKind, registryView);
	}

	public void ApplyRegistryHive2(RegistryHive hive, string text, string text2, RegistryView registryView = RegistryView.Default)
	{
		_registry5.ReadRegistryValue4(hive, text, text2, registryView);
	}

	void IBoosterXService6.ApplyRegistryHive2(RegistryHive hive, string text, string text2, RegistryView registryView = RegistryView.Default)
	{

		this.ApplyRegistryHive2(hive, text, text2, registryView);
	}

	public void ApplyRegistryHive3(RegistryHive hive, string text, RegistryView registryView = RegistryView.Default)
	{
		_registry5.ReadRegistryValue5(hive, text, registryView);
	}

	void IBoosterXService6.ApplyRegistryHive3(RegistryHive hive, string text, RegistryView registryView = RegistryView.Default)
	{

		this.ApplyRegistryHive3(hive, text, registryView);
	}

	public void ApplyRegistryHive4(RegistryHive hive, string text, RegistryView registryView = RegistryView.Default)
	{
		_registry5.CleanupResources(hive, text, registryView);
	}

	void IBoosterXService6.ApplyRegistryHive4(RegistryHive hive, string text, RegistryView registryView = RegistryView.Default)
	{

		this.ApplyRegistryHive4(hive, text, registryView);
	}

	public ValuesModel2 ResolveValuesModel2(RegistryHive hive, string text, RegistryView registryView = RegistryView.Default)
	{
		return ResolveValuesModel2DictionaryEntry(_registry5.ResolveDictionaryEntry(hive, text, registryView));
	}

	ValuesModel2 IBoosterXService6.ResolveValuesModel2(RegistryHive hive, string text, RegistryView registryView = RegistryView.Default)
	{

		return this.ResolveValuesModel2(hive, text, registryView);
	}

	public void ApplyRegistryHive5(RegistryHive hive, string text, ValuesModel2 valuesModel2, RegistryView registryView = RegistryView.Default)
	{
		if (valuesModel2 == null)
		{
			throw new ArgumentNullException("snapshot");
		}
		_registry5.CleanupResources2(hive, text, ResolveDictionaryEntry(valuesModel2), registryView);
	}

	void IBoosterXService6.ApplyRegistryHive5(RegistryHive hive, string text, ValuesModel2 valuesModel2, RegistryView registryView = RegistryView.Default)
	{

		this.ApplyRegistryHive5(hive, text, valuesModel2, registryView);
	}

	private static KindModel2 CreateKindModel2(NameModel3 nameModel3)
	{
		return new KindModel2
		{
			Name = nameModel3.Name,
			Kind = nameModel3.GetRegistryValueKind(),
			Value = nameModel3.GetValue()
		};
	}

	private static ValuesModel2 ResolveValuesModel2DictionaryEntry(DictionaryEntry dictionaryEntry)
	{
		ValuesModel2 valuesModel = new ValuesModel2();
		foreach (KeyValuePair<string, NameModel3> item in dictionaryEntry.GetDictionary())
		{
			valuesModel.Values[item.Key] = CreateKindModel2(item.Value);
		}
		foreach (KeyValuePair<string, DictionaryEntry> item2 in dictionaryEntry.GetDictionary2())
		{
			valuesModel.SubKeys[item2.Key] = ResolveValuesModel2DictionaryEntry(item2.Value);
		}
		return valuesModel;
	}

	private static DictionaryEntry ResolveDictionaryEntry(ValuesModel2 valuesModel2)
	{
		DictionaryEntry dictionaryEntry = new DictionaryEntry();
		foreach (KeyValuePair<string, KindModel2> value in valuesModel2.Values)
		{
			Dictionary<string, NameModel3> dictionary = dictionaryEntry.GetDictionary();
			string key = value.Key;
			NameModel3 nameModel = new NameModel3();
			nameModel.Name = value.Value.Name;
			nameModel.SetRegistryValueKind(value.Value.Kind);
			nameModel.SetValue(value.Value.Value);
			dictionary[key] = nameModel;
		}
		foreach (KeyValuePair<string, ValuesModel2> subKey in valuesModel2.SubKeys)
		{
			dictionaryEntry.GetDictionary2()[subKey.Key] = ResolveDictionaryEntry(subKey.Value);
		}
		return dictionaryEntry;
	}
}
