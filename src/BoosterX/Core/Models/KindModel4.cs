using System;
using System.Collections.Generic;
using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class KindModel4
{
	public LegacySignedMarginMode Kind { get; set; }

	public string Variable { get; set; } = string.Empty;


	public string Guid { get; set; } = string.Empty;


	public string DisplayFormat { get; set; } = string.Empty;


	public long BaseToken { get; set; }

	public long BaseOffset { get; set; }

	public long TokenStride { get; set; }

	public long OffsetStride { get; set; }

	public int CoreCount { get; set; }

	public string Width { get; set; } = string.Empty;


	public string Unit { get; set; } = string.Empty;


	public int SampleCount { get; set; }

	public IReadOnlyList<string> OptionLabels { get; set; } = Array.Empty<string>();

}
