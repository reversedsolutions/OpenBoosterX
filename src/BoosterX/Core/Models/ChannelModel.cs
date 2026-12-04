using System;
using BoosterX.Modules.AppFeatures.Modules.EventX.Core;

namespace BoosterX.Core;

internal sealed class ChannelModel
{
	public string Channel { get; set; }

	public string[] Providers { get; set; } = Array.Empty<string>();


	public int[] EventIds { get; set; } = Array.Empty<int>();


	public byte[] Levels { get; set; } = Array.Empty<byte>();


	public EventXSeverity Severity { get; set; } = EventXSeverity.Attention;


	public int Priority { get; set; }

	public FieldsModel[] Conditions { get; set; } = Array.Empty<FieldsModel>();

}
