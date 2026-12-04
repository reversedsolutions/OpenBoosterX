using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using PIManagerX.Audio;

namespace BoosterX.Core;

internal sealed class AudioService3 : IDisposable
{
	private static readonly Lazy<AudioService3> _lazy = new Lazy<AudioService3>(() => new AudioService3());

	private readonly AudioEndpointManager _audioEndpointManager;

	private bool _isEnabled;

	private EventHandler<AudioEndpointChangedEventArgs> _eventHandler;

	private AudioService3()
	{
		_audioEndpointManager = new AudioEndpointManager();
		_audioEndpointManager.EndpointChanged += OnAudioEndpointChanged;
	}

	internal static AudioService3 GetInstance()
	{
		return _lazy.Value;
	}

	internal static void CleanupResources()
	{
		if (_lazy.IsValueCreated)
		{
			_lazy.Value.Dispose();
		}
	}

	internal void Subscribe(EventHandler<AudioEndpointChangedEventArgs> eventHandler)
	{
		EventHandler<AudioEndpointChangedEventArgs> eventHandler2 = _eventHandler;
		EventHandler<AudioEndpointChangedEventArgs> eventHandler3;
		do
		{
			eventHandler3 = eventHandler2;
			EventHandler<AudioEndpointChangedEventArgs> value = (EventHandler<AudioEndpointChangedEventArgs>)Delegate.Combine(eventHandler3, eventHandler);
			eventHandler2 = Interlocked.CompareExchange(ref _eventHandler, value, eventHandler3);
		}
		while ((object)eventHandler2 != eventHandler3);
	}

	internal void Unsubscribe(EventHandler<AudioEndpointChangedEventArgs> eventHandler)
	{
		EventHandler<AudioEndpointChangedEventArgs> eventHandler2 = _eventHandler;
		EventHandler<AudioEndpointChangedEventArgs> eventHandler3;
		do
		{
			eventHandler3 = eventHandler2;
			EventHandler<AudioEndpointChangedEventArgs> value = (EventHandler<AudioEndpointChangedEventArgs>)Delegate.Remove(eventHandler3, eventHandler);
			eventHandler2 = Interlocked.CompareExchange(ref _eventHandler, value, eventHandler3);
		}
		while ((object)eventHandler2 != eventHandler3);
	}

	internal Task<IReadOnlyList<AudioEndpointInfo>> ResolveReadOnlyListAsync(bool enabled)
	{
		return ResolveReadOnlyListAsyncBoolean(enabled);
	}

	internal async Task<AudioOperationResult> ResolveAudioOperationResultAsync(AudioEndpointChangeSet audioEndpointChangeSet)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		AppLogger.Info("[Audio][TempDiag][Service] Apply requested; " + FormatTextAudioEndpointChangeSet(audioEndpointChangeSet));
		try
		{
			AudioOperationResult audioOperationResult = await _audioEndpointManager.ApplyChangesAsync(audioEndpointChangeSet);
			string[] obj = new string[5] { "[Audio][TempDiag][Service] Apply completed; endpoint_id=", null, null, null, null };
			object obj2;
			if (audioEndpointChangeSet != null)
			{
				obj2 = audioEndpointChangeSet.EndpointId;
				if (obj2 != null)
				{
					goto IL_00ce;
				}
			}
			obj2 = "<none>";
			goto IL_00ce;
			IL_00ce:
			obj[1] = (string)obj2;
			obj[2] = "; ";
			obj[3] = $"succeeded={audioOperationResult.Succeeded}; errors={audioOperationResult.Errors.Count}; ";
			obj[4] = $"elapsed_ms={stopwatch.ElapsedMilliseconds}.";
			AppLogger.Info(string.Concat(obj));
			using IEnumerator<string> enumerator = audioOperationResult.Errors.GetEnumerator();
			string current;
			object obj3;
			for (; enumerator.MoveNext(); AppLogger.Warn("[Audio][TempDiag][Service] Apply detail; endpoint_id=" + (string)obj3 + "; " + current))
			{
				current = enumerator.Current;
				if (audioEndpointChangeSet != null)
				{
					obj3 = audioEndpointChangeSet.EndpointId;
					if (obj3 != null)
					{
						continue;
					}
				}
				obj3 = "<none>";
			}
			return audioOperationResult;
		}
		catch (Exception exception)
		{
			object obj4;
			if (audioEndpointChangeSet != null)
			{
				obj4 = audioEndpointChangeSet.EndpointId;
				if (obj4 != null)
				{
					goto IL_01ad;
				}
			}
			obj4 = "<none>";
			goto IL_01ad;
			IL_01ad:
			AppLogger.Error("[Audio][TempDiag][Service] Apply failed; endpoint_id=" + (string)obj4 + "; " + $"elapsed_ms={stopwatch.ElapsedMilliseconds}.", exception);
			throw;
		}
	}

	internal Task<AudioEndpointInfo> ResolveAudioEndpointInfoAsync(string value)
	{
		return _audioEndpointManager.GetEndpointAsync(value);
	}

	public void Dispose()
	{
		if (!_isEnabled)
		{
			_isEnabled = true;
			_audioEndpointManager.EndpointChanged -= OnAudioEndpointChanged;
			_audioEndpointManager.Dispose();
		}
	}

	void IDisposable.Dispose()
	{

		this.Dispose();
	}

	private void OnAudioEndpointChanged(object sender, AudioEndpointChangedEventArgs e)
	{
		AppLogger.Info("[Audio][TempDiag][Service] Core Audio notification; reason=" + e.Reason + "; endpoint_id=" + (e.EndpointId ?? "<none>") + "; property_key=" + FormatText(e) + ".");
		_eventHandler?.Invoke(this, e);
	}

	private static string FormatText(AudioEndpointChangedEventArgs e)
	{
		if (e.PropertyFormatId.HasValue && e.PropertyId.HasValue)
		{
			return $"{e.PropertyFormatId.Value:D}/{e.PropertyId.Value}";
		}
		return "<none>";
	}

	private async Task<IReadOnlyList<AudioEndpointInfo>> ResolveReadOnlyListAsyncBoolean(bool enabled)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		AppLogger.Info("[Audio][TempDiag][Service] Core Audio enumeration started.");
		try
		{
			IReadOnlyList<AudioEndpointInfo> readOnlyList = await _audioEndpointManager.EnumerateAsync(enabled);
			AppLogger.Info("[Audio][TempDiag][Service] Core Audio enumeration completed; " + $"endpoints={readOnlyList.Count}; elapsed_ms={stopwatch.ElapsedMilliseconds}.");
			foreach (AudioEndpointInfo item in readOnlyList)
			{
				AppLogger.Info(FormatTextAudioEndpointInfo(item));
				using (IEnumerator<AudioFormatInfo> enumerator2 = (item.SupportedFormats ?? Array.Empty<AudioFormatInfo>()).GetEnumerator())
				{
					string[] obj;
					object obj4;
					for (; enumerator2.MoveNext(); obj[12] = (string)obj4, obj[13] = ".", AppLogger.Info(string.Concat(obj)))
					{
						AudioFormatInfo current2 = enumerator2.Current;
						obj = new string[14]
						{
							"[Audio][TempDiag][Service] Format; endpoint_id=",
							item.Id ?? "<none>",
							"; ",
							$"format={FormatTextAudioFormatInfo(current2)}; shared={current2.SharedModeSupported}; ",
							$"exclusive={current2.ExclusiveModeSupported}; closest_shared={FormatTextAudioFormatInfo(current2.ClosestSharedModeFormat)}; ",
							"default_frames=",
							null,
							null,
							null,
							null,
							null,
							null,
							null,
							null
						};
						AudioEnginePeriodInfo enginePeriod = current2.EnginePeriod;
						object obj2;
						if (enginePeriod != null)
						{
							obj2 = enginePeriod.DefaultFrames.ToString();
							if (obj2 != null)
							{
								goto IL_01a8;
							}
						}
						obj2 = "<none>";
						goto IL_01a8;
						IL_0208:
						object obj3;
						obj[10] = (string)obj3;
						obj[11] = "; maximum_frames=";
						AudioEnginePeriodInfo enginePeriod2 = current2.EnginePeriod;
						if (enginePeriod2 != null)
						{
							obj4 = enginePeriod2.MaximumFrames.ToString();
							if (obj4 != null)
							{
								continue;
							}
						}
						obj4 = "<none>";
						continue;
						IL_01a8:
						obj[6] = (string)obj2;
						obj[7] = "; fundamental_frames=";
						AudioEnginePeriodInfo enginePeriod3 = current2.EnginePeriod;
						object obj5;
						if (enginePeriod3 != null)
						{
							obj5 = enginePeriod3.FundamentalFrames.ToString();
							if (obj5 != null)
							{
								goto IL_01d7;
							}
						}
						obj5 = "<none>";
						goto IL_01d7;
						IL_01d7:
						obj[8] = (string)obj5;
						obj[9] = "; minimum_frames=";
						AudioEnginePeriodInfo enginePeriod4 = current2.EnginePeriod;
						if (enginePeriod4 != null)
						{
							obj3 = enginePeriod4.MinimumFrames.ToString();
							if (obj3 != null)
							{
								goto IL_0208;
							}
						}
						obj3 = "<none>";
						goto IL_0208;
					}
				}
				foreach (string item2 in item.Diagnostics ?? Array.Empty<string>())
				{
					AppLogger.Warn("[Audio][TempDiag][Service] Endpoint diagnostic; endpoint_id=" + (item.Id ?? "<none>") + "; " + item2);
				}
			}
			return readOnlyList;
		}
		catch (Exception exception)
		{
			AppLogger.Error("[Audio][TempDiag][Service] Core Audio enumeration failed; " + $"elapsed_ms={stopwatch.ElapsedMilliseconds}.", exception);
			throw;
		}
	}

	private static string FormatTextAudioEndpointInfo(AudioEndpointInfo audioEndpointInfo)
	{
		if (audioEndpointInfo == null)
		{
			return "[Audio][TempDiag][Service] Endpoint result is null.";
		}
		string[] obj = new string[23]
		{
			"[Audio][TempDiag][Service] Endpoint; id=",
			audioEndpointInfo.Id ?? "<none>",
			"; ",
			string.Format("name={0}; flow={1}; state={2}; ", audioEndpointInfo.FriendlyName ?? "<none>", audioEndpointInfo.Flow, audioEndpointInfo.State),
			$"default_roles={audioEndpointInfo.DefaultRoles}; device_format={FormatTextAudioFormatInfo(audioEndpointInfo.DeviceFormat)}; ",
			$"mix_format={FormatTextAudioFormatInfo(audioEndpointInfo.MixFormat)}; supported_formats={audioEndpointInfo.SupportedFormats?.Count ?? 0}; ",
			"oem_format=",
			FormatTextAudioFormatInfo(audioEndpointInfo.OemFormat),
			"; current_engine_format=",
			FormatTextAudioFormatInfo(audioEndpointInfo.CurrentEnginePeriod?.Format),
			"; current_period_frames=",
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null
		};
		AudioCurrentEnginePeriodInfo currentEnginePeriod = audioEndpointInfo.CurrentEnginePeriod;
		object obj2;
		if (currentEnginePeriod != null)
		{
			obj2 = currentEnginePeriod.PeriodFrames.ToString();
			if (obj2 != null)
			{
				goto IL_011e;
			}
		}
		obj2 = "<none>";
		goto IL_011e;
		IL_011e:
		obj[11] = (string)obj2;
		obj[12] = "; volume=";
		float? volumeScalar = audioEndpointInfo.VolumeScalar;
		object obj3;
		if (volumeScalar.HasValue)
		{
			obj3 = volumeScalar.GetValueOrDefault().ToString("0.###", CultureInfo.InvariantCulture);
			if (obj3 != null)
			{
				goto IL_0161;
			}
		}
		obj3 = "<none>";
		goto IL_0161;
		IL_0199:
		object obj4;
		obj[15] = (string)obj4;
		obj[16] = "; sysfx=";
		bool? systemEffectsEnabled = audioEndpointInfo.SystemEffectsEnabled;
		object obj5;
		if (systemEffectsEnabled.HasValue)
		{
			obj5 = systemEffectsEnabled.GetValueOrDefault().ToString();
			if (obj5 != null)
			{
				goto IL_01d1;
			}
		}
		obj5 = "<none>";
		goto IL_01d1;
		IL_0161:
		obj[13] = (string)obj3;
		obj[14] = "; muted=";
		systemEffectsEnabled = audioEndpointInfo.Muted;
		if (systemEffectsEnabled.HasValue)
		{
			obj4 = systemEffectsEnabled.GetValueOrDefault().ToString();
			if (obj4 != null)
			{
				goto IL_0199;
			}
		}
		obj4 = "<none>";
		goto IL_0199;
		IL_01d1:
		obj[17] = (string)obj5;
		obj[18] = "; ";
		obj[19] = $"effects={audioEndpointInfo.Effects?.Count ?? 0}; diagnostics={audioEndpointInfo.Diagnostics?.Count ?? 0}; ";
		obj[20] = $"capabilities=volume:{audioEndpointInfo.Capabilities?.CanChangeVolume};mute:{audioEndpointInfo.Capabilities?.CanMute};";
		obj[21] = $"default:{audioEndpointInfo.Capabilities?.CanSetDefault};visibility:{audioEndpointInfo.Capabilities?.CanChangeVisibility};";
		obj[22] = $"format:{audioEndpointInfo.Capabilities?.CanChangeFormat};sysfx:{audioEndpointInfo.Capabilities?.CanChangeSystemEffects}.";
		return string.Concat(obj);
	}

	private static string FormatTextAudioEndpointChangeSet(AudioEndpointChangeSet audioEndpointChangeSet)
	{
		if (audioEndpointChangeSet == null)
		{
			return "endpoint_id=<none>; changes=<null>.";
		}
		string[] obj = new string[15]
		{
			"endpoint_id=",
			audioEndpointChangeSet.EndpointId ?? "<none>",
			"; volume=",
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null
		};
		float? volumeScalar = audioEndpointChangeSet.VolumeScalar;
		object obj2;
		if (volumeScalar.HasValue)
		{
			obj2 = volumeScalar.GetValueOrDefault().ToString("0.###", CultureInfo.InvariantCulture);
			if (obj2 != null)
			{
				goto IL_0069;
			}
		}
		obj2 = "<unchanged>";
		goto IL_0069;
		IL_009f:
		object obj3;
		obj[5] = (string)obj3;
		obj[6] = "; visible=";
		bool? endpointVisible = audioEndpointChangeSet.EndpointVisible;
		object obj4;
		if (endpointVisible.HasValue)
		{
			obj4 = endpointVisible.GetValueOrDefault().ToString();
			if (obj4 != null)
			{
				goto IL_00d5;
			}
		}
		obj4 = "<unchanged>";
		goto IL_00d5;
		IL_0069:
		obj[3] = (string)obj2;
		obj[4] = "; muted=";
		endpointVisible = audioEndpointChangeSet.Muted;
		if (endpointVisible.HasValue)
		{
			obj3 = endpointVisible.GetValueOrDefault().ToString();
			if (obj3 != null)
			{
				goto IL_009f;
			}
		}
		obj3 = "<unchanged>";
		goto IL_009f;
		IL_018d:
		object obj5;
		obj[14] = $"default_roles={obj5}; effects={audioEndpointChangeSet.EffectStates?.Count ?? 0}.";
		return string.Concat(obj);
		IL_00d5:
		obj[7] = (string)obj4;
		obj[8] = "; format=";
		obj[9] = FormatTextAudioFormatInfo(audioEndpointChangeSet.DeviceFormat);
		obj[10] = "; sysfx=";
		endpointVisible = audioEndpointChangeSet.SystemEffectsEnabled;
		object obj6;
		if (endpointVisible.HasValue)
		{
			obj6 = endpointVisible.GetValueOrDefault().ToString();
			if (obj6 != null)
			{
				goto IL_0124;
			}
		}
		obj6 = "<unchanged>";
		goto IL_0124;
		IL_0124:
		obj[11] = (string)obj6;
		obj[12] = "; ";
		obj[13] = $"set_default={audioEndpointChangeSet.SetDefault}; set_communications_default={audioEndpointChangeSet.SetCommunicationsDefault}; ";
		AudioDefaultRole? defaultRolesToSet = audioEndpointChangeSet.DefaultRolesToSet;
		if (defaultRolesToSet.HasValue)
		{
			obj5 = defaultRolesToSet.GetValueOrDefault().ToString();
			if (obj5 != null)
			{
				goto IL_018d;
			}
		}
		obj5 = "<unchanged>";
		goto IL_018d;
	}

	private static string FormatTextAudioFormatInfo(AudioFormatInfo audioFormatInfo)
	{
		if (audioFormatInfo != null)
		{
			return $"{audioFormatInfo.SampleRate}Hz/{audioFormatInfo.ValidBitsPerSample}/{audioFormatInfo.BitsPerSample}bit/{audioFormatInfo.Channels}ch/{audioFormatInfo.SubFormat:D}" + $"/tag=0x{audioFormatInfo.FormatTag:X4}/mask=0x{audioFormatInfo.ChannelMask:X8}/extensible={audioFormatInfo.IsExtensible}";
		}
		return "<none>";
	}
}
