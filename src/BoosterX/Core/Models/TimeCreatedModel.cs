using System;
using BoosterX.UI;

namespace BoosterX.Core;

public abstract class TimeCreatedModel
{
	public abstract BoosterX.UI.ReadyMode Type { get; }

	public DateTime TimeCreated { get; }

	public TimeCreatedModel()
	{
		TimeCreated = DateTime.Now;
	}
}
