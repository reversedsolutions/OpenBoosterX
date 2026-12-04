using System.Collections.Generic;

namespace BoosterX.Core;

public sealed class TitleModel4
{
	public string Id { get; set; } = string.Empty;


	public string Title { get; set; } = string.Empty;


	public List<string> CategoryPaths { get; set; } = new List<string>();


	public List<AliasesModel2> CanonicalSettings { get; set; } = new List<AliasesModel2>();

}
