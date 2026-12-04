namespace BoosterX.Core;

internal interface IRegistry4
{
	void CleanupResources(string value, string text, string text2, string text3);

	void ReadRegistryValue(string value);

	StringData3 ReadRegistryValue2(string value);
}
