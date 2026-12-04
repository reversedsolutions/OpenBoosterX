namespace PIManagerX.Audio;

public sealed class AudioEnginePeriodInfo
{
	public uint DefaultFrames { get; set; }

	public uint FundamentalFrames { get; set; }

	public uint MinimumFrames { get; set; }

	public uint MaximumFrames { get; set; }

	public AudioEnginePeriodInfo Clone()
	{
		return (AudioEnginePeriodInfo)MemberwiseClone();
	}
}
