using System;
using System.Collections.Generic;

namespace PIManagerX.Audio;

internal static class AudioEffectNames
{
	private static readonly IDictionary<Guid, string> Names = new Dictionary<Guid, string>
	{
		[new Guid("6F64ADBE-8211-11E2-8C70-2C27D7F001FA")] = "Acoustic echo cancellation",
		[new Guid("6F64ADBF-8211-11E2-8C70-2C27D7F001FA")] = "Noise suppression",
		[new Guid("6F64ADC0-8211-11E2-8C70-2C27D7F001FA")] = "Automatic gain control",
		[new Guid("6F64ADC1-8211-11E2-8C70-2C27D7F001FA")] = "Beam forming",
		[new Guid("6F64ADC3-8211-11E2-8C70-2C27D7F001FA")] = "Equalizer",
		[new Guid("6F64ADC4-8211-11E2-8C70-2C27D7F001FA")] = "Loudness equalizer",
		[new Guid("6F64ADC5-8211-11E2-8C70-2C27D7F001FA")] = "Bass boost",
		[new Guid("6F64ADC6-8211-11E2-8C70-2C27D7F001FA")] = "Virtual surround",
		[new Guid("6F64ADC7-8211-11E2-8C70-2C27D7F001FA")] = "Virtual headphones",
		[new Guid("6F64ADC8-8211-11E2-8C70-2C27D7F001FA")] = "Speaker fill",
		[new Guid("6F64ADC9-8211-11E2-8C70-2C27D7F001FA")] = "Room correction",
		[new Guid("6F64ADCA-8211-11E2-8C70-2C27D7F001FA")] = "Bass management",
		[new Guid("6F64ADCE-8211-11E2-8C70-2C27D7F001FA")] = "Dynamic range compression",
		[new Guid("6F64ADCF-8211-11E2-8C70-2C27D7F001FA")] = "Far field beam forming",
		[new Guid("6F64ADD0-8211-11E2-8C70-2C27D7F001FA")] = "Deep noise suppression"
	};

	internal static string GetName(Guid effectId)
	{
		if (!Names.TryGetValue(effectId, out var value))
		{
			return effectId.ToString("D");
		}
		return value;
	}
}
