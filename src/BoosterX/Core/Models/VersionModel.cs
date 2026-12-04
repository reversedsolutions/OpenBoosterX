using System.Collections.Generic;

namespace BoosterX.Core;

public sealed class VersionModel
{
	public int Version { get; set; } = 1;


	public List<CategoryNodePathModel> Entries { get; set; } = new List<CategoryNodePathModel>();

}
