using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Win32;

namespace BoosterX.Core;

internal sealed class RegistryService : IRegistry5
{
	public IReadOnlyList<string> ResolveString(RegistryHive hive, string text, RegistryView registryView = RegistryView.Default)
	{
		using RegistryKey registryKey = ReadRegistryValueRegistryHive(hive, text, registryView);
		string[] array;
		if (registryKey != null)
		{
			array = registryKey.GetSubKeyNames();
			if (array != null)
			{
				goto IL_001e;
			}
		}
		array = Array.Empty<string>();
		goto IL_001e;
		IL_001e:
		return array;
	}

	IReadOnlyList<string> IRegistry5.ResolveString(RegistryHive hive, string text, RegistryView registryView = RegistryView.Default)
	{

		return this.ResolveString(hive, text, registryView);
	}

	public IReadOnlyDictionary<string, NameModel3> ReadRegistryValue(RegistryHive hive, string text, RegistryView registryView = RegistryView.Default)
	{
		using RegistryKey registryKey = ReadRegistryValueRegistryHive(hive, text, registryView);
		Dictionary<string, NameModel3> dictionary = new Dictionary<string, NameModel3>(StringComparer.OrdinalIgnoreCase);
		if (registryKey == null)
		{
			return dictionary;
		}
		string[] valueNames = registryKey.GetValueNames();
		foreach (string text2 in valueNames)
		{
			NameModel3 nameModel = new NameModel3();
			nameModel.Name = text2;
			nameModel.SetRegistryValueKind(registryKey.GetValueKind(text2));
			nameModel.SetValue(Compute(registryKey.GetValue(text2, null, RegistryValueOptions.DoNotExpandEnvironmentNames)));
			dictionary[text2] = nameModel;
		}
		return dictionary;
	}

	IReadOnlyDictionary<string, NameModel3> IRegistry5.ReadRegistryValue(RegistryHive hive, string text, RegistryView registryView = RegistryView.Default)
	{

		return this.ReadRegistryValue(hive, text, registryView);
	}

	public object ReadRegistryValue2(RegistryHive hive, string text, string text2, RegistryView registryView = RegistryView.Default)
	{
		using RegistryKey registryKey = ReadRegistryValueRegistryHive(hive, text, registryView);
		return Compute(registryKey?.GetValue(text2, null, RegistryValueOptions.DoNotExpandEnvironmentNames));
	}

	object IRegistry5.ReadRegistryValue2(RegistryHive hive, string text, string text2, RegistryView registryView = RegistryView.Default)
	{

		return this.ReadRegistryValue2(hive, text, text2, registryView);
	}

	public RegistryValueKind? ReadRegistryValue3(RegistryHive hive, string text, string text2, RegistryView registryView = RegistryView.Default)
	{
		using RegistryKey registryKey = ReadRegistryValueRegistryHive(hive, text, registryView);
		if (registryKey != null)
		{
			try
			{
				return registryKey.GetValueKind(text2);
			}
			catch (ArgumentException)
			{
				return null;
			}
			catch (IOException)
			{
				return null;
			}
		}
		return null;
	}

	RegistryValueKind? IRegistry5.ReadRegistryValue3(RegistryHive hive, string text, string text2, RegistryView registryView = RegistryView.Default)
	{

		return this.ReadRegistryValue3(hive, text, text2, registryView);
	}

	public bool IsValidRegistryHive(RegistryHive hive, string text, RegistryView registryView = RegistryView.Default)
	{
		using RegistryKey registryKey = ReadRegistryValueRegistryHive(hive, text, registryView);
		return registryKey != null;
	}

	bool IRegistry5.IsValidRegistryHive(RegistryHive hive, string text, RegistryView registryView = RegistryView.Default)
	{

		return this.IsValidRegistryHive(hive, text, registryView);
	}

	public void WriteRegistryValue(RegistryHive hive, string text, string text2, object obj3, RegistryValueKind registryValueKind, RegistryView registryView = RegistryView.Default)
	{
		using RegistryKey registryKey = ResolveRegistryKeyRegistryHive(hive, text, registryView);
		registryKey.SetValue(text2, Compute(obj3), registryValueKind);
	}

	void IRegistry5.WriteRegistryValue(RegistryHive hive, string text, string text2, object obj3, RegistryValueKind registryValueKind, RegistryView registryView = RegistryView.Default)
	{

		this.WriteRegistryValue(hive, text, text2, obj3, registryValueKind, registryView);
	}

	public void ReadRegistryValue4(RegistryHive hive, string text, string text2, RegistryView registryView = RegistryView.Default)
	{
		using RegistryKey registryKey = ReadRegistryValue6(hive, text, registryView);
		if (registryKey != null && registryKey.GetValueNames().Contains(text2, StringComparer.OrdinalIgnoreCase))
		{
			registryKey.DeleteValue(text2, throwOnMissingValue: false);
		}
	}

	void IRegistry5.ReadRegistryValue4(RegistryHive hive, string text, string text2, RegistryView registryView = RegistryView.Default)
	{

		this.ReadRegistryValue4(hive, text, text2, registryView);
	}

	public void ReadRegistryValue5(RegistryHive hive, string text, RegistryView registryView = RegistryView.Default)
	{
		if (string.IsNullOrWhiteSpace(text))
		{
			return;
		}
		string text2 = FormatText(text);
		string subkey = FormatTextString(text);
		using RegistryKey registryKey = ResolveRegistryKey(hive, registryView);
		using RegistryKey registryKey2 = (string.IsNullOrWhiteSpace(text2) ? registryKey : registryKey.OpenSubKey(text2, writable: true));
		registryKey2?.DeleteSubKeyTree(subkey, throwOnMissingSubKey: false);
	}

	void IRegistry5.ReadRegistryValue5(RegistryHive hive, string text, RegistryView registryView = RegistryView.Default)
	{

		this.ReadRegistryValue5(hive, text, registryView);
	}

	public void CleanupResources(RegistryHive hive, string text, RegistryView registryView = RegistryView.Default)
	{
		using (ResolveRegistryKeyRegistryHive(hive, text, registryView))
		{
		}
	}

	void IRegistry5.CleanupResources(RegistryHive hive, string text, RegistryView registryView = RegistryView.Default)
	{

		this.CleanupResources(hive, text, registryView);
	}

	public DictionaryEntry ResolveDictionaryEntry(RegistryHive hive, string text, RegistryView registryView = RegistryView.Default)
	{
		using RegistryKey registryKey = ReadRegistryValueRegistryHive(hive, text, registryView);
		return (registryKey == null) ? new DictionaryEntry() : ReadRegistryValueRegistryKey(registryKey);
	}

	DictionaryEntry IRegistry5.ResolveDictionaryEntry(RegistryHive hive, string text, RegistryView registryView = RegistryView.Default)
	{

		return this.ResolveDictionaryEntry(hive, text, registryView);
	}

	public void CleanupResources2(RegistryHive hive, string text, DictionaryEntry dictionaryEntry, RegistryView registryView = RegistryView.Default)
	{
		if (dictionaryEntry == null)
		{
			throw new ArgumentNullException("snapshot");
		}
		using RegistryKey registryKey = ResolveRegistryKeyRegistryHive(hive, text, registryView);
		WriteRegistryValueRegistryKey(registryKey, dictionaryEntry);
	}

	void IRegistry5.CleanupResources2(RegistryHive hive, string text, DictionaryEntry dictionaryEntry, RegistryView registryView = RegistryView.Default)
	{

		this.CleanupResources2(hive, text, dictionaryEntry, registryView);
	}

	private static RegistryKey ResolveRegistryKey(RegistryHive hive, RegistryView registryView)
	{
		return RegistryKey.OpenBaseKey(hive, registryView);
	}

	private static RegistryKey ReadRegistryValueRegistryHive(RegistryHive hive, string text, RegistryView registryView)
	{
		RegistryKey registryKey = ResolveRegistryKey(hive, registryView);
		if (string.IsNullOrWhiteSpace(text))
		{
			return registryKey;
		}
		RegistryKey result = registryKey.OpenSubKey(text, writable: false);
		registryKey.Dispose();
		return result;
	}

	private static RegistryKey ReadRegistryValue6(RegistryHive hive, string text, RegistryView registryView)
	{
		RegistryKey registryKey = ResolveRegistryKey(hive, registryView);
		if (string.IsNullOrWhiteSpace(text))
		{
			return registryKey;
		}
		RegistryKey result = registryKey.OpenSubKey(text, writable: true);
		registryKey.Dispose();
		return result;
	}

	private static RegistryKey ResolveRegistryKeyRegistryHive(RegistryHive hive, string text, RegistryView registryView)
	{
		RegistryKey registryKey = ResolveRegistryKey(hive, registryView);
		if (string.IsNullOrWhiteSpace(text))
		{
			return registryKey;
		}
		RegistryKey result = registryKey.CreateSubKey(text);
		registryKey.Dispose();
		return result;
	}

	private static DictionaryEntry ReadRegistryValueRegistryKey(RegistryKey registryKey)
	{
		DictionaryEntry dictionaryEntry = new DictionaryEntry();
		string[] valueNames = registryKey.GetValueNames();
		foreach (string text in valueNames)
		{
			Dictionary<string, NameModel3> dictionary = dictionaryEntry.GetDictionary();
			NameModel3 nameModel = new NameModel3();
			nameModel.Name = text;
			nameModel.SetRegistryValueKind(registryKey.GetValueKind(text));
			nameModel.SetValue(Compute(registryKey.GetValue(text, null, RegistryValueOptions.DoNotExpandEnvironmentNames)));
			dictionary[text] = nameModel;
		}
		valueNames = registryKey.GetSubKeyNames();
		foreach (string text2 in valueNames)
		{
			using RegistryKey registryKey2 = registryKey.OpenSubKey(text2, writable: false);
			dictionaryEntry.GetDictionary2()[text2] = ((registryKey2 == null) ? new DictionaryEntry() : ReadRegistryValueRegistryKey(registryKey2));
		}
		return dictionaryEntry;
	}

	private static void WriteRegistryValueRegistryKey(RegistryKey registryKey, DictionaryEntry dictionaryEntry)
	{
		string[] valueNames = registryKey.GetValueNames();
		foreach (string text in valueNames)
		{
			if (!dictionaryEntry.GetDictionary().ContainsKey(text))
			{
				registryKey.DeleteValue(text, throwOnMissingValue: false);
			}
		}
		foreach (KeyValuePair<string, NameModel3> item in dictionaryEntry.GetDictionary())
		{
			registryKey.SetValue(item.Key, Compute(item.Value.GetValue()), item.Value.GetRegistryValueKind());
		}
		valueNames = registryKey.GetSubKeyNames();
		foreach (string text2 in valueNames)
		{
			if (!dictionaryEntry.GetDictionary2().ContainsKey(text2))
			{
				registryKey.DeleteSubKeyTree(text2, throwOnMissingSubKey: false);
			}
		}
		foreach (KeyValuePair<string, DictionaryEntry> item2 in dictionaryEntry.GetDictionary2())
		{
			using RegistryKey registryKey2 = registryKey.CreateSubKey(item2.Key);
			WriteRegistryValueRegistryKey(registryKey2, item2.Value);
		}
	}

	private static object Compute(object value)
	{
		if (value != null)
		{
			if (!(value is byte[] source))
			{
				if (!(value is string[] source2))
				{
					return value;
				}
				return source2.ToArray();
			}
			return source.ToArray();
		}
		return null;
	}

	private static string FormatText(string value)
	{
		int num = value.LastIndexOf('\\');
		if (num >= 0)
		{
			return value.Substring(0, num);
		}
		return string.Empty;
	}

	private static string FormatTextString(string value)
	{
		int num = value.LastIndexOf('\\');
		if (num >= 0)
		{
			return value.Substring(num + 1);
		}
		return value;
	}
}
