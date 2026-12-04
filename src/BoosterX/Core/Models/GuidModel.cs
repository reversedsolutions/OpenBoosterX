namespace BoosterX.Core;

internal sealed class GuidModel
{
	public string Name { get; }

	public string Guid { get; }

	public bool IsEnabled { get; }

	public GuidModel(string value, string text, bool flag2 = true)
	{
		Name = value;
		Guid = text;
		IsEnabled = flag2;
	}
}
