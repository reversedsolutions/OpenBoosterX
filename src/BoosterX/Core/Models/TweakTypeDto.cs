using System.Collections.Generic;
using System.Linq;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class TweakTypeDto
{
	[JsonProperty("TweakType")]
	internal string TweakType { get; set; }

	[JsonProperty("Path")]
	internal string Path { get; set; }

	[JsonProperty("Key")]
	internal string Key { get; set; }

	[JsonProperty("ValueFormat")]
	internal string ValueFormat { get; set; } = "Null";


	[JsonProperty("Values")]
	internal List<ValueTypesDto> Values { get; set; }

	[JsonIgnore]
	internal bool IsEnabled => false;

	[JsonIgnore]
	internal string Name => TweakType switch
	{
		"REG" => "REG", 
		"MDM" => "MDM", 
		"BAT" => "BAT", 
		"WABF" => "WABF", 
		"TASK" => "TASK", 
		"IMPORT" => "IMPORT", 
		"DEVICE" => "DEVICE", 
		"SCRIPT" => "SCRIPT", 
		"REG_SZ" => "REG", 
		"BCDEDIT" => "BCDEDIT", 
		"WEVTUTIL" => "WEVTUTIL", 
		"REG_BINARY" => "REG", 
		"REG_MULTI_SZ" => "REG", 
		"REG_EXPAND_SZ" => "REG", 
		_ => "UNKNOWN", 
	};

	[JsonIgnore]
	internal string REG_DWORD
	{
		get
		{
			return TweakType switch
			{
				"REG_MULTI_SZ" => "REG_MULTI_SZ", 
				"REG_EXPAND_SZ" => "REG_EXPAND_SZ", 
				"REG_BINARY" => "REG_BINARY", 
				"REG_SZ" => "REG_SZ", 
				"REG" => "REG_DWORD", 
				_ => "HIDE", 
			};
		}
		set
		{
			if (value == "REG_DWORD")
			{
				TweakType = "REG";
			}
			else
			{
				TweakType = value;
			}
		}
	}

	internal bool Validate()
	{
		return ValueFormat == "HEX";
	}

	internal bool CreateBoolean()
	{
		return Values.Any((ValueTypesDto valueTypesDto3) => valueTypesDto3.ContainsItem());
	}

	internal bool CreateBoolean2()
	{
		return Values.Any((ValueTypesDto valueTypesDto4) => valueTypesDto4.ContainsItem2());
	}

	internal bool CreateBoolean3()
	{
		return Values.Any((ValueTypesDto valueTypesDto5) => valueTypesDto5.IsEnabled4);
	}

	internal bool CreateBoolean4()
	{
		return Values.Any((ValueTypesDto valueTypesDto6) => valueTypesDto6.ContainsItem3());
	}

	internal bool CreateBoolean5()
	{
		return Values.Any((ValueTypesDto valueTypesDto7) => valueTypesDto7.ContainsItem4());
	}

	internal bool CreateBoolean6()
	{
		return Values.Any((ValueTypesDto valueTypesDto8) => valueTypesDto8.ContainsItem5());
	}

	internal bool CreateBoolean7()
	{
		return Values.Any((ValueTypesDto valueTypesDto9) => valueTypesDto9.ContainsItem6());
	}
}
