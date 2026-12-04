using System.Collections.Generic;

namespace BoosterX.Core;

public sealed class DisplayNameModel13
{
	public string Id { get; set; } = string.Empty;


	public string DisplayName { get; set; } = string.Empty;


	public string Description { get; set; } = string.Empty;


	public string BiosKey { get; set; } = string.Empty;


	public string RecommendedValue { get; set; } = string.Empty;


	public string RiskLevel { get; set; } = "Low";


	public bool RequiresReboot { get; set; } = true;


	public string Vendor { get; set; } = "AMI";


	public bool Enabled { get; set; } = true;


	public List<string> AllowedValues { get; set; } = new List<string>();

}
