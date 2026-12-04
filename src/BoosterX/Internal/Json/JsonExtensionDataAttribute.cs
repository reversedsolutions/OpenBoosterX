using System;

namespace BoosterX.Internal.Json;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
internal sealed class JsonExtensionDataAttribute : Attribute
{
	public bool IsEnabled { get; set; }

	public bool IsEnabled2 { get; set; }

	public JsonExtensionDataAttribute()
	{
		IsEnabled = true;
		IsEnabled2 = true;
	}
}
