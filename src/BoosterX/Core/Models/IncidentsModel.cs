using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class IncidentsModel
{
	private int _number;

	public IReadOnlyList<KnowledgeModel> Incidents { get; set; } = Array.Empty<KnowledgeModel>();


	public int GetNumber()
	{
		return _number;
	}

	public void SetNumber(int value)
	{
		_number = value;
	}
}
