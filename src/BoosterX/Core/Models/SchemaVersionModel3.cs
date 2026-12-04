using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class SchemaVersionModel3
{
	public int SchemaVersion { get; set; }

	public Dictionary<string, Dictionary<string, ExistsModel>> Accounts { get; set; }

	internal static SchemaVersionModel3 GetInstance()
	{
		return new SchemaVersionModel3
		{
			SchemaVersion = 1,
			Accounts = new Dictionary<string, Dictionary<string, ExistsModel>>(StringComparer.OrdinalIgnoreCase)
		};
	}
}
