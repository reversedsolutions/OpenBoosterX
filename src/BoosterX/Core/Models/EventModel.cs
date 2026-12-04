using BoosterX.UI;

namespace BoosterX.Core;

public sealed class EventModel : TimeCreatedModel
{
	public override BoosterX.UI.ReadyMode Type => BoosterX.UI.ReadyMode.Subscribe;

	public EventKind Event { get; internal set; }

	internal EventModel(ReadyMode readyMode)
	{
		if (readyMode != ReadyMode.ActivityJoin && readyMode == ReadyMode.ActivityJoinRequest)
		{
			Event = (EventKind)4;
		}
		else
		{
			Event = (EventKind)2;
		}
	}
}
