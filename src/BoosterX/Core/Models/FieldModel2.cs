using System.Collections.Generic;
using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class FieldModel2
{
	public PboModeMode Field { get; set; }

	public EnumMode2 Kind { get; set; }

	public string Token { get; set; } = string.Empty;


	public string DisplayName { get; set; } = string.Empty;


	public string Variable { get; set; } = string.Empty;


	public string Guid { get; set; } = string.Empty;


	public string Offset { get; set; } = string.Empty;


	public string Width { get; set; } = string.Empty;


	public string Unit { get; set; } = string.Empty;


	public long? MinimumValue { get; set; }

	public long? MaximumValue { get; set; }

	public PboLimitsVisibleMode Dependency { get; set; }

	public PboModeMode DependsOnField { get; set; }

	public int SampleCount { get; set; }

	public IReadOnlyDictionary<MissingMode, string> OptionRawByState { get; set; } = new Dictionary<MissingMode, string>();


	public IReadOnlyDictionary<DisabledMode2, string> CoModeRawByMode { get; set; } = new Dictionary<DisabledMode2, string>();

}
