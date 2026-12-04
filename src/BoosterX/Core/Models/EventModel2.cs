using BoosterX.UI;

namespace BoosterX.Core;

public sealed class EventModel2 : TimeCreatedModel
{
	public override BoosterX.UI.ReadyMode Type => BoosterX.UI.ReadyMode.Unsubscribe;

	public EventKind Event { get; internal set; }

	internal EventModel2(ReadyMode readyMode)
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
