using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class CodeDto3 : CmdDto
{
	[JsonProperty("code")]
	public int Code { get; set; }

	[JsonProperty("message")]
	public string Reason { get; set; }

	[JsonConstructor]
	public CodeDto3()
	{
		Code = -1;
		Reason = string.Empty;
	}
}
