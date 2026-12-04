using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Windows.Media.Imaging;
using BoosterX.Core;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

namespace BoosterX.UI;

public sealed class DeviceIdModel : ObservableViewModelBase
{
	internal readonly struct ReasonEntry
	{
		private readonly bool _flag;

		private readonly bool _flag2;

		private readonly bool _flag3;

		public string Reason { get; }

		public ReasonEntry(bool enabled, bool flag, bool flag2, string text3)
		{
			_flag = enabled;
			_flag2 = flag;
			_flag3 = flag2;
			Reason = text3;
		}

		public static ReasonEntry GetInstance()
		{
			return new ReasonEntry(enabled: true, flag: true, flag2: true, string.Empty);
		}

		public static ReasonEntry Create(string value)
		{
			return new ReasonEntry(enabled: false, flag: true, flag2: true, value);
		}

		public static ReasonEntry CreateString(string value)
		{
			return new ReasonEntry(enabled: true, flag: false, flag2: false, value);
		}

		public static ReasonEntry Create2(string value)
		{
			return new ReasonEntry(enabled: false, flag: false, flag2: false, value);
		}

		public bool GetFlag()
		{
			return _flag;
		}

		public bool GetFlag2()
		{
			return _flag2;
		}

		public bool GetFlag3()
		{
			return _flag3;
		}
	}

	private readonly Func<string, string> _statusText;

	private readonly ObservableCollection<ModeModel> _modeOptions = new ObservableCollection<ModeModel>();

	private readonly ObservableCollection<IndexModel2> _cores = new ObservableCollection<IndexModel2>();

	private readonly ObservableCollection<string> _registryPaths = new ObservableCollection<string>();

	private readonly Dictionary<string, string> _registryValues = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

	private readonly ObservableCollection<DisplayNameModel12> _priorityOptions = new ObservableCollection<DisplayNameModel12>();

	private int _currentAffinitySummary;

	private MsiXMode _desiredMode;

	private string _desiredAffinityMask;

	private int _desiredPriority;

	private bool _isModified;

	private bool _requiresReboot;

	private bool _isBusy;

	private bool _isModeChangeAllowed = true;

	private bool _isAffinityEditable = true;

	private bool _isPriorityEditable = true;

	private string _hasRestriction;

	private static readonly HashSet<string> __set = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "4D36E96C-E325-11CE-BFC1-08002BE10318" };

	private static readonly HashSet<string> __set2 = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "4D36E96A-E325-11CE-BFC1-08002BE10318", "4D36E97B-E325-11CE-BFC1-08002BE10318", "4D36E967-E325-11CE-BFC1-08002BE10318" };

	private static readonly HashSet<string> __set3 = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "4D36E97D-E325-11CE-BFC1-08002BE10318" };

	public Guid DeviceId { get; private set; }

	public string DeviceInstancePath { get; private set; }

	public string Name { get; private set; }

	public string Vendor { get; private set; }

	public string DeviceClass { get; private set; }

	public string IconKey { get; private set; }

	public BitmapSource Icon => SystemManagerService10.ResolveBitmapSource(IconKey);

	public MsiXMode CurrentMode { get; private set; }

	public string CurrentAffinityMask { get; private set; }

	public int CurrentPriority { get; private set; }

	public bool SupportsMsi { get; private set; }

	public bool SupportsMsiX { get; private set; }

	public bool SupportsLegacy { get; private set; }

	public IDictionary<string, string> RegistryValues => _registryValues;

	public ObservableCollection<string> RegistryPaths => _registryPaths;

	public ObservableCollection<ModeModel> ModeOptions => _modeOptions;

	public ObservableCollection<IndexModel2> Cores => _cores;

	public ObservableCollection<DisplayNameModel12> PriorityOptions => _priorityOptions;

	public string PrimaryRegistryPath
	{
		get
		{
			string text = _registryPaths.FirstOrDefault();
			if (string.IsNullOrWhiteSpace(text))
			{
				return string.Empty;
			}
			if (!text.StartsWith("HKEY_", StringComparison.OrdinalIgnoreCase))
			{
				return "HKEY_LOCAL_MACHINE\\" + text;
			}
			return text;
		}
	}

	public bool RequiresReboot
	{
		get
		{
			return _requiresReboot;
		}
		private set
		{
			SetProperty(ref _requiresReboot, value, "RequiresReboot", null, Array.Empty<string>());
		}
	}

	public bool IsBusy
	{
		get
		{
			return _isBusy;
		}
		set
		{
			SetProperty(ref _isBusy, value, "IsBusy", null, Array.Empty<string>());
		}
	}

	public bool IsModeChangeAllowed
	{
		get
		{
			return _isModeChangeAllowed;
		}
		private set
		{
			SetProperty(ref _isModeChangeAllowed, value, "IsModeChangeAllowed", null, Array.Empty<string>());
		}
	}

	public bool IsAffinityEditable
	{
		get
		{
			return _isAffinityEditable;
		}
		private set
		{
			SetProperty(ref _isAffinityEditable, value, "IsAffinityEditable", null, Array.Empty<string>());
		}
	}

	public bool IsPriorityEditable
	{
		get
		{
			return _isPriorityEditable;
		}
		private set
		{
			SetProperty(ref _isPriorityEditable, value, "IsPriorityEditable", null, Array.Empty<string>());
		}
	}

	public bool HasRestriction => !string.IsNullOrWhiteSpace(_hasRestriction);

	public string RestrictionReason
	{
		get
		{
			return _hasRestriction;
		}
		private set
		{
			SetProperty(ref _hasRestriction, value, "RestrictionReason", RunAction6, Array.Empty<string>());
		}
	}

	public MsiXMode DesiredMode
	{
		get
		{
			return _desiredMode;
		}
		set
		{
			if (IsModeChangeAllowed && _modeOptions.Any((ModeModel modeModel4) => modeModel4.Mode == value && modeModel4.IsEnabled) && SetProperty(ref _desiredMode, value, "DesiredMode", SetIsModified, Array.Empty<string>()))
			{
				RunActionString(new string[1] { "StatusText" });
			}
		}
	}

	public string DesiredAffinityMask
	{
		get
		{
			return _desiredAffinityMask;
		}
		set
		{
			if (IsAffinityEditable)
			{
				string text = FormatText(value);
				if (SetProperty(ref _desiredAffinityMask, text, "DesiredAffinityMask", delegate
				{
					CleanupResources(text);
					SetIsModified();
				}, Array.Empty<string>()))
				{
					RunActionString(new string[1] { "AffinitySummary" });
				}
			}
		}
	}

	public int DesiredPriority
	{
		get
		{
			return _desiredPriority;
		}
		set
		{
			if (IsPriorityEditable)
			{
				int item = Math.Max(0, Math.Min(3, value));
				if (SetProperty(ref _desiredPriority, item, "DesiredPriority", SetIsModified, Array.Empty<string>()))
				{
					RunActionString(new string[1] { "PrioritySummary" });
				}
			}
		}
	}

	public bool IsModified
	{
		get
		{
			return _isModified;
		}
		private set
		{
			if (SetProperty(ref _isModified, value, "IsModified", null, Array.Empty<string>()))
			{
				RunActionString(new string[1] { "StatusText" });
			}
		}
	}

	public string StatusText
	{
		get
		{
			if (!IsModified)
			{
				return _statusText("MSI_DeviceStatusUnchanged");
			}
			return _statusText("MSI_DeviceStatusModified");
		}
	}

	public string CurrentAffinitySummary => FormatTextString(CurrentAffinityMask, _currentAffinitySummary);

	public string AffinitySummary
	{
		get
		{
			if (_cores.Count == 0)
			{
				return FormatTextString(DesiredAffinityMask, _currentAffinitySummary);
			}
			List<int> list = _cores.Where((IndexModel2 indexModel212) => indexModel212.IsSelected).Select((IndexModel2 indexModel213) => indexModel213.Index).ToList();
			if (list.Count == _cores.Count)
			{
				return _statusText("MSI_AffinityAllCores");
			}
			if (list.Count == 0)
			{
				return _statusText("MSI_AffinityNoCores");
			}
			return FormatTextInt32(list);
		}
	}

	public string PrioritySummary => string.Format(CultureInfo.CurrentCulture, _statusText("MSI_PriorityFormat"), FormatText2(DesiredPriority));

	public DeviceIdModel(Func<string, string> selector)
	{
		_statusText = selector ?? ((Func<string, string>)((string value11) => value11));
		_desiredAffinityMask = string.Empty;
		_desiredPriority = 0;
		_desiredMode = MsiXMode.Legacy;
		AddEntry();
	}

	public void ResetState(BoosterX.Core.DeviceIdModel deviceIdModel)
	{
		if (deviceIdModel == null)
		{
			throw new ArgumentNullException("state");
		}
		DeviceId = deviceIdModel.DeviceId;
		DeviceInstancePath = deviceIdModel.DeviceInstancePath;
		Name = deviceIdModel.Name;
		Vendor = deviceIdModel.Vendor;
		DeviceClass = deviceIdModel.DeviceClass;
		IconKey = deviceIdModel.IconKey;
		CurrentMode = deviceIdModel.CurrentMode;
		CurrentAffinityMask = FormatText(deviceIdModel.CurrentAffinityMask);
		CurrentPriority = deviceIdModel.CurrentPriority;
		SupportsMsi = deviceIdModel.SupportsMsi;
		SupportsMsiX = deviceIdModel.SupportsMsiX;
		SupportsLegacy = deviceIdModel.SupportsLegacy;
		RequiresReboot = deviceIdModel.RequiresReboot;
		_currentAffinitySummary = deviceIdModel.LogicalProcessorCount;
		_registryPaths.Clear();
		if (deviceIdModel.RegistryPaths != null)
		{
			foreach (string registryPath in deviceIdModel.RegistryPaths)
			{
				_registryPaths.Add(registryPath);
			}
		}
		_registryValues.Clear();
		if (deviceIdModel.RegistryValues != null)
		{
			foreach (KeyValuePair<string, string> registryValue in deviceIdModel.RegistryValues)
			{
				_registryValues[registryValue.Key] = registryValue.Value;
			}
		}
		ApplyDeviceIdModel(deviceIdModel);
		RunAction5();
		AddEntry();
		DesiredMode = CurrentMode;
		DesiredAffinityMask = CurrentAffinityMask;
		DesiredPriority = CurrentPriority;
		ResetStateInt32(deviceIdModel.LogicalProcessorCount);
		CleanupResources(CurrentAffinityMask);
		SetIsModified();
		RunActionString(new string[15]
		{
			"Name", "Vendor", "DeviceClass", "IconKey", "Icon", "CurrentMode", "CurrentAffinityMask", "CurrentAffinitySummary", "CurrentPriority", "IsModeChangeAllowed",
			"IsAffinityEditable", "IsPriorityEditable", "HasRestriction", "RestrictionReason", "PrimaryRegistryPath"
		});
	}

	public void SetRequiresReboot(bool enabled)
	{
		RequiresReboot = enabled;
	}

	public void RunActionBoolean(bool enabled, bool flag)
	{
		SupportsMsi = enabled;
		SupportsMsiX = flag;
		RunAction5();
		SetIsModified();
	}

	public void RunAction2(string value, string text)
	{
		_registryValues[value] = text;
		SetIsModified();
	}

	public void RunAction3()
	{
		CurrentMode = DesiredMode;
		CurrentAffinityMask = DesiredAffinityMask;
		CurrentPriority = DesiredPriority;
		SetIsModified();
		RunActionString(new string[4] { "CurrentMode", "CurrentAffinityMask", "CurrentAffinitySummary", "CurrentPriority" });
	}

	public void RunAction4()
	{
		if (IsModeChangeAllowed)
		{
			DesiredMode = CurrentMode;
		}
		else
		{
			_desiredMode = CurrentMode;
		}
		if (IsAffinityEditable)
		{
			DesiredAffinityMask = CurrentAffinityMask;
		}
		else
		{
			_desiredAffinityMask = CurrentAffinityMask;
			CleanupResources(CurrentAffinityMask);
		}
		if (IsPriorityEditable)
		{
			DesiredPriority = CurrentPriority;
		}
		else
		{
			_desiredPriority = CurrentPriority;
		}
		SetIsModified();
	}

	private void RunAction5()
	{
		AddEntryMsiXMode(MsiXMode.MsiX, SupportsMsiX);
		AddEntryMsiXMode(MsiXMode.Msi, SupportsMsi);
		AddEntryMsiXMode(MsiXMode.Legacy, SupportsLegacy);
	}

	private void AddEntry()
	{
		int count;
		for (count = 0; count <= 3; count++)
		{
			string text = FormatText2(count);
			DisplayNameModel12 displayNameModel = _priorityOptions.FirstOrDefault((DisplayNameModel12 displayNameMod6) => displayNameMod6.Value == count);
			if (displayNameModel == null)
			{
				_priorityOptions.Add(new DisplayNameModel12(count, text));
			}
			else
			{
				displayNameModel.DisplayName = text;
			}
		}
	}

	private void ResetStateInt32(int value)
	{
		if (value <= 0)
		{
			value = Environment.ProcessorCount;
		}
		value = Math.Max(1, Math.Min(64, value));
		_currentAffinitySummary = value;
		foreach (IndexModel2 core in _cores)
		{
			core.PropertyChanged -= OnPropertyChanged2;
		}
		_cores.Clear();
		List<CoreModel4> list = BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.WmiQueryService.List;
		if ((list == null || list.Count == 0) && !BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.WmiQueryService.IsEnabled2)
		{
			BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.WmiQueryService.RunAction();
			list = BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.WmiQueryService.List;
		}
		Dictionary<int, CoreModel4> dictionary = null;
		if (list != null && list.Count > 0)
		{
			dictionary = list.GroupBy((CoreModel4 coreModel414) => coreModel414.Thread).ToDictionary((IGrouping<int, CoreModel4> grouping15) => grouping15.Key, (IGrouping<int, CoreModel4> grouping16) => grouping16.First());
		}
		for (int i = 0; i < value; i++)
		{
			CoreModel4 value2 = null;
			dictionary?.TryGetValue(i, out value2);
			int count = value2?.Core ?? (BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.WmiQueryService.IsEnabled ? (i / 2) : i);
			int count2 = value2?.Thread ?? i;
			bool flag = value2?.IsECore ?? false;
			string text = value2?.TopologyLabel;
			bool flag2 = value2?.GetNullable().HasValue ?? false;
			IndexModel2 indexModel = new IndexModel2(i, flag: true, count, count2, flag, text, flag2);
			indexModel.PropertyChanged += OnPropertyChanged2;
			_cores.Add(indexModel);
		}
		RunActionString(new string[2] { "Cores", "AffinitySummary" });
		RunActionString(new string[1] { "CurrentAffinitySummary" });
	}

	private void OnPropertyChanged2(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "IsSelected")
		{
			if (!IsAffinityEditable)
			{
				CleanupResources(DesiredAffinityMask);
				return;
			}
			DesiredAffinityMask = GetText();
			SetIsModified();
			RunActionString(new string[1] { "AffinitySummary" });
		}
	}

	private string GetText()
	{
		ulong num = 0uL;
		foreach (IndexModel2 core in _cores)
		{
			if (core.IsSelected)
			{
				num |= (ulong)(1L << core.Index);
			}
		}
		if (num != 0L)
		{
			return num.ToString("X");
		}
		return "0";
	}

	private void CleanupResources(string value)
	{
		if (_cores.Count == 0)
		{
			return;
		}
		if (!ulong.TryParse(value, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var result))
		{
			result = 0uL;
		}
		foreach (IndexModel2 core in _cores)
		{
			bool isSelected = (result & (ulong)(1L << core.Index)) > 0L;
			core.PropertyChanged -= OnPropertyChanged2;
			core.IsSelected = isSelected;
			core.PropertyChanged += OnPropertyChanged2;
		}
		RunActionString(new string[1] { "AffinitySummary" });
	}

	private void SetIsModified()
	{
		bool isModified = DesiredMode != CurrentMode || !string.Equals(DesiredAffinityMask, CurrentAffinityMask, StringComparison.OrdinalIgnoreCase) || DesiredPriority != CurrentPriority;
		IsModified = isModified;
	}

	private static string FormatText(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return "0";
		}
		value = value.Trim();
		if (value.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
		{
			value = value.Substring(2);
		}
		return value.ToUpperInvariant();
	}

	private string FormatTextInt32(IEnumerable<int> items)
	{
		string text = _statusText("MSI_AffinityThreadFormat");
		if (string.Equals(text, "MSI_AffinityThreadFormat", StringComparison.Ordinal))
		{
			text = "CPU {0}";
		}
		return string.Join(", ", items.Select((int value18) => string.Format(CultureInfo.CurrentCulture, text, value18)));
	}

	private string FormatTextString(string value, int count)
	{
		string text = FormatText(value);
		if (!string.IsNullOrEmpty(text) && !(text == "0"))
		{
			if (ulong.TryParse(text, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var result) && result != 0L)
			{
				int num = ((count > 0) ? Math.Min(count, 64) : Math.Min(Math.Max(_cores.Count, 1), 64));
				List<int> list = new List<int>();
				for (int i = 0; i < num; i++)
				{
					if ((result & (ulong)(1L << i)) != 0L)
					{
						list.Add(i);
					}
				}
				if (list.Count == 0)
				{
					return _statusText("MSI_AffinityDefault");
				}
				if (num > 0 && list.Count >= num)
				{
					return _statusText("MSI_AffinityAllCores");
				}
				return FormatTextInt32(list);
			}
			return _statusText("MSI_AffinityDefault");
		}
		return _statusText("MSI_AffinityDefault");
	}

	private string FormatText2(int value)
	{
		string text = value switch
		{
			0 => "MSI_PriorityDisplay0", 
			1 => "MSI_PriorityDisplay1", 
			2 => "MSI_PriorityDisplay2", 
			3 => "MSI_PriorityDisplay3", 
			_ => null, 
		};
		if (text != null)
		{
			string text2 = _statusText(text);
			if (!string.Equals(text2, text, StringComparison.Ordinal))
			{
				return text2;
			}
		}
		return string.Format(CultureInfo.CurrentCulture, _statusText("MSI_PriorityUnknownFormat"), value);
	}

	private void ApplyDeviceIdModel(BoosterX.Core.DeviceIdModel deviceIdModel)
	{
		ReasonEntry reasonEntry = ResolveReasonEntry(deviceIdModel);
		IsModeChangeAllowed = reasonEntry.GetFlag();
		IsAffinityEditable = reasonEntry.GetFlag2();
		IsPriorityEditable = reasonEntry.GetFlag3();
		RestrictionReason = reasonEntry.Reason;
		if (!IsModeChangeAllowed)
		{
			_desiredMode = CurrentMode;
			RunActionString(new string[1] { "DesiredMode" });
		}
		if (!IsAffinityEditable)
		{
			_desiredAffinityMask = CurrentAffinityMask;
			CleanupResources(_desiredAffinityMask);
			RunActionString(new string[2] { "DesiredAffinityMask", "AffinitySummary" });
		}
		if (!IsPriorityEditable)
		{
			_desiredPriority = CurrentPriority;
			RunActionString(new string[2] { "DesiredPriority", "PrioritySummary" });
		}
		SetIsModified();
	}

	private ReasonEntry ResolveReasonEntry(BoosterX.Core.DeviceIdModel deviceIdModel)
	{
		if (deviceIdModel == null)
		{
			return ReasonEntry.GetInstance();
		}
		string text = FormatText4(deviceIdModel.IconKey);
		string text2 = (deviceIdModel.DeviceClass ?? string.Empty).ToLowerInvariant();
		string text3 = (deviceIdModel.DeviceInstancePath ?? string.Empty).ToUpperInvariant();
		if (!__set.Contains(text) && !text2.Contains("audio") && !text2.Contains("sound"))
		{
			if (ContainsItem(text, text2, text3))
			{
				return ReasonEntry.CreateString(FormatText3("MSI_Restriction_Storage", "Affinity and priority changes blocked for storage controller"));
			}
			if (ContainsItemString(text, text2))
			{
				return ReasonEntry.Create2(FormatText3("MSI_Restriction_System", "MSI/affinity changes are disabled for system device"));
			}
			if (ContainsItem2(text3, text2))
			{
				return ReasonEntry.Create2(FormatText3("MSI_Restriction_Virtualization", "MSI/affinity changes are disabled for virtualization device"));
			}
			return ReasonEntry.GetInstance();
		}
		return ReasonEntry.Create(FormatText3("MSI_Restriction_Audio", "MSI выключено для аудио; аффинити и приоритет доступны"));
	}

	private string FormatText3(string value, string text)
	{
		string text2 = _statusText(value);
		if (!string.Equals(text2, value, StringComparison.Ordinal))
		{
			return text2;
		}
		return text;
	}

	private static string FormatText4(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return string.Empty;
		}
		return value.Trim().Trim('{', '}').ToUpperInvariant();
	}

	private static bool ContainsItem(string value, string text, string text2)
	{
		if (__set2.Contains(value))
		{
			return true;
		}
		if (!text.Contains("storage") && !text.Contains("raid") && !text.Contains("sata") && !text.Contains("nvme") && !text.Contains("disk"))
		{
			if (!text2.Contains("NVME") && !text2.Contains("STORAHCI") && !text2.Contains("IASTOR") && !text2.Contains("VMD") && !text2.Contains("SCSI"))
			{
				return false;
			}
			return true;
		}
		return true;
	}

	private static bool ContainsItemString(string value, string text)
	{
		if (__set3.Contains(value))
		{
			return true;
		}
		if (!text.Contains("system") && !text.Contains("bridge"))
		{
			return false;
		}
		return true;
	}

	private static bool ContainsItem2(string value, string text)
	{
		if (value.StartsWith("VMBUS\\", StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		if (!value.StartsWith("PCI\\VEN_1AF4", StringComparison.OrdinalIgnoreCase) && !value.StartsWith("PCI\\VEN_1414", StringComparison.OrdinalIgnoreCase))
		{
			if (text.Contains("virtual"))
			{
				return true;
			}
			return false;
		}
		return true;
	}

	private void RunAction6()
	{
		RunActionString(new string[1] { "HasRestriction" });
	}

	private void AddEntryMsiXMode(MsiXMode msiXMode, bool flag)
	{
		bool flag2 = IsModeChangeAllowed || msiXMode == CurrentMode;
		flag = flag && flag2;
		ModeModel modeModel9 = _modeOptions.FirstOrDefault((ModeModel modeModel8) => modeModel8.Mode == msiXMode);
		MsiXMode msiXMode2 = msiXMode;
		string text = _statusText(msiXMode2 switch
		{
			MsiXMode.Msi => "MSI_Mode_Msi", 
			MsiXMode.MsiX => "MSI_Mode_MsiX", 
			_ => "MSI_Mode_Legacy", 
		});
		if (modeModel9 == null)
		{
			modeModel9 = new ModeModel(msiXMode, text, flag);
			_modeOptions.Add(modeModel9);
		}
		else
		{
			modeModel9.IsEnabled = flag;
		}
	}
}
