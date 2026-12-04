namespace BoosterX.Core;

internal sealed class KeyModel6
{
	public string Key { get; set; }

	public string Name { get; }

	public string Baseline { get; }

	public string Loaded { get; }

	public KeyModel6(string value, string text, string text2)
	{
		Name = value;
		Baseline = text;
		Loaded = text2;
	}
}
