using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class CatalogIdModel
{
	public string CatalogId { get; set; }

	public long Revision { get; set; }

	public string Locale { get; set; }

	public Dictionary<string, string> Values { get; set; }
}
