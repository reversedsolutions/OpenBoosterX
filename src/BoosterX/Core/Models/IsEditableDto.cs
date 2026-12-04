using System;
using System.Collections.Generic;
using System.Linq;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class IsEditableDto
{
	[JsonProperty("Id")]
	internal Guid Id { get; set; }

	[JsonProperty("IsEditable")]
	internal bool IsEditable { get; set; }

	[JsonProperty("IsBlocked")]
	internal bool IsBlocked { get; set; }

	[JsonProperty("Name")]
	internal string Name { get; set; }

	[JsonProperty("Description")]
	internal string Description { get; set; }

	[JsonProperty("ExpDesc")]
	internal string ExpDesc { get; set; }

	[JsonProperty("WillBrake")]
	internal List<string> WillBrake { get; set; } = new List<string>();


	[JsonProperty("Alert")]
	internal List<string> Alert { get; set; } = new List<string>();


	[JsonProperty("Level")]
	internal int Level { get; set; }

	[JsonProperty("Group")]
	internal string Group { get; set; } = string.Empty;


	[JsonProperty("Category")]
	internal string Category { get; set; } = string.Empty;


	[JsonProperty("PowerSchemesForImport")]
	internal int PowerSchemesForImport { get; set; }

	[JsonProperty("IconPath")]
	internal string IconPath { get; set; }

	[JsonProperty("RamInMB")]
	internal int RamInMB { get; set; }

	[JsonProperty("RamUsageSources")]
	internal ServicesDto RamUsageSources { get; set; } = new ServicesDto();


	[JsonProperty("ControlledServices")]
	internal List<string> ControlledServices { get; set; } = new List<string>();


	[JsonProperty("Arguments")]
	internal List<string> Arguments { get; set; }

	[JsonProperty("NoSupport")]
	internal List<string> NoSupport { get; set; } = new List<string>();


	[JsonProperty("OffWith")]
	internal List<string> OffWith { get; set; }

	[JsonProperty("OnWith")]
	internal List<string> OnWith { get; set; }

	[JsonProperty("Type")]
	internal string Type { get; set; }

	[JsonProperty("Tweaks")]
	internal List<TweakTypeDto> Tweaks { get; set; }

	internal bool ContainsItem()
	{
		List<string> arguments = Arguments;
		if (arguments == null || !arguments.Contains("EXPERIMENTAL"))
		{
			return NoSupport?.Contains("EXPERIMENTAL") ?? false;
		}
		return true;
	}

	internal bool CreateBoolean()
	{
		return Tweaks.Any((TweakTypeDto tweakTypeDto3) => tweakTypeDto3.CreateBoolean());
	}

	internal bool Validate()
	{
		if (Type != "DOUBLE")
		{
			return true;
		}
		return Tweaks.All((TweakTypeDto tweakTypeDto4) => tweakTypeDto4.Values.Count() == 2);
	}

	internal bool Validate2()
	{
		if (Type != "DOUBLE")
		{
			return true;
		}
		foreach (TweakTypeDto tweak in Tweaks)
		{
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			bool flag4 = false;
			foreach (ValueTypesDto value in tweak.Values)
			{
				if (value.IsEnabled2)
				{
					flag = true;
				}
				if (value.IsEnabled3)
				{
					flag2 = true;
				}
				if (value.IsEnabled4)
				{
					flag3 = true;
				}
				if (value.IsEnabled5)
				{
					flag4 = true;
				}
			}
			if (!flag || !flag2 || !flag3 || !flag4)
			{
				return false;
			}
		}
		return true;
	}

	internal bool Validate3()
	{
		if (Type != "DOUBLE")
		{
			return true;
		}
		foreach (TweakTypeDto tweak in Tweaks)
		{
			foreach (ValueTypesDto value in tweak.Values)
			{
				if (!value.IsEnabled2 || !value.IsEnabled3)
				{
					if (value.IsEnabled4 && value.IsEnabled5)
					{
						return false;
					}
					continue;
				}
				return false;
			}
		}
		return true;
	}

	internal bool CreateBoolean2()
	{
		return Tweaks.Any((TweakTypeDto tweakTypeDto5) => tweakTypeDto5.CreateBoolean2());
	}

	internal bool CreateBoolean3()
	{
		return Tweaks.Any((TweakTypeDto tweakTypeDto6) => tweakTypeDto6.CreateBoolean5());
	}

	internal bool CreateBoolean4()
	{
		return Tweaks.Any((TweakTypeDto tweakTypeDto7) => tweakTypeDto7.CreateBoolean6());
	}

	internal bool CreateBoolean5()
	{
		return Tweaks.Any((TweakTypeDto tweakTypeDto8) => tweakTypeDto8.CreateBoolean7());
	}

	internal bool CreateBoolean6()
	{
		return Tweaks.Any((TweakTypeDto tweakTypeDto9) => tweakTypeDto9.CreateBoolean3());
	}

	internal bool CreateBoolean7()
	{
		return Tweaks.Any((TweakTypeDto tweakTypeDto10) => tweakTypeDto10.CreateBoolean4());
	}

	internal string FormatText(bool enabled)
	{
		if (Tweaks.Any((TweakTypeDto tweakTypeDto11) => tweakTypeDto11.TweakType == "CHECK"))
		{
			return TweakCheckerService.FormatTextString(Tweaks.First((TweakTypeDto tweakTypeDto12) => tweakTypeDto12.TweakType == "CHECK").Path);
		}
		return TweakCheckerService.FormatTextIsEditableDto(this, enabled);
	}

	internal string GetText()
	{
		return TweakCheckerService.FormatText2(this);
	}

	internal string FormatTextString(string value)
	{
		return TweakCheckerService.FormatText3(this, value);
	}
}
