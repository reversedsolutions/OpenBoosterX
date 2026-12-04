using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class ObjectIdModel
{
	public uint ObjectId { get; set; }

	public string Label { get; set; } = string.Empty;


	public AllowedValuesMode Category { get; set; }

	public IReadOnlyList<uint> DValues { get; set; } = Array.Empty<uint>();


	public bool DValuesValidated { get; set; }

	public int? Minimum { get; set; }

	public int? Maximum { get; set; }

	public int? Step { get; set; }

	public bool HasCompleteRange
	{
		get
		{
			if (Minimum.HasValue && Maximum.HasValue)
			{
				int? step = Step;
				if (step.HasValue && step.GetValueOrDefault() > 0)
				{
					return Minimum <= Maximum;
				}
			}
			return false;
		}
	}
}
