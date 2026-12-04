using System;
using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class RecoveredUtcModel
{
	public DateTime RecoveredUtc { get; set; }

	public Guid SessionId { get; set; }

	public string PreviousBootIdentity { get; set; }

	public string CurrentBootIdentity { get; set; }

	public PassedMode2 Status { get; set; }

	public string Classification { get; set; }

	public string Causality { get; set; }

	public VersionModel8 Session { get; set; }

	public int HardwareWrites { get; set; }
}
