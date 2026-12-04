using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class SchemaVersionModel6
{
	public int SchemaVersion { get; set; }

	public List<CategoryModel> Entries { get; set; } = new List<CategoryModel>();

}
