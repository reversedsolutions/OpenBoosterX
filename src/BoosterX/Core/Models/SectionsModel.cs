using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class SectionsModel
{
	private readonly DateTime _dateTime;

	public IReadOnlyList<TitleModel8> Sections { get; }

	public PowerPlanTitleModel Summary { get; }

	public SectionsModel(DateTime timestamp, IReadOnlyList<TitleModel8> items, PowerPlanTitleModel powerPlanTitleModel = null)
	{
		_dateTime = timestamp;
		Sections = items ?? Array.Empty<TitleModel8>();
		Summary = powerPlanTitleModel;
	}

	public DateTime GetDateTime()
	{
		return _dateTime;
	}
}
