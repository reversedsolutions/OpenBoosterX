using System;

namespace BoosterX.Core;

internal sealed class DisplayNameModel11
{
	public string Id { get; set; } = string.Empty;


	public string DisplayName { get; set; } = string.Empty;


	public bool RequiresPro { get; set; }

	public bool Enabled { get; set; } = true;


	public bool IsDefault { get; set; }

	public int SortOrder { get; set; }

	public bool SupportsImages { get; set; }

	public bool SupportsTools { get; set; } = true;


	public int? ContextWindow { get; set; }

	public int? MaxOutputTokens { get; set; }

	public bool SupportsReasoning { get; set; }

	public string[] ReasoningLevels { get; set; } = Array.Empty<string>();


	public string DefaultReasoningEffort { get; set; } = string.Empty;

}
