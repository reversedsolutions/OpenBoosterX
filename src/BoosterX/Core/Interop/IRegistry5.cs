using System.Collections.Generic;
using Microsoft.Win32;

namespace BoosterX.Core;

internal interface IRegistry5
{
	IReadOnlyList<string> ResolveString(RegistryHive hive, string text, RegistryView registryView);

	IReadOnlyDictionary<string, NameModel3> ReadRegistryValue(RegistryHive hive, string text, RegistryView registryView);

	object ReadRegistryValue2(RegistryHive hive, string text, string text2, RegistryView registryView);

	RegistryValueKind? ReadRegistryValue3(RegistryHive hive, string text, string text2, RegistryView registryView);

	bool IsValidRegistryHive(RegistryHive hive, string text, RegistryView registryView);

	void WriteRegistryValue(RegistryHive hive, string text, string text2, object obj3, RegistryValueKind registryValueKind, RegistryView registryView);

	void ReadRegistryValue4(RegistryHive hive, string text, string text2, RegistryView registryView);

	void ReadRegistryValue5(RegistryHive hive, string text, RegistryView registryView);

	void CleanupResources(RegistryHive hive, string text, RegistryView registryView);

	DictionaryEntry ResolveDictionaryEntry(RegistryHive hive, string text, RegistryView registryView);

	void CleanupResources2(RegistryHive hive, string text, DictionaryEntry dictionaryEntry, RegistryView registryView);
}
