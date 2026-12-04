using System.Collections.Generic;

namespace BoosterX.Core;

public sealed class VersionModel7
{
	public int Version { get; set; }

	public string Name { get; set; } = string.Empty;


	public string Policy { get; set; } = string.Empty;


	public ExactNormalizedNamesModel GlobalAllow { get; set; } = new ExactNormalizedNamesModel();


	public List<TitleModel4> Groups { get; set; } = new List<TitleModel4>();


	public CategoryPathsModel AlwaysHide { get; set; } = new CategoryPathsModel();

}
