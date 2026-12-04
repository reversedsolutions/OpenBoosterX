using Microsoft.Win32;

namespace BoosterX.Core;

public sealed class KindModel2
{
	public string Name { get; set; } = string.Empty;


	public RegistryValueKind Kind { get; set; }

	public object Value { get; set; }
}
