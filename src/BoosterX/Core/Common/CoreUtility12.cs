using System.Collections.Generic;

namespace BoosterX.Core;

public static class CoreUtility12
{
	public static List<string> List = new List<string> { "ROOT\\umbus", "ROOT\\vdrvroot", "ROOT\\NdisVirtualBus", "ROOT\\CompositeBus" };

	public static List<string> List2 = new List<string> { "ROOT\\CompositeBus", "ROOT\\umbus", "ROOT\\vdrvroot", "ROOT\\NdisVirtualBus" };

	public static List<DescriptionModel4> List3 = new List<DescriptionModel4>
	{
		new DescriptionModel4
		{
			Id = "root\\umbus",
			Description = LocalizationService.GetString(string.Empty)
		},
		new DescriptionModel4
		{
			Id = "ROOT\\VID",
			Description = LocalizationService.GetString(string.Empty)
		},
		new DescriptionModel4
		{
			Id = "ROOT\\vdrvroot",
			Description = LocalizationService.GetString(string.Empty)
		},
		new DescriptionModel4
		{
			Id = "ROOT\\NdisVirtualBus",
			Description = LocalizationService.GetString(string.Empty)
		},
		new DescriptionModel4
		{
			Id = "ROOT\\CompositeBus",
			Description = LocalizationService.GetString(string.Empty)
		},
		new DescriptionModel4
		{
			Id = "ACPI\\VEN_PNP&DEV_0103",
			Description = LocalizationService.GetString(string.Empty)
		},
		new DescriptionModel4
		{
			Id = "ACPI\\VEN_PNP&DEV_0000",
			Description = LocalizationService.GetString(string.Empty)
		},
		new DescriptionModel4
		{
			Id = "ROOT\\RDPBUS",
			Description = LocalizationService.GetString(string.Empty)
		},
		new DescriptionModel4
		{
			Id = "ACPI\\VEN_PNP&DEV_0C04",
			Description = LocalizationService.GetString(string.Empty)
		}
	};
}
