using System;
using BoosterX.UI;

namespace BoosterX.Core;

public sealed class ConnectedPipeModel : TimeCreatedModel
{
	public override BoosterX.UI.ReadyMode Type => BoosterX.UI.ReadyMode.ConnectionEstablished;

	[Obsolete("The connected pipe is not neccessary information.")]
	public int ConnectedPipe { get; internal set; }
}
