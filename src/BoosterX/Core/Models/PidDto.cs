using BoosterX.Internal.Json;
using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class PidDto : ICloseCommand
{
	[JsonProperty("pid")]
	public int Pid { get; set; }

	[JsonProperty("activity")]
	public ButtonsModel Activity { get; set; }

	public CmdDto ResolveCmdDto(long value)
	{
		return new JObjectCmdDto(this, value)
		{
			Command = DispatchMode.SetActivity
		};
	}

	CmdDto ICloseCommand.ResolveCmdDto(long value)
	{

		return this.ResolveCmdDto(value);
	}
}
