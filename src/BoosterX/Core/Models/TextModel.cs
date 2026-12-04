namespace BoosterX.Core;

public sealed class TextModel
{
	public string Text { get; set; } = string.Empty;


	public KindModel9 Value { get; set; } = new KindModel9();


	public bool IsDefault { get; set; }

	public bool IsManufacturingDefault { get; set; }
}
