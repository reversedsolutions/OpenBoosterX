namespace BoosterX.Core;

internal sealed class SecondValueModel
{
	public string Name { get; }

	public string Value { get; }

	public string SecondValue { get; }

	public string SecondaryText { get; set; }

	public bool HasSecondaryText => !string.IsNullOrWhiteSpace(SecondaryText);

	internal SecondValueModel(string value, string text, string text2 = null)
	{
		Name = value;
		Value = text;
		SecondValue = text2;
	}
}
