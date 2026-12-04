using System.Collections.Generic;
using Microsoft.Win32;

namespace BoosterX.Core;

public interface IBoosterXService6
{
	IReadOnlyList<string> ResolveString(RegistryHive hive, string text, RegistryView registryView);

	IReadOnlyDictionary<string, KindModel2> ResolveReadOnlyDictionary(RegistryHive hive, string text, RegistryView registryView);

	object Compute(RegistryHive hive, string text, string text2, RegistryView registryView);

	RegistryValueKind? ResolveRegistryValueKind(RegistryHive hive, string text, string text2, RegistryView registryView);

	bool IsValidRegistryHive(RegistryHive hive, string text, RegistryView registryView);

	void ApplyRegistryHive(RegistryHive hive, string text, string text2, object obj3, RegistryValueKind registryValueKind, RegistryView registryView);

	void ApplyRegistryHive2(RegistryHive hive, string text, string text2, RegistryView registryView);

	void ApplyRegistryHive3(RegistryHive hive, string text, RegistryView registryView);

	void ApplyRegistryHive4(RegistryHive hive, string text, RegistryView registryView);

	ValuesModel2 ResolveValuesModel2(RegistryHive hive, string text, RegistryView registryView);

	void ApplyRegistryHive5(RegistryHive hive, string text, ValuesModel2 valuesModel2, RegistryView registryView);
}
