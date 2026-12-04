using System.ComponentModel;

namespace BoosterX.UI;

public enum MsiXMode
{
	[Description("MSI-X")]
	MsiX,
	[Description("MSI")]
	Msi,
	[Description("Legacy")]
	Legacy
}
