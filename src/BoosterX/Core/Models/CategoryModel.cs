using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class CategoryModel
{
	public string Id { get; set; }

	public string Category { get; set; }

	public string Verification { get; set; }

	public string TitleKey { get; set; }

	public string SummaryKey { get; set; }

	public string CausesKey { get; set; }

	public string ChecksKey { get; set; }

	public string CautionsKey { get; set; }

	public string ApplicabilityKey { get; set; }

	public string ConditionsKey { get; set; }

	public string EvidenceKey { get; set; }

	public string[] SourceUrls { get; set; } = Array.Empty<string>();


	public ChannelModel Rule { get; set; }

	internal IEnumerable<string> GetString()
	{
		return new BoosterX.Core.ArrayReadOnlyList<string>(new string[8] { TitleKey, SummaryKey, CausesKey, ChecksKey, CautionsKey, ApplicabilityKey, ConditionsKey, EvidenceKey });
	}
}
