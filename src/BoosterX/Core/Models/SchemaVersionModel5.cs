using System.Collections.Generic;

namespace BoosterX.Core;

public sealed class SchemaVersionModel5
{
	public int SchemaVersion { get; set; }

	public VersionModel5 Extractor { get; set; } = new VersionModel5();


	public string FirmwareSha256 { get; set; } = string.Empty;


	public string Language { get; set; } = string.Empty;


	public List<KeyModel12> FormSets { get; set; } = new List<KeyModel12>();


	public List<KeyModel17> Forms { get; set; } = new List<KeyModel17>();


	public List<KeyModel7> References { get; set; } = new List<KeyModel7>();


	public List<KeyModel11> VarStores { get; set; } = new List<KeyModel11>();


	public List<KeyModel14> Questions { get; set; } = new List<KeyModel14>();


	public List<EffectModel> Conditions { get; set; } = new List<EffectModel>();


	public List<SeverityModel> Diagnostics { get; set; } = new List<SeverityModel>();

}
