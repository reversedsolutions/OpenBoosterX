using System;

namespace BoosterX.Core;

internal sealed class ReadyModel
{
	public bool Ready { get; set; }

	public bool Cancelled { get; set; }

	public string Reason { get; set; }

	public float? InitialTemperatureCelsius { get; set; }

	public float? FinalTemperatureCelsius { get; set; }

	public TimeSpan Duration { get; set; }
}
