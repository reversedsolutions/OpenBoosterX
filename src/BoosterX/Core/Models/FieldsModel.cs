using System;

namespace BoosterX.Core;

internal sealed class FieldsModel
{
	public string[] Fields { get; set; } = Array.Empty<string>();


	public string Operator { get; set; }

	public string Value { get; set; }
}
