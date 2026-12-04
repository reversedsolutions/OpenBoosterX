using System.Collections.Generic;

namespace BoosterX.Core;

public sealed class TitleModel12
{
	public string Id { get; set; } = string.Empty;


	public string Title { get; set; } = string.Empty;


	public int Order { get; set; }

	public int Weight { get; set; } = 100;


	public bool IsFallback { get; set; }

	public AliasesModel Match { get; set; } = new AliasesModel();


	public List<TitleModel12> Children { get; set; } = new List<TitleModel12>();

}
