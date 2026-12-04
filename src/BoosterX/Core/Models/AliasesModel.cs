using System.Collections.Generic;

namespace BoosterX.Core;

public sealed class AliasesModel
{
	public List<string> Aliases { get; set; } = new List<string>();


	public List<string> Patterns { get; set; } = new List<string>();


	public List<string> TokenPatterns { get; set; } = new List<string>();


	public List<string> StableIdPatterns { get; set; } = new List<string>();


	public List<string> FormSetPatterns { get; set; } = new List<string>();

}
