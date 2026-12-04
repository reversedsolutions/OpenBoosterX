using System.Collections.Generic;

namespace BoosterX.Core;

public sealed class VersionModel11
{
	public int Version { get; set; } = 1;


	public string DefaultIcon { get; set; } = "Cog";


	public List<IconModel> Rules { get; set; } = new List<IconModel>();

}
