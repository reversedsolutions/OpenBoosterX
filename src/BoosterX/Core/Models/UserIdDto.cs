using BoosterX.Internal.Json;
using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class UserIdDto : ICloseCommand
{
	[JsonProperty("user_id")]
	public string UserId { get; set; }

	[JsonIgnore]
	public bool IsEnabled { get; set; }

	public CmdDto ResolveCmdDto(long value)
	{
		return new JObjectCmdDto(this, value)
		{
			Command = (IsEnabled ? DispatchMode.SendActivityJoinInvite : DispatchMode.CloseActivityJoinRequest)
		};
	}

	CmdDto ICloseCommand.ResolveCmdDto(long value)
	{

		return this.ResolveCmdDto(value);
	}
}
