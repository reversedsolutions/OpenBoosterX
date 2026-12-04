using System;
using System.Collections.Generic;
using System.Linq;
using BoosterX.Domain.Tweaks;
using BoosterX.Internal.Json;
using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class DateTimeManager3
{
	[JsonProperty("D")]
	public DateTime Timestamp { get; set; }

	[JsonProperty("V")]
	public string Name { get; set; } = string.Empty;


	[JsonProperty("M")]
	public TweakingMode? TweakingMode { get; set; }

	[JsonIgnore]
	public bool IsEnabled
	{
		get
		{
			if (TweakingMode.HasValue)
			{
				return Enum.IsDefined(typeof(TweakingMode), TweakingMode.Value);
			}
			return false;
		}
	}

	[JsonProperty("P")]
	public List<TypeDto2> Items { get; set; } = new List<TypeDto2>();


	public TypeDto2 ResolveTypeDto2(AutorunsMode autorunsMode, string text)
	{
		return Items.FirstOrDefault((TypeDto2 typeDto26) => typeDto26.Type == autorunsMode && typeDto26.Name == text) ?? null;
	}

	public List<TypeDto2> ResolveTypeDto2AutorunsMode(AutorunsMode autorunsMode)
	{
		return Items.FindAll((TypeDto2 typeDto24) => typeDto24.Type == autorunsMode) ?? null;
	}

	public bool CreateBoolean(AutorunsMode autorunsMode)
	{
		return Items.Any((TypeDto2 typeDto22) => typeDto22.Type == autorunsMode);
	}
}
