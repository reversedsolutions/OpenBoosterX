#define TRACE
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using PIManagerX.Audio.Interop;

namespace PIManagerX.Audio;

public sealed class AudioEndpointManager : IDisposable
{
	private sealed class FormatCacheEntry
	{
		internal string Signature { get; set; }

		internal IList<AudioFormatInfo> Formats { get; set; }
	}

	private sealed class NotificationClient : IMMNotificationClient
	{
		private readonly Action<string, string, Guid?, uint?> _callback;

		internal NotificationClient(Action<string, string, Guid?, uint?> callback)
		{
			_callback = callback;
		}

		public int OnDeviceStateChanged(string deviceId, uint newState)
		{
			_callback(deviceId, "StateChanged", null, null);
			return 0;
		}

		public int OnDeviceAdded(string deviceId)
		{
			_callback(deviceId, "Added", null, null);
			return 0;
		}

		public int OnDeviceRemoved(string deviceId)
		{
			_callback(deviceId, "Removed", null, null);
			return 0;
		}

		public int OnDefaultDeviceChanged(EDataFlow flow, ERole role, string defaultDeviceId)
		{
			_callback(defaultDeviceId, "DefaultChanged", null, null);
			return 0;
		}

		public int OnPropertyValueChanged(string deviceId, PropertyKey key)
		{
			_callback(deviceId, "PropertyChanged", key.FormatId, key.PropertyId);
			return 0;
		}
	}

	private readonly BlockingCollection<Action> _workQueue = new BlockingCollection<Action>();

	private readonly Thread _workerThread;

	private readonly PolicyConfigCompatibility _policyConfig = new PolicyConfigCompatibility();

	private readonly object _formatCacheLock = new object();

	private readonly Dictionary<string, FormatCacheEntry> _formatCache = new Dictionary<string, FormatCacheEntry>(StringComparer.OrdinalIgnoreCase);

	private readonly TaskCompletionSource<bool> _initialization = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);

	private IMMDeviceEnumerator _enumerator;

	private NotificationClient _notificationClient;

	private bool _disposed;

	public event EventHandler<AudioEndpointChangedEventArgs> EndpointChanged;

	public AudioEndpointManager()
	{
		_workerThread = new Thread(WorkerMain)
		{
			IsBackground = true,
			Name = "PIManagerX Core Audio"
		};
		_workerThread.SetApartmentState(ApartmentState.STA);
		_workerThread.Start();
		_initialization.Task.GetAwaiter().GetResult();
	}

	public Task<IReadOnlyList<AudioEndpointInfo>> EnumerateAsync(bool refreshCapabilities = false)
	{
		return InvokeAsync(delegate
		{
			if (refreshCapabilities)
			{
				lock (_formatCacheLock)
				{
					_formatCache.Clear();
				}
			}
			return EnumerateCore();
		});
	}

	public Task<AudioOperationResult> ApplyChangesAsync(AudioEndpointChangeSet changes)
	{
		if (changes == null)
		{
			throw new ArgumentNullException("changes");
		}
		AudioEndpointChangeSet snapshot = changes.Clone();
		return InvokeAsync(() => ApplyChangesCore(snapshot));
	}

	public Task<AudioEndpointInfo> GetEndpointAsync(string endpointId)
	{
		if (string.IsNullOrWhiteSpace(endpointId))
		{
			throw new ArgumentException("An endpoint ID is required.", "endpointId");
		}
		return InvokeAsync(() => TryReadEndpoint(endpointId));
	}

	public void Dispose()
	{
		if (!_disposed)
		{
			_disposed = true;
			_workQueue.CompleteAdding();
			if (Thread.CurrentThread != _workerThread)
			{
				_workerThread.Join(TimeSpan.FromSeconds(5.0));
			}
			_workQueue.Dispose();
		}
	}

	private Task<T> InvokeAsync<T>(Func<T> operation)
	{
		if (_disposed)
		{
			throw new ObjectDisposedException("AudioEndpointManager");
		}
		TaskCompletionSource<T> completion = new TaskCompletionSource<T>(TaskCreationOptions.RunContinuationsAsynchronously);
		try
		{
			_workQueue.Add(delegate
			{
				try
				{
					completion.SetResult(operation());
				}
				catch (Exception exception)
				{
					completion.SetException(exception);
				}
			});
		}
		catch (InvalidOperationException)
		{
			completion.SetException(new ObjectDisposedException("AudioEndpointManager"));
		}
		return completion.Task;
	}

	private void WorkerMain()
	{
		bool flag = false;
		try
		{
			int num = CoreAudioNativeMethods.CoInitializeEx(IntPtr.Zero, 2u);
			if (num < 0 && num != -2147417850)
			{
				CoreAudioInterop.ThrowIfFailed(num, "CoInitializeEx failed.");
			}
			flag = num >= 0;
			_enumerator = (IMMDeviceEnumerator)new MMDeviceEnumeratorComObject();
			_notificationClient = new NotificationClient(RaiseEndpointChanged);
			CoreAudioInterop.ThrowIfFailed(_enumerator.RegisterEndpointNotificationCallback(_notificationClient), "RegisterEndpointNotificationCallback failed.");
			_initialization.SetResult(result: true);
			foreach (Action item in _workQueue.GetConsumingEnumerable())
			{
				item();
			}
		}
		catch (Exception exception)
		{
			_initialization.TrySetException(exception);
		}
		finally
		{
			if (_enumerator != null && _notificationClient != null)
			{
				_enumerator.UnregisterEndpointNotificationCallback(_notificationClient);
			}
			CoreAudioInterop.Release(_enumerator);
			_enumerator = null;
			_notificationClient = null;
			if (flag)
			{
				CoreAudioNativeMethods.CoUninitialize();
			}
		}
	}

	private IReadOnlyList<AudioEndpointInfo> EnumerateCore()
	{
		IDictionary<string, AudioDefaultRole> defaults = ReadDefaultEndpoints();
		List<AudioEndpointInfo> list = new List<AudioEndpointInfo>();
		IMMDeviceCollection devices = null;
		try
		{
			CoreAudioInterop.ThrowIfFailed(_enumerator.EnumAudioEndpoints(EDataFlow.All, 15u, out devices), "EnumAudioEndpoints failed.");
			CoreAudioInterop.ThrowIfFailed(devices.GetCount(out var count), "IMMDeviceCollection.GetCount failed.");
			for (uint num = 0u; num < count; num++)
			{
				IMMDevice device = null;
				try
				{
					CoreAudioInterop.ThrowIfFailed(devices.Item(num, out device), "IMMDeviceCollection.Item failed.");
					list.Add(ReadEndpoint(device, defaults));
				}
				catch (Exception ex)
				{
					list.Add(new AudioEndpointInfo
					{
						FriendlyName = "Core Audio endpoint",
						Diagnostics = new List<string> { ex.Message }
					});
				}
				finally
				{
					CoreAudioInterop.Release(device);
				}
			}
		}
		finally
		{
			CoreAudioInterop.Release(devices);
		}
		return list.OrderBy((AudioEndpointInfo endpoint) => endpoint.Flow).ThenBy((AudioEndpointInfo endpoint) => endpoint.FriendlyName, StringComparer.CurrentCultureIgnoreCase).ToList();
	}

	private AudioEndpointInfo ReadEndpoint(IMMDevice device, IDictionary<string, AudioDefaultRole> defaults)
	{
		CoreAudioInterop.ThrowIfFailed(device.GetId(out var id), "IMMDevice.GetId failed.");
		CoreAudioInterop.ThrowIfFailed(device.GetState(out var state), "IMMDevice.GetState failed.");
		EDataFlow flow = EDataFlow.Render;
		CoreAudioInterop.ThrowIfFailed(((IMMEndpoint)device).GetDataFlow(out flow), "IMMEndpoint.GetDataFlow failed.");
		AudioDefaultRole value;
		AudioEndpointInfo audioEndpointInfo = new AudioEndpointInfo
		{
			Id = id,
			Flow = ((flow == EDataFlow.Capture) ? AudioDataFlow.Capture : AudioDataFlow.Render),
			State = (AudioEndpointState)state,
			DefaultRoles = (defaults.TryGetValue(id, out value) ? value : AudioDefaultRole.None)
		};
		ReadProperties(device, audioEndpointInfo);
		ReadVolume(device, audioEndpointInfo);
		ReadAudioClientDetails(device, audioEndpointInfo);
		bool flag = _policyConfig.IsAvailable();
		audioEndpointInfo.Capabilities.CanSetDefault = flag;
		audioEndpointInfo.Capabilities.CanSetCommunicationsDefault = flag;
		audioEndpointInfo.Capabilities.CanChangeVisibility = flag;
		audioEndpointInfo.Capabilities.CanChangeFormat = CanChangeDeviceFormat(audioEndpointInfo, flag);
		audioEndpointInfo.Capabilities.CanChangeSystemEffects = flag && audioEndpointInfo.SystemEffectsEnabled.HasValue;
		audioEndpointInfo.Capabilities.CanManageIndividualEffects = false;
		audioEndpointInfo.FriendlyName = (string.IsNullOrWhiteSpace(audioEndpointInfo.FriendlyName) ? (audioEndpointInfo.DeviceDescription ?? id) : audioEndpointInfo.FriendlyName);
		return audioEndpointInfo;
	}

	internal static bool CanChangeDeviceFormat(AudioEndpointInfo endpoint, bool policyConfigAvailable)
	{
		if (policyConfigAvailable)
		{
			return endpoint.SupportedFormats.Any((AudioFormatInfo format) => format.ExclusiveModeSupported && !format.Equals(endpoint.DeviceFormat));
		}
		return false;
	}

	private static void ReadProperties(IMMDevice device, AudioEndpointInfo endpoint)
	{
		IPropertyStore properties = null;
		try
		{
			CoreAudioInterop.ThrowIfFailed(device.OpenPropertyStore(0, out properties), "IMMDevice.OpenPropertyStore failed.");
			endpoint.FriendlyName = ReadString(properties, PropertyKeys.FriendlyName);
			endpoint.DeviceDescription = ReadString(properties, PropertyKeys.DeviceDescription);
			endpoint.InterfaceFriendlyName = ReadString(properties, PropertyKeys.InterfaceFriendlyName);
			endpoint.InstanceId = ReadString(properties, PropertyKeys.InstanceId);
			endpoint.ContainerId = ReadGuid(properties, PropertyKeys.ContainerId);
			endpoint.EndpointGuid = ReadString(properties, PropertyKeys.EndpointGuid);
			uint? num = ReadUInt32(properties, PropertyKeys.FormFactor);
			endpoint.FormFactor = (num.HasValue ? new AudioEndpointFormFactor?((AudioEndpointFormFactor)num.Value) : null);
			endpoint.PhysicalSpeakerMask = ReadUInt32(properties, PropertyKeys.PhysicalSpeakers);
			endpoint.FullRangeSpeakerMask = ReadUInt32(properties, PropertyKeys.FullRangeSpeakers);
			endpoint.JackSubType = ReadGuid(properties, PropertyKeys.JackSubType);
			endpoint.DefaultVolumeDecibels = ReadSingle(properties, PropertyKeys.DefaultVolumeDecibels);
			endpoint.DeviceFormat = ReadFormat(properties, PropertyKeys.AudioEngineDeviceFormat);
			endpoint.OemFormat = ReadFormat(properties, PropertyKeys.AudioEngineOemFormat);
			uint? num2 = ReadUInt32(properties, PropertyKeys.DisableSystemEffects);
			endpoint.SystemEffectsEnabled = (num2.HasValue ? new bool?(num2.Value == 0) : null);
			endpoint.Capabilities.SupportsEventDrivenMode = ReadBoolean(properties, PropertyKeys.SupportsEventDrivenMode).GetValueOrDefault();
		}
		catch (Exception ex)
		{
			endpoint.Diagnostics.Add("Properties: " + ex.Message);
		}
		finally
		{
			CoreAudioInterop.Release(properties);
		}
	}

	private static void ReadVolume(IMMDevice device, AudioEndpointInfo endpoint)
	{
		IAudioEndpointVolume audioEndpointVolume = null;
		try
		{
			Guid interfaceId = CoreAudioInterop.AudioEndpointVolumeId;
			CoreAudioInterop.ThrowIfFailed(device.Activate(ref interfaceId, ClsContext.All, IntPtr.Zero, out var instance), "IMMDevice.Activate(IAudioEndpointVolume) failed.");
			audioEndpointVolume = (IAudioEndpointVolume)instance;
			CoreAudioInterop.ThrowIfFailed(audioEndpointVolume.GetMasterVolumeLevelScalar(out var level), "IAudioEndpointVolume.GetMasterVolumeLevelScalar failed.");
			CoreAudioInterop.ThrowIfFailed(audioEndpointVolume.GetMute(out var isMuted), "IAudioEndpointVolume.GetMute failed.");
			endpoint.VolumeScalar = level;
			endpoint.Muted = isMuted;
			endpoint.Capabilities.CanChangeVolume = true;
			endpoint.Capabilities.CanMute = true;
			if (audioEndpointVolume.GetChannelCount(out var channelCount) >= 0)
			{
				endpoint.VolumeChannelCount = channelCount;
			}
			if (audioEndpointVolume.GetVolumeRange(out var minimumDecibels, out var maximumDecibels, out var incrementDecibels) >= 0)
			{
				endpoint.MinimumVolumeDecibels = minimumDecibels;
				endpoint.MaximumVolumeDecibels = maximumDecibels;
				endpoint.VolumeIncrementDecibels = incrementDecibels;
			}
			if (audioEndpointVolume.QueryHardwareSupport(out var hardwareSupportMask) >= 0)
			{
				endpoint.VolumeHardwareSupport = hardwareSupportMask;
			}
		}
		catch (Exception ex)
		{
			endpoint.Diagnostics.Add("Volume: " + ex.Message);
		}
		finally
		{
			CoreAudioInterop.Release(audioEndpointVolume);
		}
	}

	private void ReadAudioClientDetails(IMMDevice device, AudioEndpointInfo endpoint)
	{
		IAudioClient audioClient = null;
		IAudioClient3 audioClient2 = null;
		IntPtr deviceFormat = IntPtr.Zero;
		IntPtr format2 = IntPtr.Zero;
		try
		{
			Guid interfaceId = CoreAudioInterop.AudioClientId;
			CoreAudioInterop.ThrowIfFailed(device.Activate(ref interfaceId, ClsContext.All, IntPtr.Zero, out var instance), "IMMDevice.Activate(IAudioClient) failed.");
			audioClient = (IAudioClient)instance;
			CoreAudioInterop.ThrowIfFailed(audioClient.GetMixFormat(out deviceFormat), "IAudioClient.GetMixFormat failed.");
			endpoint.MixFormat = AudioFormatCodec.FromPointer(deviceFormat);
			audioClient2 = TryGetAudioClient3(audioClient, endpoint);
			if (audioClient2 != null)
			{
				ConfigureAudioClient3(audioClient2, endpoint);
				uint currentPeriodFrames;
				int currentSharedModeEnginePeriod = audioClient2.GetCurrentSharedModeEnginePeriod(out format2, out currentPeriodFrames);
				if (currentSharedModeEnginePeriod >= 0)
				{
					endpoint.CurrentEnginePeriod = new AudioCurrentEnginePeriodInfo
					{
						Format = AudioFormatCodec.FromPointer(format2),
						PeriodFrames = currentPeriodFrames
					};
				}
				else
				{
					endpoint.Diagnostics.Add($"IAudioClient3.GetCurrentSharedModeEnginePeriod: HRESULT 0x{currentSharedModeEnginePeriod:X8}.");
				}
			}
			AudioFormatInfo baseFormat = endpoint.DeviceFormat ?? endpoint.OemFormat ?? endpoint.MixFormat;
			string text = BuildFormatCacheSignature(endpoint.DeviceFormat, endpoint.OemFormat, endpoint.MixFormat);
			FormatCacheEntry value;
			lock (_formatCacheLock)
			{
				_formatCache.TryGetValue(endpoint.Id, out value);
			}
			if (value != null && value.Signature == text)
			{
				endpoint.SupportedFormats = value.Formats.Select((AudioFormatInfo format) => format.Clone()).ToList();
			}
			else
			{
				endpoint.SupportedFormats = AudioFormatCodec.EnumerateSupportedFormats(audioClient, audioClient2, baseFormat, endpoint.DeviceFormat, endpoint.OemFormat, endpoint.MixFormat);
				lock (_formatCacheLock)
				{
					_formatCache[endpoint.Id] = new FormatCacheEntry
					{
						Signature = text,
						Formats = endpoint.SupportedFormats.Select((AudioFormatInfo format) => format.Clone()).ToList()
					};
				}
			}
			ReadEffects(audioClient, deviceFormat, endpoint);
		}
		catch (Exception ex)
		{
			endpoint.Diagnostics.Add("Audio client: " + ex.Message);
		}
		finally
		{
			if (deviceFormat != IntPtr.Zero)
			{
				CoreAudioNativeMethods.CoTaskMemFree(deviceFormat);
			}
			if (format2 != IntPtr.Zero)
			{
				CoreAudioNativeMethods.CoTaskMemFree(format2);
			}
			CoreAudioInterop.Release(audioClient);
		}
	}

	private static IAudioClient3 TryGetAudioClient3(IAudioClient audioClient, AudioEndpointInfo endpoint)
	{
		IntPtr intPtr = IntPtr.Zero;
		IntPtr ppv = IntPtr.Zero;
		try
		{
			intPtr = Marshal.GetIUnknownForObject(audioClient);
			Guid iid = CoreAudioInterop.AudioClient3Id;
			int num = Marshal.QueryInterface(intPtr, ref iid, out ppv);
			if (num < 0 || ppv == IntPtr.Zero)
			{
				endpoint.Diagnostics.Add($"IAudioClient3: HRESULT 0x{num:X8}.");
				return null;
			}
			return (IAudioClient3)Marshal.GetTypedObjectForIUnknown(ppv, typeof(IAudioClient3));
		}
		finally
		{
			if (ppv != IntPtr.Zero)
			{
				Marshal.Release(ppv);
			}
			if (intPtr != IntPtr.Zero)
			{
				Marshal.Release(intPtr);
			}
		}
	}

	private static void ConfigureAudioClient3(IAudioClient3 audioClient3, AudioEndpointInfo endpoint)
	{
		IntPtr intPtr = IntPtr.Zero;
		try
		{
			AudioClientProperties audioClientProperties = default(AudioClientProperties);
			audioClientProperties.Size = checked((uint)Marshal.SizeOf(typeof(AudioClientProperties)));
			audioClientProperties.IsOffload = false;
			audioClientProperties.Category = AudioStreamCategory.Other;
			audioClientProperties.Options = AudioClientStreamOptions.None;
			AudioClientProperties structure = audioClientProperties;
			intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(AudioClientProperties)));
			Marshal.StructureToPtr(structure, intPtr, fDeleteOld: false);
			int num = audioClient3.SetClientProperties(intPtr);
			if (num < 0)
			{
				endpoint.Diagnostics.Add($"IAudioClient2.SetClientProperties: HRESULT 0x{num:X8}.");
			}
		}
		finally
		{
			if (intPtr != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(intPtr);
			}
		}
	}

	private static void ReadEffects(IAudioClient audioClient, IntPtr mixFormatPointer, AudioEndpointInfo endpoint)
	{
		IAudioEffectsManager audioEffectsManager = null;
		IntPtr effects = IntPtr.Zero;
		try
		{
			if (audioClient.Initialize(AudioClientShareMode.Shared, 524288, 10000000L, 0L, mixFormatPointer, IntPtr.Zero) < 0)
			{
				return;
			}
			Guid interfaceId = CoreAudioInterop.AudioEffectsManagerId;
			if (audioClient.GetService(ref interfaceId, out var service) < 0 || service == null)
			{
				return;
			}
			audioEffectsManager = (IAudioEffectsManager)service;
			if (audioEffectsManager.GetAudioEffects(out effects, out var effectCount) >= 0)
			{
				int num = Marshal.SizeOf(typeof(AudioEffectNative));
				for (uint num2 = 0u; num2 < effectCount; num2++)
				{
					AudioEffectNative audioEffectNative = (AudioEffectNative)Marshal.PtrToStructure(IntPtr.Add(effects, checked((int)(num2 * num))), typeof(AudioEffectNative));
					endpoint.Effects.Add(new AudioEffectInfo
					{
						Id = audioEffectNative.Id,
						Name = AudioEffectNames.GetName(audioEffectNative.Id),
						CanSetState = audioEffectNative.CanSetState,
						Enabled = (audioEffectNative.State == AudioEffectState.On)
					});
				}
			}
		}
		catch (COMException ex)
		{
			Trace.TraceInformation(ex.Message);
		}
		catch (InvalidCastException ex2)
		{
			Trace.TraceInformation(ex2.Message);
		}
		finally
		{
			if (effects != IntPtr.Zero)
			{
				CoreAudioNativeMethods.CoTaskMemFree(effects);
			}
			CoreAudioInterop.Release(audioEffectsManager);
		}
	}

	private AudioOperationResult ApplyChangesCore(AudioEndpointChangeSet changes)
	{
		AudioOperationResult audioOperationResult = new AudioOperationResult();
		if (changes.IsEmpty)
		{
			return audioOperationResult;
		}
		if (string.IsNullOrWhiteSpace(changes.EndpointId))
		{
			audioOperationResult.Errors.Add("The Core Audio endpoint ID is missing.");
			return audioOperationResult;
		}
		if (changes.EndpointVisible.GetValueOrDefault())
		{
			ApplyCompatibilityOperation(audioOperationResult, "Enable endpoint", () => _policyConfig.SetEndpointVisibility(changes.EndpointId, visible: true));
		}
		IMMDevice device = null;
		try
		{
			int device2 = _enumerator.GetDevice(changes.EndpointId, out device);
			if (device2 < 0 || device == null)
			{
				audioOperationResult.Errors.Add(FormatError("Open endpoint", device2));
				return audioOperationResult;
			}
			if (changes.DeviceFormat != null)
			{
				ApplyFormat(device, changes.EndpointId, changes.DeviceFormat, audioOperationResult);
			}
			if (changes.SystemEffectsEnabled.HasValue)
			{
				ApplyCompatibilityOperation(audioOperationResult, "Set system effects", () => _policyConfig.SetSystemEffectsEnabled(changes.EndpointId, changes.SystemEffectsEnabled.Value));
			}
			if (changes.SetDefault || changes.SetCommunicationsDefault)
			{
				ApplyCompatibilityOperation(audioOperationResult, "Set console default", () => _policyConfig.SetDefaultEndpoint(changes.EndpointId, ERole.Console));
				ApplyCompatibilityOperation(audioOperationResult, "Set multimedia default", () => _policyConfig.SetDefaultEndpoint(changes.EndpointId, ERole.Multimedia));
				ApplyCompatibilityOperation(audioOperationResult, "Set communications default", () => _policyConfig.SetDefaultEndpoint(changes.EndpointId, ERole.Communications));
			}
			if (changes.DefaultRolesToSet.HasValue)
			{
				AudioDefaultRole value = changes.DefaultRolesToSet.Value;
				if ((value & AudioDefaultRole.Console) != 0)
				{
					ApplyCompatibilityOperation(audioOperationResult, "Restore console default", () => _policyConfig.SetDefaultEndpoint(changes.EndpointId, ERole.Console));
				}
				if ((value & AudioDefaultRole.Multimedia) != 0)
				{
					ApplyCompatibilityOperation(audioOperationResult, "Restore multimedia default", () => _policyConfig.SetDefaultEndpoint(changes.EndpointId, ERole.Multimedia));
				}
				if ((value & AudioDefaultRole.Communications) != 0)
				{
					ApplyCompatibilityOperation(audioOperationResult, "Restore communications default", () => _policyConfig.SetDefaultEndpoint(changes.EndpointId, ERole.Communications));
				}
			}
			if (changes.VolumeScalar.HasValue || changes.Muted.HasValue)
			{
				ApplyVolume(device, changes, audioOperationResult);
			}
			if (changes.EffectStates != null && changes.EffectStates.Count > 0)
			{
				audioOperationResult.Errors.Add("Individual audio effects are stream-scoped and cannot be restored as endpoint settings.");
			}
		}
		finally
		{
			CoreAudioInterop.Release(device);
		}
		if (changes.EndpointVisible == false)
		{
			ApplyCompatibilityOperation(audioOperationResult, "Disable endpoint", () => _policyConfig.SetEndpointVisibility(changes.EndpointId, visible: false));
		}
		VerifyCompatibilityChanges(changes, audioOperationResult);
		return audioOperationResult;
	}

	private void VerifyCompatibilityChanges(AudioEndpointChangeSet changes, AudioOperationResult result)
	{
		AudioDefaultRole audioDefaultRole = AudioDefaultRole.None;
		if (changes.SetDefault || changes.SetCommunicationsDefault)
		{
			audioDefaultRole |= AudioDefaultRole.Console | AudioDefaultRole.Multimedia | AudioDefaultRole.Communications;
		}
		if (changes.DefaultRolesToSet.HasValue)
		{
			audioDefaultRole |= changes.DefaultRolesToSet.Value;
		}
		if (audioDefaultRole != 0)
		{
			AudioDefaultRole value = AudioDefaultRole.None;
			for (int i = 0; i < 3; i++)
			{
				ReadDefaultEndpoints().TryGetValue(changes.EndpointId, out value);
				if ((value & audioDefaultRole) == audioDefaultRole)
				{
					break;
				}
				if (i < 2)
				{
					Thread.Sleep(50);
				}
			}
			if ((value & audioDefaultRole) != audioDefaultRole)
			{
				result.Errors.Add("Set default roles: read-back did not match the requested roles.");
			}
		}
		if (changes.DeviceFormat == null && !changes.SystemEffectsEnabled.HasValue && !changes.EndpointVisible.HasValue)
		{
			return;
		}
		AudioEndpointInfo audioEndpointInfo = null;
		for (int j = 0; j < 3; j++)
		{
			audioEndpointInfo = TryReadEndpoint(changes.EndpointId);
			bool num = changes.DeviceFormat == null || changes.DeviceFormat.Equals(audioEndpointInfo?.DeviceFormat);
			bool flag = !changes.SystemEffectsEnabled.HasValue || changes.SystemEffectsEnabled == audioEndpointInfo?.SystemEffectsEnabled;
			bool flag2 = !changes.EndpointVisible.HasValue || ((!changes.EndpointVisible.Value) ? (audioEndpointInfo != null && (audioEndpointInfo.State & AudioEndpointState.Disabled) != 0) : (audioEndpointInfo != null && (audioEndpointInfo.State & AudioEndpointState.Disabled) == 0));
			if (num && flag && flag2)
			{
				return;
			}
			if (j < 2)
			{
				Thread.Sleep(50);
			}
		}
		if (changes.DeviceFormat != null && !changes.DeviceFormat.Equals(audioEndpointInfo?.DeviceFormat))
		{
			result.Errors.Add("Set shared-mode format: read-back did not match the requested format.");
		}
		if (changes.SystemEffectsEnabled.HasValue && changes.SystemEffectsEnabled != audioEndpointInfo?.SystemEffectsEnabled)
		{
			result.Errors.Add("Set system effects: read-back did not match the requested value.");
		}
		if (!changes.EndpointVisible.HasValue)
		{
			return;
		}
		bool num2;
		if (!changes.EndpointVisible.Value)
		{
			if (audioEndpointInfo != null)
			{
				num2 = (audioEndpointInfo.State & AudioEndpointState.Disabled) != 0;
				goto IL_028a;
			}
		}
		else if (audioEndpointInfo != null)
		{
			num2 = (audioEndpointInfo.State & AudioEndpointState.Disabled) == 0;
			goto IL_028a;
		}
		goto IL_028c;
		IL_028a:
		if (num2)
		{
			return;
		}
		goto IL_028c;
		IL_028c:
		result.Errors.Add("Set endpoint visibility: read-back did not match the requested value.");
	}

	private AudioEndpointInfo TryReadEndpoint(string endpointId)
	{
		IMMDevice device = null;
		try
		{
			if (_enumerator.GetDevice(endpointId, out device) < 0 || device == null)
			{
				return null;
			}
			return ReadEndpoint(device, ReadDefaultEndpoints());
		}
		finally
		{
			CoreAudioInterop.Release(device);
		}
	}

	private void ApplyFormat(IMMDevice device, string endpointId, AudioFormatInfo requestedFormat, AudioOperationResult result)
	{
		IAudioClient audioClient = null;
		IntPtr formatPointer = IntPtr.Zero;
		try
		{
			Guid interfaceId = CoreAudioInterop.AudioClientId;
			CoreAudioInterop.ThrowIfFailed(device.Activate(ref interfaceId, ClsContext.All, IntPtr.Zero, out var instance), "Activate audio client failed.");
			audioClient = (IAudioClient)instance;
			if (AudioFormatCodec.CheckExclusiveFormatSupport(audioClient, requestedFormat, out formatPointer) != 0)
			{
				result.Errors.Add("Set shared-mode format: the endpoint did not confirm exact hardware format support.");
				return;
			}
			int num = _policyConfig.SetDeviceFormat(endpointId, formatPointer);
			if (num < 0)
			{
				result.Errors.Add(FormatError("Set shared-mode format", num));
			}
		}
		catch (Exception ex)
		{
			result.Errors.Add("Set shared-mode format: " + ex.Message);
		}
		finally
		{
			if (formatPointer != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(formatPointer);
			}
			CoreAudioInterop.Release(audioClient);
		}
	}

	private static void ApplyVolume(IMMDevice device, AudioEndpointChangeSet changes, AudioOperationResult result)
	{
		IAudioEndpointVolume audioEndpointVolume = null;
		try
		{
			Guid interfaceId = CoreAudioInterop.AudioEndpointVolumeId;
			CoreAudioInterop.ThrowIfFailed(device.Activate(ref interfaceId, ClsContext.All, IntPtr.Zero, out var instance), "Activate endpoint volume failed.");
			audioEndpointVolume = (IAudioEndpointVolume)instance;
			if (changes.VolumeScalar.HasValue)
			{
				float num = Math.Max(0f, Math.Min(1f, changes.VolumeScalar.Value));
				int num2 = audioEndpointVolume.SetMasterVolumeLevelScalar(num, IntPtr.Zero);
				float level;
				if (num2 < 0)
				{
					result.Errors.Add(FormatError("Set volume", num2));
				}
				else if (audioEndpointVolume.GetMasterVolumeLevelScalar(out level) < 0 || Math.Abs(level - num) > 0.01f)
				{
					result.Errors.Add("Set volume: read-back did not match the requested value.");
				}
			}
			if (changes.Muted.HasValue)
			{
				int num3 = audioEndpointVolume.SetMute(changes.Muted.Value, IntPtr.Zero);
				bool isMuted;
				if (num3 < 0)
				{
					result.Errors.Add(FormatError("Set mute", num3));
				}
				else if (audioEndpointVolume.GetMute(out isMuted) < 0 || isMuted != changes.Muted.Value)
				{
					result.Errors.Add("Set mute: read-back did not match the requested value.");
				}
			}
		}
		catch (Exception ex)
		{
			result.Errors.Add("Volume controls: " + ex.Message);
		}
		finally
		{
			CoreAudioInterop.Release(audioEndpointVolume);
		}
	}

	private IDictionary<string, AudioDefaultRole> ReadDefaultEndpoints()
	{
		Dictionary<string, AudioDefaultRole> dictionary = new Dictionary<string, AudioDefaultRole>(StringComparer.OrdinalIgnoreCase);
		EDataFlow[] array = new EDataFlow[2]
		{
			EDataFlow.Render,
			EDataFlow.Capture
		};
		foreach (EDataFlow flow in array)
		{
			AddDefaultEndpoint(dictionary, flow, ERole.Console, AudioDefaultRole.Console);
			AddDefaultEndpoint(dictionary, flow, ERole.Multimedia, AudioDefaultRole.Multimedia);
			AddDefaultEndpoint(dictionary, flow, ERole.Communications, AudioDefaultRole.Communications);
		}
		return dictionary;
	}

	private void AddDefaultEndpoint(IDictionary<string, AudioDefaultRole> defaults, EDataFlow flow, ERole role, AudioDefaultRole roleFlag)
	{
		IMMDevice endpoint = null;
		try
		{
			if (_enumerator.GetDefaultAudioEndpoint(flow, role, out endpoint) >= 0 && endpoint != null && endpoint.GetId(out var id) >= 0 && !string.IsNullOrWhiteSpace(id))
			{
				defaults.TryGetValue(id, out var value);
				defaults[id] = value | roleFlag;
			}
		}
		finally
		{
			CoreAudioInterop.Release(endpoint);
		}
	}

	private static string ReadString(IPropertyStore properties, PropertyKey key)
	{
		PropVariant value = default(PropVariant);
		try
		{
			if (properties.GetValue(ref key, out value) < 0 || value.VariantType != 31 || value.PointerValue == IntPtr.Zero)
			{
				return null;
			}
			return Marshal.PtrToStringUni(value.PointerValue);
		}
		finally
		{
			CoreAudioNativeMethods.PropVariantClear(ref value);
		}
	}

	private static Guid? ReadGuid(IPropertyStore properties, PropertyKey key)
	{
		PropVariant value = default(PropVariant);
		try
		{
			if (properties.GetValue(ref key, out value) < 0 || value.VariantType != 72 || value.PointerValue == IntPtr.Zero)
			{
				return null;
			}
			return (Guid)Marshal.PtrToStructure(value.PointerValue, typeof(Guid));
		}
		finally
		{
			CoreAudioNativeMethods.PropVariantClear(ref value);
		}
	}

	private static uint? ReadUInt32(IPropertyStore properties, PropertyKey key)
	{
		PropVariant value = default(PropVariant);
		try
		{
			if (properties.GetValue(ref key, out value) < 0)
			{
				return null;
			}
			if (value.VariantType == 19)
			{
				return value.UIntValue;
			}
			if (value.VariantType == 11)
			{
				return (value.BoolValue != 0) ? 1u : 0u;
			}
			return null;
		}
		finally
		{
			CoreAudioNativeMethods.PropVariantClear(ref value);
		}
	}

	private static bool? ReadBoolean(IPropertyStore properties, PropertyKey key)
	{
		uint? num = ReadUInt32(properties, key);
		if (!num.HasValue)
		{
			return null;
		}
		return num.Value != 0;
	}

	private static float? ReadSingle(IPropertyStore properties, PropertyKey key)
	{
		PropVariant value = default(PropVariant);
		try
		{
			if (properties.GetValue(ref key, out value) < 0 || value.VariantType != 4)
			{
				return null;
			}
			return value.FloatValue;
		}
		finally
		{
			CoreAudioNativeMethods.PropVariantClear(ref value);
		}
	}

	private static AudioFormatInfo ReadFormat(IPropertyStore properties, PropertyKey key)
	{
		PropVariant value = default(PropVariant);
		try
		{
			if (properties.GetValue(ref key, out value) < 0 || value.VariantType != 65 || value.BlobValue.Data == IntPtr.Zero || value.BlobValue.Size < Marshal.SizeOf(typeof(WaveFormatEx)))
			{
				return null;
			}
			return AudioFormatCodec.FromPointer(value.BlobValue.Data);
		}
		finally
		{
			CoreAudioNativeMethods.PropVariantClear(ref value);
		}
	}

	private static void ApplyCompatibilityOperation(AudioOperationResult result, string operation, Func<int> action)
	{
		int num = action();
		if (num < 0)
		{
			result.Errors.Add(FormatError(operation, num));
		}
	}

	private static string FormatError(string operation, int result)
	{
		return $"{operation}: HRESULT 0x{result:X8}.";
	}

	private void RaiseEndpointChanged(string endpointId, string reason, Guid? propertyFormatId, uint? propertyId)
	{
		try
		{
			if (!string.IsNullOrWhiteSpace(endpointId) && !string.Equals(reason, "DefaultChanged", StringComparison.Ordinal))
			{
				lock (_formatCacheLock)
				{
					_formatCache.Remove(endpointId);
				}
			}
			this.EndpointChanged?.Invoke(this, new AudioEndpointChangedEventArgs(endpointId, reason, propertyFormatId, propertyId));
		}
		catch (Exception ex)
		{
			Trace.TraceError(ex.ToString());
		}
	}

	private static string BuildFormatCacheSignature(params AudioFormatInfo[] formats)
	{
		return string.Join("|", formats.Select((AudioFormatInfo format) => format?.Key ?? string.Empty));
	}
}
