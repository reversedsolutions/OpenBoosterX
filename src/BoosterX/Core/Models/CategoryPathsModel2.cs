using System.Collections.Generic;

namespace BoosterX.Core;

public sealed class CategoryPathsModel2
{
	public List<string> CategoryPaths { get; set; } = new List<string>();


	public List<string> FormSetPatterns { get; set; } = new List<string>();


	public List<string> FormPatterns { get; set; } = new List<string>();


	public List<string> NamePatterns { get; set; } = new List<string>();


	public List<string> TokenPatterns { get; set; } = new List<string>();


	public List<string> StableIdPatterns { get; set; } = new List<string>();


	public List<string> AllowedValuesAny { get; set; } = new List<string>();

}
