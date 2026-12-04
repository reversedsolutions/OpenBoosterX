using System.Collections.Generic;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class ValueTypesDto
{
	internal string _valueName;

	[JsonProperty("ValueTypes")]
	internal List<string> ValueTypes { get; set; }

	[JsonProperty("Value")]
	internal string Value { get; set; }

	[JsonProperty("ValueName")]
	internal string ValueName
	{
		get
		{
			return _valueName;
		}
		set
		{
			_valueName = value;
		}
	}

	[JsonProperty("LocValue")]
	internal bool LocValue { get; set; }

	[JsonIgnore]
	internal string Name
	{
		get
		{
			if (!(Value == "Null"))
			{
				return Value;
			}
			return LocalizationService.GetString("Remove");
		}
	}

	[JsonIgnore]
	internal bool IsEnabled => ValueTypes.Contains("OPTIMAL");

	[JsonIgnore]
	internal bool IsEnabled2 => ValueTypes.Contains("ON");

	[JsonIgnore]
	internal bool IsEnabled3 => ValueTypes.Contains("OFF");

	[JsonIgnore]
	internal bool IsEnabled4 => ValueTypes.Contains("BEST");

	[JsonIgnore]
	internal bool IsEnabled5 => ValueTypes.Contains("DEFAULT");

	internal bool ContainsItem()
	{
		if (ValueTypes.Contains("BEST"))
		{
			return ValueTypes.Contains("ON");
		}
		return false;
	}

	internal bool ContainsItem2()
	{
		return ValueTypes.Contains("OPTIMAL");
	}

	internal bool ContainsItem3()
	{
		if (ValueTypes.Contains("DEFAULT"))
		{
			return ValueTypes.Contains("ON");
		}
		return false;
	}

	internal bool ContainsItem4()
	{
		if (ValueTypes.Contains("DEFAULT"))
		{
			return ValueTypes.Contains("BEST");
		}
		return false;
	}

	internal bool ContainsItem5()
	{
		if (ValueTypes.Contains("DEFAULT") && ValueTypes.Contains("BEST"))
		{
			return ValueTypes.Contains("OFF");
		}
		return false;
	}

	internal bool ContainsItem6()
	{
		if (ValueTypes.Contains("DEFAULT") && ValueTypes.Contains("BEST"))
		{
			return ValueTypes.Contains("ON");
		}
		return false;
	}
}
