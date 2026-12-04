using PIManagerX.Audio;

namespace BoosterX.Core;

internal sealed class EndpointIdModel
{
	public string EndpointId { get; set; }

	public string FriendlyName { get; set; }

	public AudioDataFlow Flow { get; set; }

	public AudioEndpointState State { get; set; }

	public AudioDefaultRole DefaultRoles { get; set; }

	public AudioFormatInfo DeviceFormat { get; set; }

	public float? VolumeScalar { get; set; }

	public bool? Muted { get; set; }

	public bool? SystemEffectsEnabled { get; set; }

	internal static EndpointIdModel Create(AudioEndpointInfo audioEndpointInfo)
	{
		return new EndpointIdModel
		{
			EndpointId = audioEndpointInfo.Id,
			FriendlyName = audioEndpointInfo.FriendlyName,
			Flow = audioEndpointInfo.Flow,
			State = audioEndpointInfo.State,
			DefaultRoles = audioEndpointInfo.DefaultRoles,
			DeviceFormat = audioEndpointInfo.DeviceFormat?.Clone(),
			VolumeScalar = audioEndpointInfo.VolumeScalar,
			Muted = audioEndpointInfo.Muted,
			SystemEffectsEnabled = audioEndpointInfo.SystemEffectsEnabled
		};
	}
}
