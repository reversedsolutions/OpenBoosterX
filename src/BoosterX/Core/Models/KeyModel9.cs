namespace BoosterX.Core;

internal sealed class KeyModel9
{
	private readonly CapturePolicyRevisionModel _capturePolicyRevisionModel;

	private readonly SummaryModel _summaryModel;

	public string Key { get; }

	public string Name { get; }

	public KeyModel9(string value, string text, CapturePolicyRevisionModel capturePolicyRevisionModel, SummaryModel summaryModel)
	{
		Key = value;
		Name = text;
		_capturePolicyRevisionModel = capturePolicyRevisionModel;
		_summaryModel = summaryModel;
	}

	internal CapturePolicyRevisionModel GetCapturePolicyRevisionModel()
	{
		return _capturePolicyRevisionModel;
	}

	internal SummaryModel GetSummaryModel()
	{
		return _summaryModel;
	}
}
