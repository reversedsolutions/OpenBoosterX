namespace BoosterX.Core;

internal sealed class NumberModel
{
	public string Number { get; }

	public string Label { get; }

	public string BaselineDelta { get; }

	public string BaselineCumulative { get; }

	public string LoadedDelta { get; }

	public string LoadedCumulative { get; }

	public string BaselineStatistics { get; }

	public string LoadedStatistics { get; }

	internal NumberModel(string value, string text, string text2, string text3, string text4, string text5, string text6, string text7)
	{
		Number = value;
		Label = text;
		BaselineDelta = text2;
		BaselineCumulative = text3;
		LoadedDelta = text4;
		LoadedCumulative = text5;
		BaselineStatistics = text6;
		LoadedStatistics = text7;
	}
}
