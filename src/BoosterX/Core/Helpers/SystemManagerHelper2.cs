using System;
using System.Collections.Generic;
using System.Linq;
using PIManagerX.Audio;

namespace BoosterX.Core;

internal static class SystemManagerHelper2
{
	internal static AudioFormatInfoEntry ResolveAudioFormatInfoEntry(IEnumerable<AudioFormatInfo> items, AudioFormatInfo audioFormatInfo, SystemManagerOption systemManagerOption)
	{
		List<AudioFormatInfo> list;
		if (items != null)
		{
			list = items.Where((AudioFormatInfo audioFormatInf3) => audioFormatInf3?.ExclusiveModeSupported ?? false).Distinct().ToList();
			if (list != null)
			{
				goto IL_004b;
			}
		}
		list = new List<AudioFormatInfo>();
		goto IL_004b;
		IL_004b:
		List<AudioFormatInfo> list2 = list;
		if (list2.Count == 0)
		{
			AudioFormatInfoEntry audioFormatInfoEntry = new AudioFormatInfoEntry();
			audioFormatInfoEntry.SetAudioFormatInfo(audioFormatInfo);
			return audioFormatInfoEntry;
		}
		AudioFormatInfo audioFormatInfo2 = ((systemManagerOption == (SystemManagerOption)1) ? list2.OrderBy((AudioFormatInfo audioFormatInf4) => CalculateValue(audioFormatInf4.SampleRate)).ThenBy((AudioFormatInfo audioFormatInf5) => ResolveDouble(audioFormatInf5, flag: true).GetValueOrDefault(double.MaxValue)).ThenBy((AudioFormatInfo audioFormatInf6) => CalculateValueAudioFormatInfo(audioFormatInf6))
			.ThenByDescending((AudioFormatInfo audioFormatInf13) => audioFormatInf13.Equals(audioFormatInfo))
			.ThenByDescending((AudioFormatInfo audioFormatInf7) => audioFormatInf7.SharedModeSupported)
			.First() : list2.OrderBy((AudioFormatInfo audioFormatInf8) => CalculateValue(audioFormatInf8.SampleRate)).ThenBy((AudioFormatInfo audioFormatInf9) => CalculateValueAudioFormatInfo(audioFormatInf9)).ThenByDescending((AudioFormatInfo audioFormatInf14) => audioFormatInf14.Equals(audioFormatInfo))
			.ThenByDescending((AudioFormatInfo audioFormatInf10) => audioFormatInf10.SharedModeSupported)
			.ThenBy((AudioFormatInfo audioFormatInf11) => ResolveDouble(audioFormatInf11, flag: false).GetValueOrDefault(double.MaxValue))
			.First());
		AudioFormatInfoEntry audioFormatInfoEntry2 = new AudioFormatInfoEntry();
		audioFormatInfoEntry2.SetAudioFormatInfo(audioFormatInfo2);
		return audioFormatInfoEntry2;
	}

	private static int CalculateValue(int value)
	{
		return value switch
		{
			48000 => 0, 
			44100 => 1, 
			96000 => 2, 
			_ => 10 + Math.Abs(value - 48000) / 1000, 
		};
	}

	private static int CalculateValueAudioFormatInfo(AudioFormatInfo audioFormatInfo)
	{
		int num = ((audioFormatInfo.ValidBitsPerSample > 0) ? audioFormatInfo.ValidBitsPerSample : audioFormatInfo.BitsPerSample);
		return num switch
		{
			32 => 1, 
			24 => 0, 
			16 => 2, 
			_ => 10 + Math.Abs(num - 24), 
		};
	}

	private static double? ResolveDouble(AudioFormatInfo audioFormatInfo, bool flag)
	{
		AudioEnginePeriodInfo enginePeriod = audioFormatInfo.EnginePeriod;
		if (enginePeriod == null)
		{
			return null;
		}
		return AudioPeriodMath.FramesToMilliseconds(flag ? enginePeriod.MinimumFrames : enginePeriod.DefaultFrames, audioFormatInfo.SampleRate);
	}
}
