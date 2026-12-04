using System;

namespace BoosterX.Core;

internal sealed class EventIdModel
{
	public int EventId { get; set; }

	public long? RecordId { get; set; }

	public DateTime TimestampUtc { get; set; }

	public uint? ApicId { get; set; }

	public uint? ProcessorId { get; set; }

	public string ErrorType { get; set; }

	public string ErrorSource { get; set; }

	public string ParseFailure { get; set; }

	public string RawXml { get; set; }

	public CoreCorrelationKind CoreCorrelation { get; set; }

	public CorrelationSourceKind CorrelationSource { get; set; }

	public CorrelationConfidenceKind CorrelationConfidence { get; set; }

	public int? NormalizedCoreIndex { get; set; }

	public ushort? WindowsGroup { get; set; }

	public byte? WindowsLogicalProcessor { get; set; }

	public int? CcdIndex { get; set; }

	public int? CoreIndexWithinCcd { get; set; }

	public int? SmuCoreSelector { get; set; }

	public bool IsProcessorRelated
	{
		get
		{
			int eventId = EventId;
			if ((uint)(eventId - 18) <= 1u)
			{
				return true;
			}
			return false;
		}
	}

	public string Severity
	{
		get
		{
			switch (EventId)
			{
			default:
				return "Unknown";
			case 18:
			case 46:
				return "UncorrectedFatal";
			case 17:
			case 19:
			case 47:
				return "Corrected";
			}
		}
	}

	public string SourceCategory
	{
		get
		{
			switch (EventId)
			{
			default:
				return "Unknown";
			case 46:
			case 47:
				return "Memory";
			case 18:
			case 19:
				return "Processor";
			case 17:
				return "Pcie";
			}
		}
	}
}
