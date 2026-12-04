using Microsoft.Win32;

namespace BoosterX.Core;

public sealed class HiveModel2
{
	public RegistryHive Hive { get; set; }

	public string SubKeyPath { get; set; } = string.Empty;


	public ValuesModel2 Tree { get; set; } = new ValuesModel2();

}
