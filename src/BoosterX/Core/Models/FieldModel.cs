using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class FieldModel
{
	public PboModeMode Field { get; set; }

	public string CoreKey { get; set; } = string.Empty;


	public EnumMode2 Kind { get; set; }

	public string Token { get; set; } = string.Empty;


	public string Variable { get; set; } = string.Empty;


	public string Guid { get; set; } = string.Empty;


	public string Offset { get; set; } = string.Empty;


	public string Width { get; set; } = string.Empty;


	public string OldRaw { get; set; } = string.Empty;


	public string NewRaw { get; set; } = string.Empty;


	public MissingMode OldState { get; set; }

	public MissingMode NewState { get; set; }

	public int? NewSignedMargin { get; set; }

	public long? NewNumericValue { get; set; }

	public string NewOptionCode { get; set; }

	public string Preview { get; set; }
}
