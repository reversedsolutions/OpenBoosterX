using BoosterX.UI;
using LibreHardwareMonitor.PawnIo;

namespace BoosterX.Modules.Common.Utils.Hardware;

internal sealed class ReasonModel3
{
	public BlockedMode4 Status { get; set; }

	public string Reason { get; set; }

	public bool HardwareCommandAttempted { get; set; }

	public RyzenSmuCommandStatus? TransportStatus { get; set; }

	public RyzenSmuResponseStatus? SmuStatus { get; set; }

	public int? NativeStatus { get; set; }

	public uint ReturnedSize { get; set; }

	public string Failure { get; set; }
}
