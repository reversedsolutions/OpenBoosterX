using Microsoft.Win32;

namespace BoosterX.Core;

internal interface IRegistry
{
	string ReadRegistryValue(RegistryHive hive, RegistryView registryView, string text2, string text3);

	string[] ReadRegistryValue2(RegistryHive hive, RegistryView registryView, string text2);
}
