using BoosterX.Core;
using BoosterX.Internal.Json;
using BoosterX.UI;

namespace BoosterX.Internal.DiscordRPC;

internal sealed class CloseCommand : ICloseCommand
{
	[JsonProperty("close_reason")]
	public string Text = "Unity 5.5 doesn't handle thread aborts. Can you please close me discord?";

	[JsonProperty("pid")]
	public int Pid { get; set; }

	public CmdDto ResolveCmdDto(long value)
	{
		return new JObjectCmdDto
		{
			Command = DispatchMode.Dispatch,
			Nonce = null,
			Args = null
		};
	}

	CmdDto ICloseCommand.ResolveCmdDto(long value)
	{

		return this.ResolveCmdDto(value);
	}
}
