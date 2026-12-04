using System;

namespace PIManagerX.Audio;

public sealed class AudioEndpointChangedEventArgs : EventArgs
{
	public string EndpointId { get; }

	public string Reason { get; }

	public Guid? PropertyFormatId { get; }

	public uint? PropertyId { get; }

	public AudioEndpointChangedEventArgs(string endpointId, string reason)
		: this(endpointId, reason, null, null)
	{
	}

	public AudioEndpointChangedEventArgs(string endpointId, string reason, Guid? propertyFormatId, uint? propertyId)
	{
		EndpointId = endpointId;
		Reason = reason;
		PropertyFormatId = propertyFormatId;
		PropertyId = propertyId;
	}
}
