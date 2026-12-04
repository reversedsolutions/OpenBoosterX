using System.Collections.Generic;
using System.ServiceProcess;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

public sealed class ServiceNameDto
{
	[JsonProperty("ServiceName")]
	public string ServiceName { get; set; }

	[JsonProperty("IsBlocked")]
	public bool IsBlocked { get; set; }

	[JsonProperty("IsBlocked11")]
	public bool IsBlocked11 { get; set; }

	[JsonProperty("DefaultStartMode")]
	public ServiceStartMode? DefaultStartMode { get; set; }

	[JsonProperty("WillBrakeLoc")]
	public List<string> WillBrakeLoc { get; set; } = new List<string>();


	public ServiceNameDto(string value, ServiceStartMode? serviceStartMode, bool flag2 = false, bool flag3 = false)
	{
		ServiceName = value;
		IsBlocked = flag2;
		IsBlocked11 = flag3;
		DefaultStartMode = serviceStartMode;
	}
}
