using System;
using System.Collections.Generic;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class NameDto2
{
	[JsonProperty("name")]
	internal string Name { get; set; }

	[JsonProperty("description")]
	internal string Description { get; set; }

	[JsonProperty("warning")]
	internal string Warning { get; set; }

	[JsonProperty("type")]
	internal string Type { get; set; }

	[JsonProperty("header")]
	internal string Header { get; set; }

	[JsonProperty("iconPath")]
	internal string IconPath { get; set; }

	[JsonProperty("isPRO")]
	internal bool IsPRO { get; set; }

	[JsonProperty("paths")]
	internal List<string> Paths { get; set; }

	[JsonProperty("includeInsideFolders")]
	internal bool IncludeInsideFolders { get; set; }

	[JsonProperty("searchPattern")]
	internal string SearchPattern { get; set; }

	[JsonProperty("operation")]
	internal string Operation { get; set; }

	[JsonProperty("minAgeDays")]
	internal int MinAgeDays { get; set; }

	[JsonProperty("excludePatterns")]
	internal List<string> ExcludePatterns { get; set; }

	[JsonProperty("deleteEmptyDirectories")]
	internal bool DeleteEmptyDirectories { get; set; }

	[JsonProperty("requiredProcessesClosed")]
	internal List<string> RequiredProcessesClosed { get; set; }

	[JsonProperty("requiredServices")]
	internal List<string> RequiredServices { get; set; }

	[JsonProperty("serviceMode")]
	internal string ServiceMode { get; set; }

	[JsonProperty("riskLevel")]
	internal string RiskLevel { get; set; }

	[JsonProperty("minimumWindowsBuild")]
	internal int MinimumWindowsBuild { get; set; }

	[JsonProperty("maximumWindowsBuild")]
	internal int MaximumWindowsBuild { get; set; }

	internal bool Matches()
	{
		return string.Equals(RiskLevel, "Low", StringComparison.OrdinalIgnoreCase);
	}
}
