using BoosterX.UI;

namespace BoosterX.Core;

public sealed class FailedPipeModel : TimeCreatedModel
{
	public override BoosterX.UI.ReadyMode Type => BoosterX.UI.ReadyMode.ConnectionFailed;

	public int FailedPipe { get; internal set; }
}
