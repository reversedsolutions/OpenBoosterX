using System;

namespace BoosterX.Core;

internal sealed class KeyExpiryModel
{
	public TimeSpan KeyExpiry { get; set; }

	public int NextUnhwidDaysCount { get; set; }

	public bool IsAvailable { get; set; }
}
