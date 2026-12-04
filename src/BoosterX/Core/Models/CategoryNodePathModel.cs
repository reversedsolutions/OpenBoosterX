using System.Collections.Generic;

namespace BoosterX.Core;

public sealed class CategoryNodePathModel
{
	public string CategoryNodePath { get; set; } = string.Empty;


	public List<string> StableIds { get; set; } = new List<string>();


	public List<string> NormalizedNames { get; set; } = new List<string>();


	public List<string> NormalizedNameWithForm { get; set; } = new List<string>();

}
