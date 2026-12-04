using System;
using System.Collections.Generic;
using System.Linq;
using BoosterX.Modules.Common.Utils.Hardware;
using LibreHardwareMonitor.PawnIo;

namespace BoosterX.Core;

internal sealed class CpuIdentityModel
{
	public string CpuIdentity { get; set; }

	public string TopologyIdentity { get; set; }

	public string BootIdentity { get; set; }

	public DateTime StartedUtc { get; set; }

	public DateTime CompletedUtc { get; set; }

	public bool ProtocolKnown => true;

	public bool ReadOnlySourceQualified => true;

	public bool ProvenanceUnknown => true;

	public IReadOnlyList<PhysicalCoreIndexModel> Cores { get; set; } = Array.Empty<PhysicalCoreIndexModel>();


	public string Failure { get; set; }

	public int HardwareWrites => 0;

	public int CoresAttempted => Cores.Count((PhysicalCoreIndexModel physicalCoreIn3) => physicalCoreIn3.RequestedSelector.HasValue);

	public int CoresSucceeded => Cores.Count(delegate(PhysicalCoreIndexModel physicalCoreIn4)
	{
		RyzenSmuCommandStatus? transportStatus = physicalCoreIn4.TransportStatus;
		return (transportStatus.GetValueOrDefault() == RyzenSmuCommandStatus.Success) & transportStatus.HasValue;
	});

	public int TransportFailures => CoresAttempted - CoresSucceeded;

	public bool AllZero
	{
		get
		{
			if (CoresSucceeded > 0)
			{
				return Cores.Where(delegate(PhysicalCoreIndexModel physicalCoreIn5)
				{
					RyzenSmuCommandStatus? transportStatus = physicalCoreIn5.TransportStatus;
					return (transportStatus.GetValueOrDefault() == RyzenSmuCommandStatus.Success) & transportStatus.HasValue;
				}).All(delegate(PhysicalCoreIndexModel physicalCoreIn6)
				{
					uint? responseArgument = physicalCoreIn6.ResponseArgument0;
					return (responseArgument.GetValueOrDefault() == 0) & responseArgument.HasValue;
				});
			}
			return false;
		}
	}

	public bool Uniform
	{
		get
		{
			if (CoresSucceeded > 0)
			{
				return Cores.Where(delegate(PhysicalCoreIndexModel physicalCoreIn7)
				{
					RyzenSmuCommandStatus? transportStatus = physicalCoreIn7.TransportStatus;
					return (transportStatus.GetValueOrDefault() == RyzenSmuCommandStatus.Success) & transportStatus.HasValue;
				}).Select((PhysicalCoreIndexModel physicalCoreIn8) => physicalCoreIn8.ResponseArgument0).Distinct()
					.Count() == 1;
			}
			return false;
		}
	}

	public bool Varying
	{
		get
		{
			if (CoresSucceeded > 1)
			{
				return !Uniform;
			}
			return false;
		}
	}
}
