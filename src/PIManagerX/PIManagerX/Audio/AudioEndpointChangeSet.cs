using System;
using System.Collections.Generic;
using System.Linq;

namespace PIManagerX.Audio;

public sealed class AudioEndpointChangeSet
{
	public string EndpointId { get; set; }

	public float? VolumeScalar { get; set; }

	public bool? Muted { get; set; }

	public bool? EndpointVisible { get; set; }

	public AudioFormatInfo DeviceFormat { get; set; }

	public bool? SystemEffectsEnabled { get; set; }

	public bool SetDefault { get; set; }

	public bool SetCommunicationsDefault { get; set; }

	public AudioDefaultRole? DefaultRolesToSet { get; set; }

	public IDictionary<Guid, bool> EffectStates { get; set; } = new Dictionary<Guid, bool>();


	public bool IsEmpty
	{
		get
		{
			if (!VolumeScalar.HasValue && !Muted.HasValue && !EndpointVisible.HasValue && DeviceFormat == null && !SystemEffectsEnabled.HasValue && !SetDefault && !SetCommunicationsDefault && !DefaultRolesToSet.HasValue)
			{
				if (EffectStates != null)
				{
					return EffectStates.Count == 0;
				}
				return true;
			}
			return false;
		}
	}

	public AudioEndpointChangeSet Clone()
	{
		return new AudioEndpointChangeSet
		{
			EndpointId = EndpointId,
			VolumeScalar = VolumeScalar,
			Muted = Muted,
			EndpointVisible = EndpointVisible,
			DeviceFormat = DeviceFormat?.Clone(),
			SystemEffectsEnabled = SystemEffectsEnabled,
			SetDefault = SetDefault,
			SetCommunicationsDefault = SetCommunicationsDefault,
			DefaultRolesToSet = DefaultRolesToSet,
			EffectStates = (EffectStates?.ToDictionary((KeyValuePair<Guid, bool> pair) => pair.Key, (KeyValuePair<Guid, bool> pair) => pair.Value) ?? new Dictionary<Guid, bool>())
		};
	}
}
