using System;
using System.Collections.Generic;
using BoosterX.Core;
using LibreHardwareMonitor.PawnIo;

namespace BoosterX.Modules.Common.Utils.Hardware;

internal sealed class PhysicalCoreIndexModel
{
	public int PhysicalCoreIndex { get; set; }

	public int? CcdHardwareId { get; set; }

	public int? LocalCoreSelector { get; set; }

	public int? CoreWithinCcd { get; set; }

	public uint? RequestedSelector { get; set; }

	public RsmuMode Mailbox => RsmuMode.Rsmu;

	public uint Opcode { get; set; } = 213u;


	public RyzenSmuCommandStatus? TransportStatus { get; set; }

	public int? NativeStatus { get; set; }

	public RyzenSmuResponseStatus? SmuStatus { get; set; }

	public uint ReturnedSize { get; set; }

	public IReadOnlyList<uint> RawOutputArguments { get; set; } = Array.Empty<uint>();


	public uint? ResponseArgument0 { get; set; }

	public ushort? Low16 { get; set; }

	public short? SignedInt16Interpretation { get; set; }

	public DateTime TimestampUtc { get; set; }

	public ProvenanceKind Provenance => ProvenanceKind.UnknownFirmwareOrRuntimeState;

	public string SkipReason { get; set; }

	public bool CanAuthorizeWrite => false;
}
