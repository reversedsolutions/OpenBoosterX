using System;

namespace PIManagerX.Audio;

public sealed class AudioFormatInfo : IEquatable<AudioFormatInfo>
{
	public ushort FormatTag { get; set; }

	public ushort Channels { get; set; }

	public int SampleRate { get; set; }

	public ushort BitsPerSample { get; set; }

	public ushort ValidBitsPerSample { get; set; }

	public uint ChannelMask { get; set; }

	public Guid SubFormat { get; set; }

	public bool IsExtensible { get; set; }

	public bool SharedModeSupported { get; set; }

	public bool ExclusiveModeSupported { get; set; }

	public AudioFormatInfo ClosestSharedModeFormat { get; set; }

	public AudioEnginePeriodInfo EnginePeriod { get; set; }

	public string Key => string.Join("/", SampleRate, BitsPerSample, ValidBitsPerSample, Channels, ChannelMask, SubFormat);

	public AudioFormatInfo Clone()
	{
		AudioFormatInfo obj = (AudioFormatInfo)MemberwiseClone();
		obj.ClosestSharedModeFormat = ((ClosestSharedModeFormat == null) ? null : CloneIdentity(ClosestSharedModeFormat));
		obj.EnginePeriod = EnginePeriod?.Clone();
		return obj;
	}

	private static AudioFormatInfo CloneIdentity(AudioFormatInfo format)
	{
		AudioFormatInfo obj = (AudioFormatInfo)format.MemberwiseClone();
		obj.ClosestSharedModeFormat = null;
		obj.EnginePeriod = format.EnginePeriod?.Clone();
		return obj;
	}

	public bool Equals(AudioFormatInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (FormatTag == other.FormatTag && Channels == other.Channels && SampleRate == other.SampleRate && BitsPerSample == other.BitsPerSample && ValidBitsPerSample == other.ValidBitsPerSample && ChannelMask == other.ChannelMask)
		{
			return SubFormat == other.SubFormat;
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		return Equals(obj as AudioFormatInfo);
	}

	public override int GetHashCode()
	{
		return (((((((((((FormatTag.GetHashCode() * 397) ^ Channels.GetHashCode()) * 397) ^ SampleRate) * 397) ^ BitsPerSample.GetHashCode()) * 397) ^ ValidBitsPerSample.GetHashCode()) * 397) ^ ChannelMask.GetHashCode()) * 397) ^ SubFormat.GetHashCode();
	}
}
