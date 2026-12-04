using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using PIManagerX.Audio.Interop;

namespace PIManagerX.Audio;

internal static class AudioFormatCodec
{
	private static readonly int[] SampleRates = new int[13]
	{
		8000, 11025, 16000, 22050, 32000, 44100, 48000, 88200, 96000, 176400,
		192000, 352800, 384000
	};

	private static readonly ushort[] PcmBitDepths = new ushort[3] { 16, 24, 32 };

	internal static AudioFormatInfo FromPointer(IntPtr formatPointer)
	{
		if (formatPointer == IntPtr.Zero)
		{
			return null;
		}
		WaveFormatEx waveFormatEx = (WaveFormatEx)Marshal.PtrToStructure(formatPointer, typeof(WaveFormatEx));
		AudioFormatInfo audioFormatInfo = new AudioFormatInfo
		{
			FormatTag = waveFormatEx.FormatTag,
			Channels = waveFormatEx.Channels,
			SampleRate = checked((int)waveFormatEx.SamplesPerSec),
			BitsPerSample = waveFormatEx.BitsPerSample,
			ValidBitsPerSample = waveFormatEx.BitsPerSample,
			IsExtensible = (waveFormatEx.FormatTag == 65534)
		};
		if (audioFormatInfo.IsExtensible && waveFormatEx.ExtraSize >= 22)
		{
			WaveFormatExtensible waveFormatExtensible = (WaveFormatExtensible)Marshal.PtrToStructure(formatPointer, typeof(WaveFormatExtensible));
			audioFormatInfo.ValidBitsPerSample = waveFormatExtensible.ValidBitsPerSample;
			audioFormatInfo.ChannelMask = waveFormatExtensible.ChannelMask;
			audioFormatInfo.SubFormat = waveFormatExtensible.SubFormat;
		}
		else if (waveFormatEx.FormatTag == 1)
		{
			audioFormatInfo.SubFormat = AudioFormatConstants.PcmSubFormat;
		}
		else if (waveFormatEx.FormatTag == 3)
		{
			audioFormatInfo.SubFormat = AudioFormatConstants.IeeeFloatSubFormat;
		}
		return audioFormatInfo;
	}

	internal static IntPtr ToPointer(AudioFormatInfo format, bool useWaveFormatEx = false)
	{
		if (format == null)
		{
			throw new ArgumentNullException("format");
		}
		ushort bitsPerSample = format.BitsPerSample;
		WaveFormatExtensible waveFormatExtensible = default(WaveFormatExtensible);
		WaveFormatExtensible structure;
		checked
		{
			waveFormatExtensible.Format = new WaveFormatEx
			{
				FormatTag = 65534,
				Channels = format.Channels,
				SamplesPerSec = (uint)format.SampleRate,
				BitsPerSample = bitsPerSample,
				BlockAlign = (ushort)(format.Channels * unchecked(bitsPerSample / 8)),
				ExtraSize = 22
			};
			waveFormatExtensible.ValidBitsPerSample = ((format.ValidBitsPerSample > 0) ? format.ValidBitsPerSample : bitsPerSample);
			waveFormatExtensible.ChannelMask = format.ChannelMask;
			waveFormatExtensible.SubFormat = format.SubFormat;
			structure = waveFormatExtensible;
			structure.Format.AverageBytesPerSec = structure.Format.SamplesPerSec * structure.Format.BlockAlign;
		}
		if (useWaveFormatEx || (!format.IsExtensible && (format.FormatTag == 1 || format.FormatTag == 3)))
		{
			WaveFormatEx format2 = structure.Format;
			format2.FormatTag = (ushort)((!(format.SubFormat == AudioFormatConstants.IeeeFloatSubFormat)) ? 1 : 3);
			format2.ExtraSize = 0;
			IntPtr intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(WaveFormatEx)));
			Marshal.StructureToPtr(format2, intPtr, fDeleteOld: false);
			return intPtr;
		}
		IntPtr intPtr2 = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(WaveFormatExtensible)));
		Marshal.StructureToPtr(structure, intPtr2, fDeleteOld: false);
		return intPtr2;
	}

	internal static int CheckExclusiveFormatSupport(IAudioClient audioClient, AudioFormatInfo format, out IntPtr formatPointer)
	{
		formatPointer = ToPointer(format);
		IntPtr closestMatch = IntPtr.Zero;
		IntPtr intPtr = IntPtr.Zero;
		try
		{
			int num = audioClient.IsFormatSupported(AudioClientShareMode.Exclusive, formatPointer, out closestMatch);
			if (num == 0 || format.SubFormat != AudioFormatConstants.PcmSubFormat || format.Channels < 1 || format.Channels > 2 || (format.ValidBitsPerSample != 0 && format.ValidBitsPerSample != format.BitsPerSample) || (format.ChannelMask != 0 && format.ChannelMask != (uint)((format.Channels == 1) ? 4 : 3)))
			{
				return num;
			}
			if (closestMatch != IntPtr.Zero)
			{
				CoreAudioNativeMethods.CoTaskMemFree(closestMatch);
				closestMatch = IntPtr.Zero;
			}
			intPtr = ToPointer(format, useWaveFormatEx: true);
			return audioClient.IsFormatSupported(AudioClientShareMode.Exclusive, intPtr, out closestMatch);
		}
		finally
		{
			if (intPtr != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(intPtr);
			}
			if (closestMatch != IntPtr.Zero)
			{
				CoreAudioNativeMethods.CoTaskMemFree(closestMatch);
			}
		}
	}

	internal static IList<AudioFormatInfo> EnumerateSupportedFormats(IAudioClient audioClient, IAudioClient3 audioClient3, AudioFormatInfo baseFormat, params AudioFormatInfo[] reportedFormats)
	{
		List<AudioFormatInfo> list = new List<AudioFormatInfo>();
		if (baseFormat == null || baseFormat.Channels == 0 || (baseFormat.SubFormat != AudioFormatConstants.PcmSubFormat && baseFormat.SubFormat != AudioFormatConstants.IeeeFloatSubFormat))
		{
			if (baseFormat != null)
			{
				TryAddSupportedFormat(audioClient, audioClient3, list, baseFormat.Clone(), forceInclude: true);
			}
			return list;
		}
		int[] sampleRates = SampleRates;
		foreach (int sampleRate in sampleRates)
		{
			ushort[] pcmBitDepths = PcmBitDepths;
			foreach (ushort bitDepth in pcmBitDepths)
			{
				TryAddSupportedFormat(audioClient, audioClient3, list, CreateCandidate(baseFormat, sampleRate, bitDepth, AudioFormatConstants.PcmSubFormat));
			}
			AudioFormatInfo audioFormatInfo = CreateCandidate(baseFormat, sampleRate, 32, AudioFormatConstants.PcmSubFormat);
			audioFormatInfo.ValidBitsPerSample = 24;
			TryAddSupportedFormat(audioClient, audioClient3, list, audioFormatInfo);
			TryAddSupportedFormat(audioClient, audioClient3, list, CreateCandidate(baseFormat, sampleRate, 32, AudioFormatConstants.IeeeFloatSubFormat));
		}
		foreach (AudioFormatInfo reportedFormat in reportedFormats.Where((AudioFormatInfo format) => format != null))
		{
			if (!list.Any((AudioFormatInfo format) => format.Equals(reportedFormat)))
			{
				TryAddSupportedFormat(audioClient, audioClient3, list, reportedFormat.Clone(), forceInclude: true);
			}
		}
		return (from format in list
			orderby (format.ValidBitsPerSample <= 0) ? format.BitsPerSample : format.ValidBitsPerSample, format.SampleRate, format.SubFormat
			select format).ToList();
	}

	private static AudioFormatInfo CreateCandidate(AudioFormatInfo baseFormat, int sampleRate, ushort bitDepth, Guid subFormat)
	{
		return new AudioFormatInfo
		{
			FormatTag = 65534,
			Channels = baseFormat.Channels,
			SampleRate = sampleRate,
			BitsPerSample = bitDepth,
			ValidBitsPerSample = bitDepth,
			ChannelMask = baseFormat.ChannelMask,
			SubFormat = subFormat,
			IsExtensible = true
		};
	}

	private static void TryAddSupportedFormat(IAudioClient audioClient, IAudioClient3 audioClient3, ICollection<AudioFormatInfo> formats, AudioFormatInfo candidate, bool forceInclude = false)
	{
		IntPtr formatPointer = IntPtr.Zero;
		IntPtr closestMatch = IntPtr.Zero;
		try
		{
			int num = CheckExclusiveFormatSupport(audioClient, candidate, out formatPointer);
			candidate.ExclusiveModeSupported = num == 0;
			Marshal.FreeHGlobal(formatPointer);
			formatPointer = IntPtr.Zero;
			formatPointer = ToPointer(candidate);
			int num2 = audioClient.IsFormatSupported(AudioClientShareMode.Shared, formatPointer, out closestMatch);
			candidate.SharedModeSupported = num2 == 0;
			if (num2 == 1 && closestMatch != IntPtr.Zero)
			{
				candidate.ClosestSharedModeFormat = FromPointer(closestMatch);
			}
			if (candidate.SharedModeSupported && audioClient3 != null && audioClient3.GetSharedModeEnginePeriod(formatPointer, out var defaultPeriodFrames, out var fundamentalPeriodFrames, out var minimumPeriodFrames, out var maximumPeriodFrames) >= 0)
			{
				candidate.EnginePeriod = new AudioEnginePeriodInfo
				{
					DefaultFrames = defaultPeriodFrames,
					FundamentalFrames = fundamentalPeriodFrames,
					MinimumFrames = minimumPeriodFrames,
					MaximumFrames = maximumPeriodFrames
				};
			}
			if (candidate.ExclusiveModeSupported || candidate.SharedModeSupported || forceInclude)
			{
				formats.Add(candidate);
			}
		}
		finally
		{
			if (closestMatch != IntPtr.Zero)
			{
				CoreAudioNativeMethods.CoTaskMemFree(closestMatch);
			}
			if (formatPointer != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(formatPointer);
			}
		}
	}
}
