using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Management;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Security;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;
using Microsoft.Win32;

namespace BoosterX.Core;

internal static class WmiQueryHelper11
{
	internal sealed class SubEntry
	{
		private string _text;

		private string _text2;

		private HashSet<string> _hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

		public string GetText()
		{
			return _text;
		}

		public void SetText(string value)
		{
			_text = value;
		}

		public string GetText2()
		{
			return _text2;
		}

		public void SetTextString(string value)
		{
			_text2 = value;
		}

		public HashSet<string> GetHashSet()
		{
			return _hashSet;
		}

		public void SetHashSet(HashSet<string> set)
		{
			_hashSet = set;
		}
	}

	public static FeaturesModel GetFeaturesModel()
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		Task<Dictionary<string, string>> task = Task.Run((Func<Dictionary<string, string>>)QueryWmi);
		Task<List<SubEntry>> task2 = Task.Run((Func<List<SubEntry>>)CreateSubEntry);
		Task.WaitAll(task, task2);
		Dictionary<string, string> result = task.Result;
		List<SubEntry> result2 = task2.Result;
		HashSet<string> set = new HashSet<string>(result2.SelectMany((SubEntry subEntry5) => subEntry5.GetHashSet()), StringComparer.OrdinalIgnoreCase);
		ReadRegistryValue(result, set);
		if (result.Count < 10)
		{
			throw new InvalidDataException($"Fast Windows Features collector returned only {result.Count} features.");
		}
		Dictionary<string, HashSet<string>> dictionary = ResolveDictionary(result2, new HashSet<string>(result.Keys, StringComparer.OrdinalIgnoreCase));
		if (dictionary.Count == 0)
		{
			throw new InvalidDataException("No CBS manifests matched the WMI feature set.");
		}
		Dictionary<string, List<StateModel>> dictionary2 = ResolveDictionaryReadOnlyDictionary(dictionary, result);
		CleanupResources(result, dictionary2);
		stopwatch.Stop();
		FeaturesModel featuresModel = new FeaturesModel();
		featuresModel.Features = result.OrderBy((KeyValuePair<string, string> keyValuePair6) => keyValuePair6.Key, StringComparer.OrdinalIgnoreCase).Select(delegate(KeyValuePair<string, string> keyValuePair7)
		{
			StateModel stateModel = new StateModel();
			stateModel.SetText(keyValuePair7.Key);
			stateModel.State = keyValuePair7.Value;
			return stateModel;
		}).ToList();
		featuresModel.SetDictionary(dictionary2);
		featuresModel.SetFlag(enabled: true);
		featuresModel.SetAmount(stopwatch.Elapsed.TotalMilliseconds);
		return featuresModel;
	}

	private static Dictionary<string, string> QueryWmi()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		EnumerationOptions options = new EnumerationOptions
		{
			ReturnImmediately = false,
			Rewindable = false,
			Timeout = TimeSpan.FromSeconds(3.0)
		};
		ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher(new ManagementScope("\\\\.\\root\\cimv2"), new ObjectQuery("SELECT Name, InstallState FROM Win32_OptionalFeature"), options);
		try
		{
			using ManagementObjectCollection managementObjectCollection = managementObjectSearcher.Get();
			foreach (ManagementObject item in managementObjectCollection)
			{
				using (item)
				{
					string text = item["Name"] as string;
					if (!string.IsNullOrWhiteSpace(text))
					{
						uint num = Convert.ToUInt32(item["InstallState"] ?? throw new InvalidDataException("WMI feature '" + text + "' has no InstallState."));
						Dictionary<string, string> dictionary2 = dictionary;
						string key = text;
						dictionary2[key] = num switch
						{
							1u => "Installed", 
							2u => "Staged", 
							3u => "Removed", 
							4u => throw new InvalidDataException("WMI feature '" + text + "' returned an unknown state."), 
							_ => throw new InvalidDataException($"WMI feature '{text}' returned unsupported state {num}."), 
						};
					}
				}
			}
			return dictionary;
		}
		finally
		{
			((IDisposable)managementObjectSearcher).Dispose();
		}
	}

	private static void ReadRegistryValue(IDictionary<string, string> map, ISet<string> set)
	{
		using RegistryKey registryKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64);
		using RegistryKey registryKey2 = registryKey.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Component Based Servicing\\Notifications\\OptionalFeatures", writable: false) ?? throw new InvalidDataException("CBS OptionalFeatures registry key was not found.");
		string[] subKeyNames = registryKey2.GetSubKeyNames();
		foreach (string text in subKeyNames)
		{
			if (map.ContainsKey(text) || !set.Contains(text))
			{
				continue;
			}
			using RegistryKey registryKey3 = registryKey2.OpenSubKey(text, writable: false);
			object obj = registryKey3?.GetValue("Removed");
			object obj2 = registryKey3?.GetValue("Selection");
			if (obj != null && Convert.ToInt32(obj) == 1)
			{
				map[text] = "Removed";
			}
			else if (obj2 != null)
			{
				map[text] = ((Convert.ToInt32(obj2) == 1) ? "Installed" : "Staged");
			}
		}
	}

	[HandleProcessCorruptedStateExceptions]
	[SecurityCritical]
	private static List<SubEntry> CreateSubEntry()
	{
		try
		{
			return ReadRegistryValue2();
		}
		catch (SEHException innerException)
		{
			throw new InvalidDataException("Native CBS package enumeration failed. The authoritative DISM fallback is required.", innerException);
		}
	}

	private static List<SubEntry> ReadRegistryValue2()
	{
		List<SubEntry> list = new List<SubEntry>();
		string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "servicing", "Packages");
		using RegistryKey registryKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64);
		using RegistryKey registryKey2 = registryKey.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Component Based Servicing\\Packages", writable: false) ?? throw new InvalidDataException("CBS Packages registry key was not found.");
		string[] subKeyNames = registryKey2.GetSubKeyNames();
		foreach (string text in subKeyNames)
		{
			using RegistryKey registryKey3 = registryKey2.OpenSubKey(text, writable: false);
			using RegistryKey registryKey4 = registryKey3?.OpenSubKey("Updates", writable: false);
			if (registryKey4 == null)
			{
				continue;
			}
			string[] valueNames = registryKey4.GetValueNames();
			if (valueNames.Length != 0)
			{
				string text2 = registryKey3.GetValue("InstallName") as string;
				SubEntry subEntry = new SubEntry();
				subEntry.SetText(text);
				subEntry.SetTextString(string.IsNullOrWhiteSpace(text2) ? null : Path.Combine(path, text2));
				subEntry.SetHashSet(new HashSet<string>(valueNames.Where((string value8) => !string.IsNullOrWhiteSpace(value8)), StringComparer.OrdinalIgnoreCase));
				list.Add(subEntry);
			}
		}
		return list;
	}

	private static Dictionary<string, HashSet<string>> ResolveDictionary(IEnumerable<SubEntry> items, ISet<string> set)
	{
		Dictionary<string, HashSet<string>> dictionary = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);
		foreach (SubEntry item in items)
		{
			string[] array = item.GetHashSet().Where(set.Contains).ToArray();
			if (array.Length != 0)
			{
				if (string.IsNullOrWhiteSpace(item.GetText2()))
				{
					throw new InvalidDataException("CBS package '" + item.GetText() + "' has matching features but no InstallName.");
				}
				FileInfo fileInfo = new FileInfo(item.GetText2());
				if (!fileInfo.Exists)
				{
					throw new FileNotFoundException("CBS manifest for package '" + item.GetText() + "' was not found.", item.GetText2());
				}
				if (fileInfo.Length <= 0L || fileInfo.Length > 16777216L)
				{
					throw new InvalidDataException($"CBS manifest '{item.GetText2()}' has an invalid size: {fileInfo.Length}.");
				}
				if (!dictionary.TryGetValue(item.GetText2(), out var value))
				{
					value = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
					dictionary[item.GetText2()] = value;
				}
				value.UnionWith(array);
			}
		}
		return dictionary;
	}

	private static Dictionary<string, List<StateModel>> ResolveDictionaryReadOnlyDictionary(IReadOnlyDictionary<string, HashSet<string>> map, IReadOnlyDictionary<string, string> map2)
	{
		Dictionary<string, HashSet<string>> dictionary = map2.Keys.ToDictionary((string value9) => value9, (string value10) => new HashSet<string>(StringComparer.OrdinalIgnoreCase), StringComparer.OrdinalIgnoreCase);
		XmlReaderSettings settings = new XmlReaderSettings
		{
			DtdProcessing = DtdProcessing.Prohibit,
			XmlResolver = null,
			IgnoreComments = true,
			IgnoreWhitespace = true,
			CloseInput = true
		};
		foreach (KeyValuePair<string, HashSet<string>> keyValuePair17 in map)
		{
			using XmlReader reader = XmlReader.Create(keyValuePair17.Key, settings);
			foreach (XElement item in XDocument.Load(reader, LoadOptions.None).Descendants().Where((XElement xElement2) => xElement2.Name.LocalName == "update" && xElement2.Parent?.Name.LocalName == "package" && keyValuePair17.Value.Contains((string)xElement2.Attribute("name"))))
			{
				string text = (string)item.Attribute("name");
				if (string.IsNullOrWhiteSpace(text) || !dictionary.TryGetValue(text, out var value18))
				{
					continue;
				}
				foreach (XElement item2 in item.Descendants().Where((XElement xElement11) => xElement11.Name.LocalName == "detectUpdate"))
				{
					foreach (XElement item3 in item2.Descendants().Where((XElement xElement12) => xElement12.Name.LocalName == "parent" || xElement12.Name.LocalName == "update"))
					{
						string text2 = (string)item3.Attribute("name");
						if (!string.IsNullOrWhiteSpace(text2) && !string.Equals(text, text2, StringComparison.OrdinalIgnoreCase))
						{
							value18.Add(text2);
						}
					}
				}
			}
		}
		return dictionary.ToDictionary((KeyValuePair<string, HashSet<string>> keyValuePair13) => keyValuePair13.Key, (KeyValuePair<string, HashSet<string>> keyValuePair16) => keyValuePair16.Value.OrderBy((string value14) => value14, StringComparer.OrdinalIgnoreCase).Select(delegate(string value17)
		{
			StateModel stateModel = new StateModel();
			stateModel.SetText(value17);
			stateModel.State = (map2.TryGetValue(value17, out var value19) ? value19 : "Unknown");
			return stateModel;
		}).ToList(), StringComparer.OrdinalIgnoreCase);
	}

	private static void CleanupResources(IReadOnlyDictionary<string, string> map, IReadOnlyDictionary<string, List<StateModel>> map2)
	{
		if (map2.Count != map.Count)
		{
			throw new InvalidDataException("Fast parent graph does not cover every feature.");
		}
		int num = 0;
		foreach (KeyValuePair<string, List<StateModel>> item in map2)
		{
			foreach (StateModel item2 in item.Value)
			{
				if (!string.IsNullOrWhiteSpace(item2.GetText()))
				{
					if (!string.Equals(item.Key, item2.GetText(), StringComparison.OrdinalIgnoreCase))
					{
						num++;
						continue;
					}
					throw new InvalidDataException("Feature '" + item.Key + "' references itself as parent.");
				}
				throw new InvalidDataException("Feature '" + item.Key + "' has an empty parent name.");
			}
		}
		if (num == 0)
		{
			throw new InvalidDataException("Fast Windows Features collector returned an empty parent graph.");
		}
	}
}
