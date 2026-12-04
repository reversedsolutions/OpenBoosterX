namespace PIManagerX.Audio;

public sealed class AudioEndpointCapabilities
{
	public bool CanChangeVolume { get; set; }

	public bool CanMute { get; set; }

	public bool CanSetDefault { get; set; }

	public bool CanSetCommunicationsDefault { get; set; }

	public bool CanChangeVisibility { get; set; }

	public bool CanChangeFormat { get; set; }

	public bool CanChangeSystemEffects { get; set; }

	public bool CanManageIndividualEffects { get; set; }

	public bool SupportsEventDrivenMode { get; set; }
}
