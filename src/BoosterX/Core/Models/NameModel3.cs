using Microsoft.Win32;

namespace BoosterX.Core;

internal sealed class NameModel3
{
	private RegistryValueKind _registryValueKind;

	private object __value;

	internal string Name { get; set; } = string.Empty;


	internal RegistryValueKind GetRegistryValueKind()
	{
		return _registryValueKind;
	}

	internal void SetRegistryValueKind(RegistryValueKind registryValueKind)
	{
		_registryValueKind = registryValueKind;
	}

	internal object GetValue()
	{
		return __value;
	}

	internal void SetValue(object value)
	{
		__value = value;
	}
}
