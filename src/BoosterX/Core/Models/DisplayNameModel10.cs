using System;
using System.Globalization;
using PIManagerX.Audio;

namespace BoosterX.Core;

internal sealed class DisplayNameModel10
{
	private static readonly Guid _id = new Guid("00000003-0000-0010-8000-00AA00389B71");

	private readonly AudioFormatInfo _audioFormatInfo;

	public string DisplayName
	{
		get
		{
			int num = ((GetAudioFormatInfo().ValidBitsPerSample > 0) ? GetAudioFormatInfo().ValidBitsPerSample : GetAudioFormatInfo().BitsPerSample);
			string @string = LocalizationService.GetString((GetAudioFormatInfo().SubFormat == _id) ? "AudioFormatTypeFloat" : "AudioFormatTypePcm");
			string text = string.Format(CultureInfo.CurrentCulture, LocalizationService.GetString("AudioFormatDisplay"), (double)GetAudioFormatInfo().SampleRate / 1000.0, num, GetAudioFormatInfo().Channels, @string);
			if (num == GetAudioFormatInfo().BitsPerSample)
			{
				return text;
			}
			return string.Format(CultureInfo.CurrentCulture, LocalizationService.GetString("AudioFormatContainerDisplay"), text, GetAudioFormatInfo().BitsPerSample);
		}
	}

	public string TooltipText => GetText2() + Environment.NewLine + GetText();

	internal DisplayNameModel10(AudioFormatInfo audioFormatInfo)
	{
		_audioFormatInfo = audioFormatInfo ?? throw new ArgumentNullException("audioFormatInfo");
	}

	internal AudioFormatInfo GetAudioFormatInfo()
	{
		return _audioFormatInfo;
	}

	public string GetText()
	{
		AudioEnginePeriodInfo enginePeriod = GetAudioFormatInfo().EnginePeriod;
		if (enginePeriod == null)
		{
			return LocalizationService.GetString("AudioPeriodUnavailable");
		}
		double? num = AudioPeriodMath.FramesToMilliseconds(enginePeriod.DefaultFrames, GetAudioFormatInfo().SampleRate);
		double? num2 = AudioPeriodMath.FramesToMilliseconds(enginePeriod.MinimumFrames, GetAudioFormatInfo().SampleRate);
		return string.Format(CultureInfo.CurrentCulture, LocalizationService.GetString("AudioFormatPeriodSummary"), num, num2);
	}

	public string GetText2()
	{
		return LocalizationService.GetString((GetAudioFormatInfo().SharedModeSupported && GetAudioFormatInfo().ExclusiveModeSupported) ? "AudioFormatSharedAndExclusive" : (GetAudioFormatInfo().ExclusiveModeSupported ? "AudioFormatExclusiveOnly" : (GetAudioFormatInfo().SharedModeSupported ? "AudioFormatSharedOnly" : "AudioFormatReportedCurrent")));
	}
}
