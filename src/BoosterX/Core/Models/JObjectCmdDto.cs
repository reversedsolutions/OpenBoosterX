using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class JObjectCmdDto : CmdDto
{
	[JsonProperty("args", NullValueHandling = (NullValueHandling)1)]
	public JObject Args { get; set; }

	public JObjectCmdDto()
	{
		Args = null;
	}

	public JObjectCmdDto(long value)
		: base(value)
	{
		Args = null;
	}

	public JObjectCmdDto(object value, long count)
		: base(count)
	{
		SetArgs(value);
	}

	public void SetArgs(object value)
	{
		Args = JObject.Create3(value);
	}

	public T Compute<T>()
	{
		return Args.Compute3<T>();
	}

	public override string ToString()
	{
		return "Argument " + base.ToString();
	}
}
