using System.Collections.Generic;
using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class CoreKeyModel
{
	public string CoreKey { get; set; } = string.Empty;


	public string RuntimeCoreKey { get; set; } = string.Empty;


	public LegacySignedMarginMode Kind { get; set; }

	public string Token { get; set; } = string.Empty;


	public string DisplayName { get; set; } = string.Empty;


	public string Variable { get; set; } = string.Empty;


	public string Guid { get; set; } = string.Empty;


	public string Offset { get; set; } = string.Empty;


	public string Width { get; set; } = string.Empty;


	public string Unit { get; set; } = string.Empty;


	public long? MinimumValue { get; set; }

	public long? MaximumValue { get; set; }

	public PboLimitsVisibleMode Dependency { get; set; } = PboLimitsVisibleMode.CoPerCoreVisible;


	public PboModeMode DependsOnField { get; set; } = PboModeMode.CoMode;


	public IReadOnlyDictionary<MissingMode, string> OptionRawByState { get; set; } = new Dictionary<MissingMode, string>();


	public int SampleCount { get; set; }
}
