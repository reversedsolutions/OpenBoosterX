using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using BoosterX.Internal.Json;
using BoosterX.Modules.Common.Utils.UI;
using BoosterX.UI;
using Material.Icons;
using PIManagerX.Audio;

namespace BoosterX.Core;

internal sealed class FriendlyNameModel : ObservableViewModelBase
{
	private readonly AudioEndpointInfo _id;

	private readonly string _name;

	private readonly bool _hasEndpointVisibilityChange;

	private readonly float _amount;

	private readonly bool _isEnabled;

	private readonly bool _isEnabled2;

	private bool _isEnabled3;

	private bool _endpointEnabled;

	private float _volumePercent;

	private bool _muted;

	private bool _systemEffectsEnabled;

	private DisplayNameModel10 _selectedFormat;

	private DisplayNameModel6 _systemEffectsEnabled2;

	private DisplayNameModel2 _selectedEndpointMode;

	private bool _status;

	private bool _isEnabled4;

	private bool _isEnabled5;

	private int _count;

	private Action<FriendlyNameModel> _callback;

	private Action<FriendlyNameModel> _callback2;

	public string Id => _id.Id;

	public string FriendlyName => _id.FriendlyName;

	public ICommand MakeCurrentCommand { get; }

	public string DeviceDescription => _id.DeviceDescription;

	public string InterfaceFriendlyName => _id.InterfaceFriendlyName;

	public string InstanceId => _id.InstanceId;

	public string ContainerId
	{
		get
		{
			Guid? containerId = _id.ContainerId;
			string text;
			if (containerId.HasValue)
			{
				text = containerId.GetValueOrDefault().ToString("D");
				if (text != null)
				{
					goto IL_003c;
				}
			}
			text = LocalizationService.GetString("AudioUnavailable");
			goto IL_003c;
			IL_003c:
			return text;
		}
	}

	public string EndpointGuid
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(_id.EndpointGuid))
			{
				return _id.EndpointGuid;
			}
			return LocalizationService.GetString("AudioUnavailable");
		}
	}

	public string FormFactorText => LocalizationService.GetString(_id.FormFactor switch
	{
		AudioEndpointFormFactor.RemoteNetworkDevice => "AudioFormRemoteNetwork", 
		AudioEndpointFormFactor.Speakers => "AudioFormSpeakers", 
		AudioEndpointFormFactor.LineLevel => "AudioFormLineLevel", 
		AudioEndpointFormFactor.Headphones => "AudioFormHeadphones", 
		AudioEndpointFormFactor.Microphone => "AudioFormMicrophone", 
		AudioEndpointFormFactor.Headset => "AudioFormHeadset", 
		AudioEndpointFormFactor.Handset => "AudioFormHandset", 
		AudioEndpointFormFactor.UnknownDigitalPassthrough => "AudioFormDigitalPassthrough", 
		AudioEndpointFormFactor.Spdif => "AudioFormSpdif", 
		AudioEndpointFormFactor.DigitalAudioDisplayDevice => "AudioFormDisplayAudio", 
		_ => "AudioFormUnknown", 
	});

	public string PhysicalSpeakerMaskText
	{
		get
		{
			if (!_id.PhysicalSpeakerMask.HasValue)
			{
				return LocalizationService.GetString("AudioUnavailable");
			}
			return $"0x{_id.PhysicalSpeakerMask.Value:X8}";
		}
	}

	public string FullRangeSpeakerMaskText
	{
		get
		{
			if (!_id.FullRangeSpeakerMask.HasValue)
			{
				return LocalizationService.GetString("AudioUnavailable");
			}
			return $"0x{_id.FullRangeSpeakerMask.Value:X8}";
		}
	}

	public string JackSubTypeText
	{
		get
		{
			Guid? jackSubType = _id.JackSubType;
			string text;
			if (jackSubType.HasValue)
			{
				text = jackSubType.GetValueOrDefault().ToString("D");
				if (text != null)
				{
					goto IL_003c;
				}
			}
			text = LocalizationService.GetString("AudioUnavailable");
			goto IL_003c;
			IL_003c:
			return text;
		}
	}

	public string EventDrivenModeText
	{
		get
		{
			if (!SupportsEventDrivenMode)
			{
				return LocalizationService.GetString("AudioNotReported");
			}
			return LocalizationService.GetString("AudioSupported");
		}
	}

	public string DefaultVolumeText
	{
		get
		{
			if (!_id.DefaultVolumeDecibels.HasValue)
			{
				return LocalizationService.GetString("AudioUnavailable");
			}
			return $"{_id.DefaultVolumeDecibels.Value:0.##} dB";
		}
	}

	public AudioDataFlow Flow => _id.Flow;

	public MaterialIconKind Icon
	{
		get
		{
			if (Flow != 0)
			{
				return MaterialIconKind.Microphone;
			}
			return MaterialIconKind.VolumeHigh;
		}
	}

	public string FlowText
	{
		get
		{
			if (Flow != 0)
			{
				return LocalizationService.GetString("AudioInput");
			}
			return LocalizationService.GetString("AudioOutput");
		}
	}

	public string StateText
	{
		get
		{
			if ((_id.State & AudioEndpointState.Active) != 0)
			{
				return LocalizationService.GetString("AudioStateActive");
			}
			if ((_id.State & AudioEndpointState.Disabled) != 0)
			{
				return LocalizationService.GetString("AudioStateDisabled");
			}
			if ((_id.State & AudioEndpointState.Unplugged) != 0)
			{
				return LocalizationService.GetString("AudioStateUnplugged");
			}
			if ((_id.State & AudioEndpointState.NotPresent) != 0)
			{
				return LocalizationService.GetString("AudioStateNotPresent");
			}
			return _id.State.ToString();
		}
	}

	public string Status
	{
		get
		{
			if (!_status && !_isEnabled4)
			{
				if (HasEndpointVisibilityChange)
				{
					if (!EndpointEnabled)
					{
						return LocalizationService.GetString("willbedisabled");
					}
					return LocalizationService.GetString("willbeenabled");
				}
				if (_isEnabled5)
				{
					return LocalizationService.GetString("willbeenabled");
				}
				if (HasFormatOrEffectsChange)
				{
					return LocalizationService.GetString("willbechanged");
				}
				if (IsRegularDefault)
				{
					return LocalizationService.GetString("AudioStateActive");
				}
				if (!_hasEndpointVisibilityChange)
				{
					return LocalizationService.GetString("AudioEndpointModeDisabled");
				}
				return LocalizationService.GetString("AudioEndpointModeEnabled");
			}
			return LocalizationService.GetString("AudioWillBeCurrent");
		}
	}

	public SolidColorBrush StatusForeground
	{
		get
		{
			if (!EndpointEnabled)
			{
				return VisualUtils.redColor;
			}
			return VisualUtils.mainColor;
		}
	}

	public bool HasEndpointVisibilityChange
	{
		get
		{
			if (CanChangeVisibility)
			{
				return EndpointEnabled != _hasEndpointVisibilityChange;
			}
			return false;
		}
	}

	public bool HasFormatOrEffectsChange
	{
		get
		{
			if ((_id.SystemEffectsEnabled.HasValue && SystemEffectsEnabled != _isEnabled2) || (SelectedFormat != null && !SelectedFormat.GetAudioFormatInfo().Equals(_id.DeviceFormat)))
			{
				return true;
			}
			return Effects.Any((CanSetStateModel canSetStateMod9) => canSetStateMod9.CanSetState && canSetStateMod9.IsEnabled != canSetStateMod9.GetFlag());
		}
	}

	public bool IsPermanentlyHidden
	{
		get
		{
			if ((_id.State & (AudioEndpointState.NotPresent | AudioEndpointState.Unplugged)) == 0)
			{
				return (_id.State & (AudioEndpointState.Active | AudioEndpointState.Disabled)) == 0;
			}
			return true;
		}
	}

	public bool IsDisabledForFilter => !_hasEndpointVisibilityChange;

	public Style ActivityCheckBoxStyle => LocalizationService.GetStyle(StoredIsReversedHelper.FormatText(enabled: true, ActivityState));

	public bool IsRegularDefault => (_id.DefaultRoles & (AudioDefaultRole.Console | AudioDefaultRole.Multimedia)) != 0;

	public bool IsCurrentSelection
	{
		get
		{
			if (EndpointEnabled)
			{
				if (!_status && !_isEnabled4)
				{
					if (IsRegularDefault)
					{
						return !_isEnabled5;
					}
					return false;
				}
				return true;
			}
			return false;
		}
	}

	public bool CanMakeCurrent
	{
		get
		{
			if (!IsCurrentSelection && CanChangeVisibility && _id.Capabilities.CanSetDefault)
			{
				return _id.Capabilities.CanSetCommunicationsDefault;
			}
			return false;
		}
	}

	public Visibility MakeCurrentVisibility
	{
		get
		{
			if (!CanMakeCurrent)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public string DefaultRolesText
	{
		get
		{
			AudioDefaultRole audioDefaultRole = _id.DefaultRoles;
			if (_isEnabled5)
			{
				audioDefaultRole = AudioDefaultRole.None;
			}
			if (_status || _isEnabled4)
			{
				audioDefaultRole |= AudioDefaultRole.Console | AudioDefaultRole.Multimedia | AudioDefaultRole.Communications;
			}
			List<string> list = new List<string>();
			if ((audioDefaultRole & AudioDefaultRole.Console) != 0)
			{
				list.Add(LocalizationService.GetString("AudioRoleConsole"));
			}
			if ((audioDefaultRole & AudioDefaultRole.Multimedia) != 0)
			{
				list.Add(LocalizationService.GetString("AudioRoleMultimedia"));
			}
			if ((audioDefaultRole & AudioDefaultRole.Communications) != 0)
			{
				list.Add(LocalizationService.GetString("AudioRoleCommunications"));
			}
			if (list.Count <= 0)
			{
				return LocalizationService.GetString("AudioRoleNone");
			}
			return string.Join(", ", list);
		}
	}

	public string DefaultRolesDisplayText => LocalizationService.GetString("AudioDefaultRoles") + ": " + DefaultRolesText;

	public string DeviceFormatText => FormatText(_id.DeviceFormat);

	public string OemFormatText => FormatText(_id.OemFormat);

	public string MixFormatText => FormatText(_id.MixFormat);

	public string CurrentEngineFormatText => FormatText(_id.CurrentEnginePeriod?.Format);

	public string CurrentEnginePeriodText => FormatTextUInt32(_id.CurrentEnginePeriod?.PeriodFrames, _id.CurrentEnginePeriod?.Format?.SampleRate);

	public string CurrentEngineWakeupsText => FormatText2(_id.CurrentEnginePeriod?.PeriodFrames, _id.CurrentEnginePeriod?.Format?.SampleRate);

	public string SelectedDefaultPeriodText => FormatTextUInt32(SelectedFormat?.GetAudioFormatInfo().EnginePeriod?.DefaultFrames, SelectedFormat?.GetAudioFormatInfo().SampleRate);

	public string SelectedMinimumPeriodText => FormatTextUInt32(SelectedFormat?.GetAudioFormatInfo().EnginePeriod?.MinimumFrames, SelectedFormat?.GetAudioFormatInfo().SampleRate);

	public string PeriodPreviewText
	{
		get
		{
			double? num = ResolveDouble(_id.CurrentEnginePeriod?.PeriodFrames, _id.CurrentEnginePeriod?.Format?.SampleRate);
			double? num2 = ResolveDouble(SelectedFormat?.GetAudioFormatInfo().EnginePeriod?.DefaultFrames, SelectedFormat?.GetAudioFormatInfo().SampleRate);
			if (num.HasValue && num2.HasValue)
			{
				return string.Format(CultureInfo.CurrentCulture, LocalizationService.GetString("AudioPeriodPreview"), num.Value, num2.Value);
			}
			return LocalizationService.GetString("AudioPeriodPreviewUnavailable");
		}
	}

	public string VolumeRangeText
	{
		get
		{
			if (!_id.MinimumVolumeDecibels.HasValue)
			{
				return LocalizationService.GetString("AudioUnavailable");
			}
			return $"{_id.MinimumVolumeDecibels:0.##} ... {_id.MaximumVolumeDecibels:0.##} dB, {_id.VolumeIncrementDecibels:0.##} dB";
		}
	}

	public string VolumeChannelsText
	{
		get
		{
			uint? volumeChannelCount = _id.VolumeChannelCount;
			string text;
			if (volumeChannelCount.HasValue)
			{
				text = volumeChannelCount.GetValueOrDefault().ToString();
				if (text != null)
				{
					goto IL_0036;
				}
			}
			text = LocalizationService.GetString("AudioUnavailable");
			goto IL_0036;
			IL_0036:
			return text;
		}
	}

	public string HardwareSupportText
	{
		get
		{
			if (!_id.VolumeHardwareSupport.HasValue)
			{
				return LocalizationService.GetString("AudioUnavailable");
			}
			return $"0x{_id.VolumeHardwareSupport.Value:X8}";
		}
	}

	public string DiagnosticsText => string.Join(Environment.NewLine, _id.Diagnostics);

	public bool HasDiagnostics => _id.Diagnostics.Count > 0;

	public bool SupportsEventDrivenMode => _id.Capabilities.SupportsEventDrivenMode;

	public bool CanChangeVolume => _id.Capabilities.CanChangeVolume;

	public bool CanMute => _id.Capabilities.CanMute;

	public bool CanChangeVisibility
	{
		get
		{
			if (_id.Capabilities.CanChangeVisibility)
			{
				if ((_id.State & AudioEndpointState.Active) == 0)
				{
					return (_id.State & AudioEndpointState.Disabled) != 0;
				}
				return true;
			}
			return false;
		}
	}

	public bool CanChangeFormat => _id.Capabilities.CanChangeFormat;

	public bool CanBrowseFormats => Formats.Count > 0;

	public Visibility FormatSelectionHintVisibility => ResolveVisibility(!CanChangeFormat);

	public string FormatSelectionHint => LocalizationService.GetString(CanBrowseFormats ? "AudioFormatSelectionUnavailable" : "AudioFormatListUnavailable");

	public bool CanChangeSystemEffects => _id.Capabilities.CanChangeSystemEffects;

	public bool CanSetDefault
	{
		get
		{
			if (_id.Capabilities.CanSetDefault && EndpointEnabled)
			{
				if ((_id.State & AudioEndpointState.Active) == 0)
				{
					return (_id.State & AudioEndpointState.Disabled) != 0;
				}
				return true;
			}
			return false;
		}
	}

	public bool CanSetCommunicationsDefault
	{
		get
		{
			if (_id.Capabilities.CanSetCommunicationsDefault && EndpointEnabled)
			{
				if ((_id.State & AudioEndpointState.Active) == 0)
				{
					return (_id.State & AudioEndpointState.Disabled) != 0;
				}
				return true;
			}
			return false;
		}
	}

	public Visibility EffectsVisibility
	{
		get
		{
			if (Effects.Count <= 0)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility EffectsSelectorVisibility
	{
		get
		{
			if (!_id.SystemEffectsEnabled.HasValue)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility DiagnosticsVisibility
	{
		get
		{
			if (!HasDiagnostics)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility DeviceDescriptionVisibility => ResolveVisibility(!string.IsNullOrWhiteSpace(_id.DeviceDescription));

	public Visibility DeviceFormatVisibility => ResolveVisibility(_id.DeviceFormat != null);

	public Visibility FormFactorVisibility => ResolveVisibility(_id.FormFactor.HasValue && _id.FormFactor.Value != AudioEndpointFormFactor.Unknown);

	public Visibility InterfaceNameVisibility => ResolveVisibility(!string.IsNullOrWhiteSpace(_id.InterfaceFriendlyName));

	public Visibility InstanceIdVisibility => ResolveVisibility(!string.IsNullOrWhiteSpace(_id.InstanceId));

	public Visibility ContainerIdVisibility => ResolveVisibility(_id.ContainerId.HasValue);

	public Visibility EndpointGuidVisibility => ResolveVisibility(!string.IsNullOrWhiteSpace(_id.EndpointGuid));

	public Visibility MixFormatVisibility => ResolveVisibility(_id.MixFormat != null);

	public Visibility PhysicalSpeakerMaskVisibility => ResolveVisibility(_id.PhysicalSpeakerMask.HasValue);

	public Visibility FullRangeSpeakerMaskVisibility => ResolveVisibility(_id.FullRangeSpeakerMask.HasValue);

	public Visibility JackSubTypeVisibility => ResolveVisibility(_id.JackSubType.HasValue);

	public Visibility EventDrivenModeVisibility => ResolveVisibility(SupportsEventDrivenMode);

	public Visibility OemFormatVisibility => ResolveVisibility(_id.OemFormat != null);

	public Visibility CurrentEngineFormatVisibility => ResolveVisibility(_id.CurrentEnginePeriod?.Format != null);

	public Visibility CurrentEnginePeriodVisibility
	{
		get
		{
			AudioCurrentEnginePeriodInfo currentEnginePeriod = _id.CurrentEnginePeriod;
			int enabled;
			if (currentEnginePeriod != null && currentEnginePeriod.PeriodFrames != 0)
			{
				AudioFormatInfo format = _id.CurrentEnginePeriod.Format;
				enabled = ((format != null && format.SampleRate > 0) ? 1 : 0);
			}
			else
			{
				enabled = 0;
			}
			return ResolveVisibility((byte)enabled != 0);
		}
	}

	public Visibility SelectedDefaultPeriodVisibility
	{
		get
		{
			DisplayNameModel10 selectedFormat = SelectedFormat;
			int enabled;
			if (selectedFormat == null)
			{
				enabled = 0;
			}
			else
			{
				uint? num = selectedFormat.GetAudioFormatInfo().EnginePeriod?.DefaultFrames;
				enabled = (((num.GetValueOrDefault() != 0) & num.HasValue) ? 1 : 0);
			}
			return ResolveVisibility((byte)enabled != 0);
		}
	}

	public Visibility SelectedMinimumPeriodVisibility
	{
		get
		{
			DisplayNameModel10 selectedFormat = SelectedFormat;
			int enabled;
			if (selectedFormat == null)
			{
				enabled = 0;
			}
			else
			{
				uint? num = selectedFormat.GetAudioFormatInfo().EnginePeriod?.MinimumFrames;
				enabled = (((num.GetValueOrDefault() != 0) & num.HasValue) ? 1 : 0);
			}
			return ResolveVisibility((byte)enabled != 0);
		}
	}

	public Visibility PeriodPreviewVisibility => ResolveVisibility(CurrentEnginePeriodVisibility == Visibility.Visible && SelectedDefaultPeriodVisibility == Visibility.Visible);

	public Visibility EngineDiagnosticsVisibility => ResolveVisibility(_id.OemFormat != null || _id.CurrentEnginePeriod?.Format != null || SelectedFormat?.GetAudioFormatInfo().EnginePeriod != null);

	public ObservableCollection<DisplayNameModel10> Formats { get; } = new ObservableCollection<DisplayNameModel10>();


	public ObservableCollection<CanSetStateModel> Effects { get; } = new ObservableCollection<CanSetStateModel>();


	public ObservableCollection<DisplayNameModel6> EffectsOptions { get; } = new ObservableCollection<DisplayNameModel6>();


	public ObservableCollection<DisplayNameModel2> EndpointModes { get; } = new ObservableCollection<DisplayNameModel2>();


	public bool CanChangeEndpointMode
	{
		get
		{
			if (!CanChangeVisibility)
			{
				if (_id.Capabilities.CanSetDefault)
				{
					return _id.Capabilities.CanSetCommunicationsDefault;
				}
				return false;
			}
			return true;
		}
	}

	public DisplayNameModel2 SelectedEndpointMode
	{
		get
		{
			return _selectedEndpointMode;
		}
		set
		{
			if (value == null || _selectedEndpointMode == value)
			{
				return;
			}
			if (!IsValidDisplayNameKind(value.GetDisplayNameKind()))
			{
				OnPropertyChanged("SelectedEndpointMode");
				return;
			}
			if (value.GetDisplayNameKind() == (DisplayNameKind)1)
			{
				DisplayNameModel2 selectedEndpointMode = _selectedEndpointMode;
				if (selectedEndpointMode != null && selectedEndpointMode.GetDisplayNameKind() == (DisplayNameKind)0)
				{
					OnPropertyChanged("SelectedEndpointMode");
					return;
				}
			}
			ApplyDisplayNameKind(value.GetDisplayNameKind(), flag: true, flag2: false);
		}
	}

	public bool EndpointEnabled
	{
		get
		{
			return _endpointEnabled;
		}
		set
		{
			SetProperty(ref _endpointEnabled, value, "EndpointEnabled", RunAction7, new string[11]
			{
				"ActivityState", "IsDisabledForFilter", "HasEndpointVisibilityChange", "Status", "StatusForeground", "CanSetDefault", "CanSetCommunicationsDefault", "CanChangeEndpointMode", "IsCurrentSelection", "CanMakeCurrent",
				"MakeCurrentVisibility"
			});
		}
	}

	public bool? ActivityState
	{
		get
		{
			if (!CanChangeVisibility)
			{
				return null;
			}
			return EndpointEnabled;
		}
		set
		{
			if (CanChangeVisibility && value.HasValue)
			{
				ApplyDisplayNameKind(value.Value ? ((DisplayNameKind)1) : ((DisplayNameKind)2), flag: false, flag2: false);
			}
		}
	}

	public float VolumePercent
	{
		get
		{
			return _volumePercent;
		}
		set
		{
			SetProperty(ref _volumePercent, Math.Max(0f, Math.Min(100f, value)), "VolumePercent", RunAction6, new string[1] { "VolumePercentText" });
		}
	}

	public string VolumePercentText => $"{VolumePercent:0}%";

	public bool Muted
	{
		get
		{
			return _muted;
		}
		set
		{
			SetProperty(ref _muted, value, "Muted", RunAction6, Array.Empty<string>());
		}
	}

	public bool SystemEffectsEnabled
	{
		get
		{
			return _systemEffectsEnabled;
		}
		set
		{
			if (SetProperty(ref _systemEffectsEnabled, value, "SystemEffectsEnabled", RunAction6, Array.Empty<string>()))
			{
				DisplayNameModel6 displayNameModel = EffectsOptions.FirstOrDefault((DisplayNameModel6 displayNameMod4) => displayNameMod4.GetFlag() == value);
				if (_systemEffectsEnabled2 != displayNameModel)
				{
					_systemEffectsEnabled2 = displayNameModel;
					OnPropertyChanged("SelectedEffectsOption");
				}
			}
		}
	}

	public DisplayNameModel6 SelectedEffectsOption
	{
		get
		{
			return _systemEffectsEnabled2;
		}
		set
		{
			if (SetProperty(ref _systemEffectsEnabled2, value, "SelectedEffectsOption", null, Array.Empty<string>()) && value != null)
			{
				SystemEffectsEnabled = value.GetFlag();
			}
		}
	}

	public DisplayNameModel10 SelectedFormat
	{
		get
		{
			return _selectedFormat;
		}
		set
		{
			if (value != null && (_isEnabled3 || (CanChangeFormat && Formats.Contains(value))))
			{
				SetProperty(ref _selectedFormat, value, "SelectedFormat", RunAction6, new string[7] { "SelectedDefaultPeriodText", "SelectedMinimumPeriodText", "PeriodPreviewText", "SelectedDefaultPeriodVisibility", "SelectedMinimumPeriodVisibility", "PeriodPreviewVisibility", "EngineDiagnosticsVisibility" });
			}
		}
	}

	internal FriendlyNameModel(AudioEndpointInfo audioEndpointInfo)
	{
		FriendlyNameModel friendlyNameModel = this;
		_id = audioEndpointInfo ?? throw new ArgumentNullException("audioEndpointInfo");
		MakeCurrentCommand = new RelayCommand(delegate
		{
			friendlyNameModel.ApplyDisplayNameKind((DisplayNameKind)0, flag: true, flag2: false);
		}, (object value19) => friendlyNameModel.CanMakeCurrent);
		_name = JsonConvert.FormatText13(audioEndpointInfo, (JsonSerializerResult3)0);
		_hasEndpointVisibilityChange = (audioEndpointInfo.State & AudioEndpointState.Disabled) == 0;
		_endpointEnabled = _hasEndpointVisibilityChange;
		_amount = audioEndpointInfo.VolumeScalar.GetValueOrDefault() * 100f;
		_volumePercent = _amount;
		_isEnabled = audioEndpointInfo.Muted.GetValueOrDefault();
		_muted = _isEnabled;
		_isEnabled2 = audioEndpointInfo.SystemEffectsEnabled.GetValueOrDefault();
		_systemEffectsEnabled = _isEnabled2;
		EffectsOptions.Add(new DisplayNameModel6(enabled: true, LocalizationService.GetString("enabled")));
		EffectsOptions.Add(new DisplayNameModel6(enabled: false, LocalizationService.GetString("disabled")));
		EndpointModes.Add(new DisplayNameModel2((DisplayNameKind)0, LocalizationService.GetString("AudioEndpointModeCurrent")));
		EndpointModes.Add(new DisplayNameModel2((DisplayNameKind)1, LocalizationService.GetString("AudioEndpointModeEnabled")));
		EndpointModes.Add(new DisplayNameModel2((DisplayNameKind)2, LocalizationService.GetString("AudioEndpointModeDisabled")));
		_selectedEndpointMode = CreateDisplayNameModel2(GetDisplayNameKind());
		if (audioEndpointInfo.SystemEffectsEnabled.HasValue)
		{
			_systemEffectsEnabled2 = EffectsOptions.First((DisplayNameModel6 displayNameMod20) => displayNameMod20.GetFlag() == audioEndpointInfo.SystemEffectsEnabled.Value);
		}
		foreach (AudioFormatInfo item in audioEndpointInfo.SupportedFormats.Where((AudioFormatInfo audioFormatInf21) => audioFormatInf21.ExclusiveModeSupported || audioFormatInf21.Equals(audioEndpointInfo.DeviceFormat)))
		{
			Formats.Add(new DisplayNameModel10(item));
		}
		_selectedFormat = Formats.FirstOrDefault((DisplayNameModel10 displayNameMod22) => displayNameMod22.GetAudioFormatInfo().Equals(audioEndpointInfo.DeviceFormat));
		if (_selectedFormat == null && audioEndpointInfo.DeviceFormat != null)
		{
			_selectedFormat = new DisplayNameModel10(audioEndpointInfo.DeviceFormat);
			Formats.Add(_selectedFormat);
		}
		foreach (AudioEffectInfo effect in audioEndpointInfo.Effects)
		{
			Effects.Add(new CanSetStateModel(effect.Id, effect.Name, effect.CanSetState, effect.Enabled, RunAction6));
		}
		AddEntry();
	}

	internal bool Matches(AudioEndpointInfo audioEndpointInfo)
	{
		if (audioEndpointInfo != null)
		{
			return string.Equals(_name, JsonConvert.FormatText13(audioEndpointInfo, (JsonSerializerResult3)0), StringComparison.Ordinal);
		}
		return false;
	}

	internal void Subscribe(Action<FriendlyNameModel> callback)
	{
		Action<FriendlyNameModel> action = _callback;
		Action<FriendlyNameModel> action2;
		do
		{
			action2 = action;
			Action<FriendlyNameModel> value = (Action<FriendlyNameModel>)Delegate.Combine(action2, callback);
			action = Interlocked.CompareExchange(ref _callback, value, action2);
		}
		while ((object)action != action2);
	}

	internal void Unsubscribe(Action<FriendlyNameModel> callback)
	{
		Action<FriendlyNameModel> action = _callback;
		Action<FriendlyNameModel> action2;
		do
		{
			action2 = action;
			Action<FriendlyNameModel> value = (Action<FriendlyNameModel>)Delegate.Remove(action2, callback);
			action = Interlocked.CompareExchange(ref _callback, value, action2);
		}
		while ((object)action != action2);
	}

	internal void SubscribeFriendlyNameModel(Action<FriendlyNameModel> callback)
	{
		Action<FriendlyNameModel> action = _callback2;
		Action<FriendlyNameModel> action2;
		do
		{
			action2 = action;
			Action<FriendlyNameModel> value = (Action<FriendlyNameModel>)Delegate.Combine(action2, callback);
			action = Interlocked.CompareExchange(ref _callback2, value, action2);
		}
		while ((object)action != action2);
	}

	internal void UnsubscribeFriendlyNameModel(Action<FriendlyNameModel> callback)
	{
		Action<FriendlyNameModel> action = _callback2;
		Action<FriendlyNameModel> action2;
		do
		{
			action2 = action;
			Action<FriendlyNameModel> value = (Action<FriendlyNameModel>)Delegate.Remove(action2, callback);
			action = Interlocked.CompareExchange(ref _callback2, value, action2);
		}
		while ((object)action != action2);
	}

	internal void CleanupResources()
	{
		_isEnabled3 = true;
		try
		{
			EndpointEnabled = _hasEndpointVisibilityChange;
			if (_id.SystemEffectsEnabled.HasValue)
			{
				SystemEffectsEnabled = _isEnabled2;
			}
			SelectedFormat = Formats.FirstOrDefault(MatchesDisplayNameModel10);
			_status = false;
			_isEnabled4 = false;
			_isEnabled5 = false;
			_selectedEndpointMode = CreateDisplayNameModel2(GetDisplayNameKind());
			OnPropertyChanged("SelectedEndpointMode");
			foreach (CanSetStateModel effect in Effects)
			{
				effect.RunActionBoolean(effect.GetFlag());
			}
		}
		finally
		{
			_isEnabled3 = false;
			RunActionString(new string[10] { "DefaultRolesText", "DefaultRolesDisplayText", "SelectedEndpointMode", "IsDisabledForFilter", "HasEndpointVisibilityChange", "Status", "StatusForeground", "IsCurrentSelection", "CanMakeCurrent", "MakeCurrentVisibility" });
		}
		_callback2?.Invoke(this);
		RunAction6();
	}

	internal void RunAction2()
	{
		CleanupResources();
	}

	internal bool Validate2()
	{
		if (!_status)
		{
			return _isEnabled4;
		}
		return true;
	}

	internal void RunAction3()
	{
		DisplayNameModel2 selectedEndpointMode = _selectedEndpointMode;
		if (selectedEndpointMode != null && selectedEndpointMode.GetDisplayNameKind() == (DisplayNameKind)0)
		{
			_isEnabled5 = IsRegularDefault;
			ApplyDisplayNameKind((DisplayNameKind)1, flag: false, flag2: true);
		}
	}

	internal void RunAction4()
	{
		if (_isEnabled5)
		{
			_isEnabled5 = false;
			if (IsRegularDefault && EndpointEnabled)
			{
				_selectedEndpointMode = CreateDisplayNameModel2((DisplayNameKind)0);
			}
			RunActionString(new string[8] { "SelectedEndpointMode", "DefaultRolesText", "DefaultRolesDisplayText", "Status", "StatusForeground", "IsCurrentSelection", "CanMakeCurrent", "MakeCurrentVisibility" });
		}
	}

	internal void RunAction5()
	{
		if (CanChangeFormat && Formats.Count != 0)
		{
			SetSelectedFormat((SystemManagerOption)0);
		}
	}

	internal void SetSystemEffectsEnabled()
	{
		if (CanChangeFormat && Formats.Count != 0)
		{
			SetSelectedFormat((SystemManagerOption)1);
			if (CanChangeSystemEffects)
			{
				SystemEffectsEnabled = false;
			}
		}
	}

	private void AddEntry()
	{
		object obj = TweakQueueManager.GetInstance().Compute5<AudioService>(Id);
		AudioEndpointChangeSet audioEndpointChangeSet = obj as AudioEndpointChangeSet;
		if (audioEndpointChangeSet == null)
		{
			return;
		}
		_isEnabled3 = true;
		try
		{
			if (audioEndpointChangeSet.EndpointVisible.HasValue)
			{
				EndpointEnabled = audioEndpointChangeSet.EndpointVisible.Value;
			}
			if (audioEndpointChangeSet.VolumeScalar.HasValue)
			{
				VolumePercent = audioEndpointChangeSet.VolumeScalar.Value * 100f;
			}
			if (audioEndpointChangeSet.Muted.HasValue)
			{
				Muted = audioEndpointChangeSet.Muted.Value;
			}
			if (audioEndpointChangeSet.SystemEffectsEnabled.HasValue)
			{
				SystemEffectsEnabled = audioEndpointChangeSet.SystemEffectsEnabled.Value;
			}
			if (audioEndpointChangeSet.DeviceFormat != null)
			{
				DisplayNameModel10 displayNameModel = Formats.FirstOrDefault((DisplayNameModel10 displayNameMod24) => displayNameMod24.GetAudioFormatInfo().Equals(audioEndpointChangeSet.DeviceFormat));
				if (displayNameModel == null)
				{
					displayNameModel = new DisplayNameModel10(audioEndpointChangeSet.DeviceFormat);
					Formats.Add(displayNameModel);
				}
				SelectedFormat = displayNameModel;
			}
			bool flag = (_isEnabled4 = (_status = audioEndpointChangeSet.SetDefault || audioEndpointChangeSet.SetCommunicationsDefault));
			_isEnabled5 = false;
			DisplayNameKind displayNameKind = ((audioEndpointChangeSet.EndpointVisible == false) ? ((DisplayNameKind)2) : ((!flag) ? GetDisplayNameKind() : ((DisplayNameKind)0)));
			_selectedEndpointMode = CreateDisplayNameModel2(displayNameKind);
			if (audioEndpointChangeSet.EffectStates == null)
			{
				return;
			}
			foreach (CanSetStateModel effect in Effects)
			{
				if (audioEndpointChangeSet.EffectStates.TryGetValue(effect.GetGuid(), out var value))
				{
					effect.RunActionBoolean(value);
				}
			}
		}
		finally
		{
			_isEnabled3 = false;
			OnPropertyChanged("DefaultRolesText");
			OnPropertyChanged("DefaultRolesDisplayText");
			OnPropertyChanged("SelectedEndpointMode");
			OnPropertyChanged("Status");
			OnPropertyChanged("StatusForeground");
		}
	}

	private void RunAction6()
	{
		if (_isEnabled3)
		{
			return;
		}
		OnPropertyChanged("Status");
		OnPropertyChanged("HasFormatOrEffectsChange");
		AudioEndpointChangeSet audioEndpointChangeSet = new AudioEndpointChangeSet
		{
			EndpointId = Id,
			EndpointVisible = ((EndpointEnabled != _hasEndpointVisibilityChange) ? new bool?(EndpointEnabled) : null),
			VolumeScalar = ((Math.Abs(VolumePercent - _amount) > 0.05f) ? new float?(VolumePercent / 100f) : null),
			Muted = ((Muted != _isEnabled) ? new bool?(Muted) : null),
			SystemEffectsEnabled = ((_id.SystemEffectsEnabled.HasValue && SystemEffectsEnabled != _isEnabled2) ? new bool?(SystemEffectsEnabled) : null),
			DeviceFormat = ((SelectedFormat != null && !SelectedFormat.GetAudioFormatInfo().Equals(_id.DeviceFormat)) ? SelectedFormat.GetAudioFormatInfo().Clone() : null),
			SetDefault = _status,
			SetCommunicationsDefault = _isEnabled4,
			EffectStates = Effects.Where((CanSetStateModel canSetStateMod10) => canSetStateMod10.CanSetState && canSetStateMod10.IsEnabled != canSetStateMod10.GetFlag()).ToDictionary((CanSetStateModel canSetStateMod11) => canSetStateMod11.GetGuid(), (CanSetStateModel canSetStateMod12) => canSetStateMod12.IsEnabled)
		};
		if (audioEndpointChangeSet.IsEmpty)
		{
			Interlocked.Increment(ref _count);
			TweakQueueManager.GetInstance().ValidateString<AudioService>(Id);
			return;
		}
		TweakQueueManager.GetInstance().ComputeString(Id, () => new AudioService(), audioEndpointChangeSet, flag3: false, flag4: true);
		if (AppSettings.Stored.GetInstantTweaksApply().GetValueOrDefault() && LicenseStateStore.IsProActive())
		{
			int count = Interlocked.Increment(ref _count);
			ApplyAudioEndpointChangeSetAsync(audioEndpointChangeSet.Clone(), count).ApplyTask(flag: false);
		}
	}

	private async Task ApplyAudioEndpointChangeSetAsync(AudioEndpointChangeSet audioEndpointChangeSet, int count)
	{
		if ((await AudioService3.GetInstance().ResolveAudioOperationResultAsync(audioEndpointChangeSet)).Succeeded && count == Volatile.Read(ref _count))
		{
			TweakQueueManager.GetInstance().ValidateString<AudioService>(Id);
		}
	}

	private bool IsValidDisplayNameKind(DisplayNameKind displayNameKind)
	{
		return displayNameKind switch
		{
			(DisplayNameKind)0 => _id.Capabilities.CanSetDefault && _id.Capabilities.CanSetCommunicationsDefault && CanChangeVisibility, 
			(DisplayNameKind)1 => EndpointEnabled || CanChangeVisibility, 
			(DisplayNameKind)2 => CanChangeVisibility, 
			_ => false, 
		};
	}

	private void ApplyDisplayNameKind(DisplayNameKind displayNameKind, bool flag, bool flag2)
	{
		if (displayNameKind == (DisplayNameKind)1 && EndpointEnabled && IsRegularDefault && !_status && !_isEnabled4 && !flag2)
		{
			OnPropertyChanged("SelectedEndpointMode");
			return;
		}
		bool isEnabled = _isEnabled3;
		_isEnabled3 = true;
		try
		{
			EndpointEnabled = displayNameKind != (DisplayNameKind)2;
			if (_isEnabled4 = (_status = displayNameKind == (DisplayNameKind)0))
			{
				_isEnabled5 = false;
			}
			else if (displayNameKind == (DisplayNameKind)2 && IsRegularDefault)
			{
				_isEnabled5 = true;
			}
			else if (displayNameKind == (DisplayNameKind)1 && !flag2)
			{
				_isEnabled5 = false;
			}
			_selectedEndpointMode = CreateDisplayNameModel2(displayNameKind);
			RunActionString(new string[8] { "SelectedEndpointMode", "DefaultRolesText", "DefaultRolesDisplayText", "Status", "StatusForeground", "IsCurrentSelection", "CanMakeCurrent", "MakeCurrentVisibility" });
		}
		finally
		{
			_isEnabled3 = isEnabled;
		}
		_callback2?.Invoke(this);
		if (displayNameKind == (DisplayNameKind)0 && flag)
		{
			_callback?.Invoke(this);
		}
		if (!isEnabled)
		{
			RunAction6();
		}
	}

	private DisplayNameKind GetDisplayNameKind()
	{
		if ((_id.State & AudioEndpointState.Disabled) != 0)
		{
			return (DisplayNameKind)2;
		}
		if (!IsRegularDefault)
		{
			return (DisplayNameKind)1;
		}
		return (DisplayNameKind)0;
	}

	private DisplayNameModel2 CreateDisplayNameModel2(DisplayNameKind displayNameKind)
	{
		return EndpointModes.First((DisplayNameModel2 displayNameMod6) => displayNameMod6.GetDisplayNameKind() == displayNameKind);
	}

	private static Visibility ResolveVisibility(bool enabled)
	{
		if (!enabled)
		{
			return Visibility.Collapsed;
		}
		return Visibility.Visible;
	}

	private static string FormatText(AudioFormatInfo audioFormatInfo)
	{
		if (audioFormatInfo != null)
		{
			return new DisplayNameModel10(audioFormatInfo).DisplayName;
		}
		return LocalizationService.GetString("AudioUnavailable");
	}

	private void SetSelectedFormat(SystemManagerOption systemManagerOption)
	{
		AudioFormatInfoEntry audioFormatInfoEntry = SystemManagerHelper2.ResolveAudioFormatInfoEntry(Formats.Select((DisplayNameModel10 displayNameMod14) => displayNameMod14.GetAudioFormatInfo()), _id.DeviceFormat, systemManagerOption);
		SelectedFormat = Formats.FirstOrDefault((DisplayNameModel10 displayNameMod16) => displayNameMod16.GetAudioFormatInfo().Equals(audioFormatInfoEntry.GetAudioFormatInfo())) ?? SelectedFormat;
	}

	private static string FormatTextUInt32(uint? value, int? count)
	{
		double? num = ResolveDouble(value, count);
		if (!num.HasValue)
		{
			return LocalizationService.GetString("AudioPeriodUnavailable");
		}
		return string.Format(CultureInfo.CurrentCulture, LocalizationService.GetString("AudioPeriodMilliseconds"), num.Value, value.Value);
	}

	private static string FormatText2(uint? value, int? count)
	{
		double? num = ((!value.HasValue || !count.HasValue) ? null : AudioPeriodMath.FramesToWakeupsPerSecond(value.Value, count.Value));
		if (!num.HasValue)
		{
			return LocalizationService.GetString("AudioPeriodUnavailable");
		}
		return string.Format(CultureInfo.CurrentCulture, LocalizationService.GetString("AudioWakeupsPerSecond"), num.Value);
	}

	private static double? ResolveDouble(uint? value, int? count)
	{
		if (value.HasValue && count.HasValue)
		{
			return AudioPeriodMath.FramesToMilliseconds(value.Value, count.Value);
		}
		return null;
	}

	private void RunAction7()
	{
		_callback2?.Invoke(this);
		RunAction6();
	}

	private bool MatchesDisplayNameModel10(DisplayNameModel10 displayNameModel10)
	{
		return displayNameModel10.GetAudioFormatInfo().Equals(_id.DeviceFormat);
	}
}
