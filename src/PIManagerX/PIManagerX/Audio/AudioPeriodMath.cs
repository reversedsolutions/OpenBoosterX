namespace PIManagerX.Audio;

public static class AudioPeriodMath
{
	public static double? FramesToMilliseconds(uint frames, int sampleRate)
	{
		if (sampleRate <= 0)
		{
			return null;
		}
		return (double)frames * 1000.0 / (double)sampleRate;
	}

	public static double? FramesToWakeupsPerSecond(uint frames, int sampleRate)
	{
		if (frames == 0 || sampleRate <= 0)
		{
			return null;
		}
		return (double)sampleRate / (double)frames;
	}
}
