using BoosterX.UI;

namespace BoosterX.Core;

public sealed class PresenceModel : TimeCreatedModel
{
	public override BoosterX.UI.ReadyMode Type => BoosterX.UI.ReadyMode.PresenceUpdate;

	public DetailsModel Presence { get; internal set; }

	public string Name { get; internal set; }

	public string ApplicationID { get; internal set; }

	internal PresenceModel()
		: this(null)
	{
	}

	internal PresenceModel(ApplicationIdDto applicationIdDto)
	{
		if (applicationIdDto == null)
		{
			Presence = null;
			Name = "No Rich Presence";
			ApplicationID = string.Empty;
		}
		else
		{
			Presence = applicationIdDto;
			Name = applicationIdDto.Name;
			ApplicationID = applicationIdDto.ApplicationId;
		}
	}
}
