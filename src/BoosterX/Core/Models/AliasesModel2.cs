using System.Collections.Generic;

namespace BoosterX.Core;

public sealed class AliasesModel2
{
	public string Name { get; set; } = string.Empty;


	public List<string> Aliases { get; set; } = new List<string>();


	public List<string> Patterns { get; set; } = new List<string>();

}
