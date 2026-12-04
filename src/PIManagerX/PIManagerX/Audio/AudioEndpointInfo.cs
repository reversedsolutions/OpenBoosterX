using System;
using System.Collections.Generic;

namespace PIManagerX.Audio;

public sealed class AudioEndpointInfo
{
	public string Id { get; set; }

	public string FriendlyName { get; set; }

	public string DeviceDescription { get; set; }

	public string InterfaceFriendlyName { get; set; }

	public string InstanceId { get; set; }

	public Guid? ContainerId { get; set; }

	public string EndpointGuid { get; set; }

	public AudioEndpointFormFactor? FormFactor { get; set; }

	public uint? PhysicalSpeakerMask { get; set; }

	public uint? FullRangeSpeakerMask { get; set; }

	public Guid? JackSubType { get; set; }

	public float? DefaultVolumeDecibels { get; set; }

	public AudioDataFlow Flow { get; set; }

	public AudioEndpointState State { get; set; }

	public AudioDefaultRole DefaultRoles { get; set; }

	public AudioFormatInfo DeviceFormat { get; set; }

	public AudioFormatInfo OemFormat { get; set; }

	public AudioFormatInfo MixFormat { get; set; }

	public AudioCurrentEnginePeriodInfo CurrentEnginePeriod { get; set; }

	public IList<AudioFormatInfo> SupportedFormats { get; set; } = new List<AudioFormatInfo>();


	public float? VolumeScalar { get; set; }

	public bool? Muted { get; set; }

	public uint? VolumeChannelCount { get; set; }

	public float? MinimumVolumeDecibels { get; set; }

	public float? MaximumVolumeDecibels { get; set; }

	public float? VolumeIncrementDecibels { get; set; }

	public uint? VolumeHardwareSupport { get; set; }

	public bool? SystemEffectsEnabled { get; set; }

	public IList<AudioEffectInfo> Effects { get; set; } = new List<AudioEffectInfo>();


	public AudioEndpointCapabilities Capabilities { get; set; } = new AudioEndpointCapabilities();


	public IList<string> Diagnostics { get; set; } = new List<string>();

}
