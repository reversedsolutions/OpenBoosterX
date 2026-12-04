namespace PIManagerX.Audio;

public sealed class AudioCurrentEnginePeriodInfo
{
	public AudioFormatInfo Format { get; set; }

	public uint PeriodFrames { get; set; }

	public AudioCurrentEnginePeriodInfo Clone()
	{
		return new AudioCurrentEnginePeriodInfo
		{
			Format = Format?.Clone(),
			PeriodFrames = PeriodFrames
		};
	}
}
