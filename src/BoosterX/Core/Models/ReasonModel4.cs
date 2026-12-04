using BoosterX.UI;

namespace BoosterX.Core;

public sealed class ReasonModel4 : TimeCreatedModel
{
	public override BoosterX.UI.ReadyMode Type => BoosterX.UI.ReadyMode.Close;

	public string Reason { get; internal set; }

	public int Code { get; internal set; }

	internal ReasonModel4()
	{
	}

	internal ReasonModel4(string value)
	{
		Reason = value;
	}
}
