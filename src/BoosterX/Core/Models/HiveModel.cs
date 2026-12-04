using Microsoft.Win32;

namespace BoosterX.Core;

public sealed class HiveModel
{
	public RegistryHive Hive { get; set; }

	public string SubKeyPath { get; set; } = string.Empty;


	public string Name { get; set; } = string.Empty;


	public bool Exists { get; set; }

	public RegistryValueKind Kind { get; set; }

	public object Value { get; set; }
}
