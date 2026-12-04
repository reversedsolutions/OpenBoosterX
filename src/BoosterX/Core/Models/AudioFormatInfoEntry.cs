using PIManagerX.Audio;

namespace BoosterX.Core;

internal sealed class AudioFormatInfoEntry
{
	private AudioFormatInfo _audioFormatInfo;

	internal AudioFormatInfo GetAudioFormatInfo()
	{
		return _audioFormatInfo;
	}

	internal void SetAudioFormatInfo(AudioFormatInfo audioFormatInfo)
	{
		_audioFormatInfo = audioFormatInfo;
	}
}
