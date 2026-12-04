using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using BoosterX.Modules.AppFeatures.Modules.ProcessX;
using BoosterX.UI;

namespace BoosterX.Core;

public sealed class GlobalFlagOptionsModel : ObservableViewModelBase
{
	public static class SubEntry
	{
		public readonly struct NameEntry
		{
			private readonly ulong _uInt64;

			private readonly string _text;

			public string Name { get; }

			public NameEntry(string value, ulong count, string text2)
			{
				Name = value;
				_uInt64 = count;
				_text = text2;
			}

			public ulong GetUInt64()
			{
				return _uInt64;
			}

			public string GetText()
			{
				return _text;
			}
		}

		public static readonly NameEntry[] NameEntryArray = new NameEntry[10]
		{
			new NameEntry("Loader Snaps", 2uL, "IFEO_GlobalFlagLoaderSnapsDesc"),
			new NameEntry("Debug Output", 4uL, "IFEO_GlobalFlagDebugOutputDesc"),
			new NameEntry("Heap tail check", 16uL, "IFEO_GlobalFlagHeapTailDesc"),
			new NameEntry("Heap free check", 32uL, "IFEO_GlobalFlagHeapFreeDesc"),
			new NameEntry("Heap parameter check", 64uL, "IFEO_GlobalFlagHeapParamDesc"),
			new NameEntry("Heap validate all", 128uL, "IFEO_GlobalFlagHeapValidateDesc"),
			new NameEntry("Application Verifier", 256uL, "IFEO_GlobalFlagAppVerifierDesc"),
			new NameEntry("User Stack Trace DB", 4096uL, "IFEO_GlobalFlagStackTraceDesc"),
			new NameEntry("Pool tagging", 1024uL, "IFEO_GlobalFlagPoolTaggingDesc"),
			new NameEntry("Critical breaks", 1048576uL, "IFEO_GlobalFlagCriticalBreaksDesc")
		};
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct LocalClosure
	{
		public StringBuilder Builder;
	}

	private static readonly string[] _entries = new string[6] { "explorer.exe", "winlogon.exe", "csrss.exe", "smss.exe", "services.exe", "lsass.exe" };

	private ExecutableNameModel _originalExecutableName;

	private ExecutableNameModel _editableEntry;

	private bool _isNewEntry;

	private string _globalFlagText = string.Empty;

	private bool _isEnabled;

	private bool _isEnabled2;

	private bool _isEnabled3;

	private bool _isEnabled4;

	private bool _isEnabled5;

	private string _debuggerValidationMessage;

	private bool _isBusy;

	private DisplayNameModel16 _selectedCpuPriority;

	private DisplayNameModel16 _selectedIoPriority;

	private DisplayNameModel16 _selectedPagePriority;

	private EventHandler<bool> _eventHandler;

	public ObservableCollection<MaskModel> GlobalFlagOptions { get; } = new ObservableCollection<MaskModel>();


	public ObservableCollection<DisplayNameModel16> CpuPriorityOptions { get; } = new ObservableCollection<DisplayNameModel16>(ProcessPriorityHelper.Items.Select(((string, string) valueTuple5) => new DisplayNameModel16(valueTuple5.Item1, valueTuple5.Item2)));


	public ObservableCollection<DisplayNameModel16> IoPriorityOptions { get; } = new ObservableCollection<DisplayNameModel16>(ProcessPriorityHelper.Items2.Select(((string, string) valueTuple6) => new DisplayNameModel16(valueTuple6.Item1, valueTuple6.Item2)));


	public ObservableCollection<DisplayNameModel16> PagePriorityOptions { get; } = new ObservableCollection<DisplayNameModel16>(ProcessPriorityHelper._list5.Select(((string, string) valueTuple7) => new DisplayNameModel16(valueTuple7.Item1, valueTuple7.Item2)));


	public ExecutableNameModel EditableEntry
	{
		get
		{
			return _editableEntry;
		}
		private set
		{
			if (_editableEntry != value)
			{
				ApplyExecutableNameModel3(_editableEntry);
				_editableEntry = value;
				ApplyExecutableNameModel2(_editableEntry);
				OnPropertyChanged("EditableEntry");
				RunActionString(new string[2] { "HasEntry", "IsCriticalExecutable" });
				OnPropertyChanged("RegistryPath");
				RunAction5();
				CleanupResources();
				OnPropertyChanged("Mitigations");
				OnPropertyChanged("SilentExit");
				OnPropertyChanged("PerfOptions");
				RunAction6();
				OnPropertyChanged("HasDebugger");
				RunAction4();
				SetIsDirty();
			}
		}
	}

	public DepEnableModel Mitigations
	{
		get
		{
			ExecutableNameModel editableEntry = EditableEntry;
			DepEnableModel depEnableModel;
			if (editableEntry != null)
			{
				depEnableModel = editableEntry.Mitigations;
				if (depEnableModel != null)
				{
					goto IL_001b;
				}
			}
			depEnableModel = new DepEnableModel();
			goto IL_001b;
			IL_001b:
			return depEnableModel;
		}
	}

	public IsEnabledModel SilentExit
	{
		get
		{
			ExecutableNameModel editableEntry = EditableEntry;
			IsEnabledModel isEnabledModel;
			if (editableEntry != null)
			{
				isEnabledModel = editableEntry.SilentExit;
				if (isEnabledModel != null)
				{
					goto IL_001b;
				}
			}
			isEnabledModel = new IsEnabledModel();
			goto IL_001b;
			IL_001b:
			return isEnabledModel;
		}
	}

	public CpuPriorityModel PerfOptions
	{
		get
		{
			ExecutableNameModel editableEntry = EditableEntry;
			CpuPriorityModel cpuPriorityModel;
			if (editableEntry != null)
			{
				cpuPriorityModel = editableEntry.PerfOptions;
				if (cpuPriorityModel != null)
				{
					goto IL_001b;
				}
			}
			cpuPriorityModel = new CpuPriorityModel();
			goto IL_001b;
			IL_001b:
			return cpuPriorityModel;
		}
	}

	public bool HasEntry => EditableEntry != null;

	public string RegistryPath => GetText();

	public bool IsNewEntry
	{
		get
		{
			return _isNewEntry;
		}
		private set
		{
			SetProperty(ref _isNewEntry, value, "IsNewEntry", null, Array.Empty<string>());
		}
	}

	public string GlobalFlagText
	{
		get
		{
			return _globalFlagText;
		}
		set
		{
			if (SetProperty(ref _globalFlagText, value, "GlobalFlagText", null, Array.Empty<string>()) && !_isEnabled && EditableEntry != null)
			{
				if (UInt64Helper.TryGetValue(value, out var count))
				{
					EditableEntry.GlobalFlag = count;
					CleanupResourcesUInt64(count);
					ApplyUInt64(count);
				}
				else if (string.IsNullOrWhiteSpace(value))
				{
					EditableEntry.GlobalFlag = null;
					CleanupResourcesUInt64(0uL);
					ApplyUInt64(0uL);
				}
				SetIsDirty();
			}
		}
	}

	public bool HasDebugger => !string.IsNullOrWhiteSpace(EditableEntry?.Debugger);

	public bool BlockExecutionPreset
	{
		get
		{
			return string.Equals(EditableEntry?.Debugger, GetText2(), StringComparison.OrdinalIgnoreCase);
		}
		set
		{
			if (EditableEntry != null)
			{
				if (value)
				{
					EditableEntry.Debugger = GetText2();
				}
				else if (BlockExecutionPreset)
				{
					EditableEntry.Debugger = string.Empty;
				}
				OnPropertyChanged("BlockExecutionPreset");
				OnPropertyChanged("HasDebugger");
				SetIsDirty();
			}
		}
	}

	public bool LoggingPreset
	{
		get
		{
			return string.Equals(EditableEntry?.Debugger, GetText3(), StringComparison.OrdinalIgnoreCase);
		}
		set
		{
			if (EditableEntry != null)
			{
				if (value)
				{
					EditableEntry.Debugger = GetText3();
				}
				else if (LoggingPreset)
				{
					EditableEntry.Debugger = string.Empty;
				}
				OnPropertyChanged("LoggingPreset");
				OnPropertyChanged("HasDebugger");
				SetIsDirty();
			}
		}
	}

	public string DebuggerValidationMessage
	{
		get
		{
			return _debuggerValidationMessage;
		}
		private set
		{
			SetProperty(ref _debuggerValidationMessage, value, "DebuggerValidationMessage", null, Array.Empty<string>());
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

	public bool ShowAuditOnly
	{
		get
		{
			return Mitigations.AuditOnly;
		}
		set
		{
			if (Mitigations.AuditOnly != value)
			{
				Mitigations.AuditOnly = value;
				OnPropertyChanged("ShowAuditOnly");
				SetIsDirty();
			}
		}
	}

	public bool IsCriticalExecutable
	{
		get
		{
			if (EditableEntry != null)
			{
				return _entries.Contains(EditableEntry.ExecutableName, StringComparer.OrdinalIgnoreCase);
			}
			return false;
		}
	}

	public bool IsDirty { get; private set; }

	public string OriginalExecutableName => _originalExecutableName?.ExecutableName;

	public bool OriginalWowFlag => _originalExecutableName?.IsFromWow6432Node ?? false;

	public DisplayNameModel16 SelectedCpuPriority
	{
		get
		{
			return _selectedCpuPriority;
		}
		set
		{
			if (SetProperty(ref _selectedCpuPriority, value, "SelectedCpuPriority", null, Array.Empty<string>()))
			{
				RunAction7();
				SetIsDirty();
			}
		}
	}

	public DisplayNameModel16 SelectedIoPriority
	{
		get
		{
			return _selectedIoPriority;
		}
		set
		{
			if (SetProperty(ref _selectedIoPriority, value, "SelectedIoPriority", null, Array.Empty<string>()))
			{
				RunAction7();
				SetIsDirty();
			}
		}
	}

	public DisplayNameModel16 SelectedPagePriority
	{
		get
		{
			return _selectedPagePriority;
		}
		set
		{
			if (SetProperty(ref _selectedPagePriority, value, "SelectedPagePriority", null, Array.Empty<string>()))
			{
				RunAction7();
				SetIsDirty();
			}
		}
	}

	public GlobalFlagOptionsModel()
	{
		SubEntry.NameEntry[] nameEntryArray = SubEntry.NameEntryArray;
		for (int i = 0; i < nameEntryArray.Length; i++)
		{
			MaskModel maskModel = new MaskModel(nameEntryArray[i]);
			maskModel.PropertyChanged += OnPropertyChanged2;
			GlobalFlagOptions.Add(maskModel);
		}
	}

	public void Subscribe(EventHandler<bool> eventHandler)
	{
		EventHandler<bool> eventHandler2 = _eventHandler;
		EventHandler<bool> eventHandler3;
		do
		{
			eventHandler3 = eventHandler2;
			EventHandler<bool> value = (EventHandler<bool>)Delegate.Combine(eventHandler3, eventHandler);
			eventHandler2 = Interlocked.CompareExchange(ref _eventHandler, value, eventHandler3);
		}
		while ((object)eventHandler2 != eventHandler3);
	}

	public void Unsubscribe(EventHandler<bool> eventHandler)
	{
		EventHandler<bool> eventHandler2 = _eventHandler;
		EventHandler<bool> eventHandler3;
		do
		{
			eventHandler3 = eventHandler2;
			EventHandler<bool> value = (EventHandler<bool>)Delegate.Remove(eventHandler3, eventHandler);
			eventHandler2 = Interlocked.CompareExchange(ref _eventHandler, value, eventHandler3);
		}
		while ((object)eventHandler2 != eventHandler3);
	}

	public void ApplyExecutableNameModel(ExecutableNameModel executableNameModel, ExecutableNameModel executableNameModel2, bool flag2)
	{
		try
		{
			_isEnabled4 = true;
			ExecutableNameModel executableNameModel3 = executableNameModel2;
			if (executableNameModel3 == null)
			{
				executableNameModel3 = executableNameModel;
				if (executableNameModel3 == null)
				{
					goto IL_0016;
				}
			}
			else if (executableNameModel3 == null)
			{
				goto IL_0016;
			}
			object originalExecutableName = executableNameModel3.GetExecutableNameModel();
			goto IL_001f;
			IL_001f:
			_originalExecutableName = (ExecutableNameModel)originalExecutableName;
			ExecutableNameModel executableNameModel4;
			if (executableNameModel != null)
			{
				executableNameModel4 = executableNameModel.GetExecutableNameModel();
				if (executableNameModel4 != null)
				{
					goto IL_003b;
				}
			}
			executableNameModel4 = GetExecutableNameModel2();
			goto IL_003b;
			IL_003b:
			EditableEntry = executableNameModel4;
			goto end_IL_0000;
			IL_0016:
			originalExecutableName = null;
			goto IL_001f;
			end_IL_0000:;
		}
		finally
		{
			_isEnabled4 = false;
		}
		RunAction3();
		RunAction6();
		IsNewEntry = flag2 || executableNameModel == null;
		SetIsDirty();
	}

	public void RunAction2()
	{
		_originalExecutableName = null;
		EditableEntry = null;
		IsNewEntry = false;
		GlobalFlagText = string.Empty;
		DebuggerValidationMessage = string.Empty;
		RunAction6();
		SetIsDirty();
	}

	public ExecutableNameModel GetExecutableNameModel()
	{
		if (EditableEntry == null)
		{
			return null;
		}
		RunAction3();
		return EditableEntry.GetExecutableNameModel();
	}

	public string BuildText()
	{
		if (EditableEntry == null)
		{
			return LocalizationService.GetString("IFEO_PreviewNoEntry");
		}
		LocalClosure localClosure = default(LocalClosure);
		localClosure.Builder = new StringBuilder();
		ExecutableNameModel editableEntry = EditableEntry;
		ExecutableNameModel originalExecutableName = _originalExecutableName;
		string @string = LocalizationService.GetString("IFEO_PreviewNone");
		string string2 = LocalizationService.GetString("IFEO_PreviewDefault");
		string text = editableEntry.Debugger ?? string.Empty;
		string text2;
		if (originalExecutableName != null)
		{
			text2 = originalExecutableName.Debugger;
			if (text2 != null)
			{
				goto IL_006d;
			}
		}
		text2 = string.Empty;
		goto IL_006d;
		IL_00a7:
		string text3;
		ulong? globalFlag;
		if (originalExecutableName != null)
		{
			globalFlag = originalExecutableName.GlobalFlag;
			if (globalFlag.HasValue)
			{
				text3 = globalFlag.GetValueOrDefault().ToString("X");
				if (text3 != null)
				{
					goto IL_00db;
				}
			}
		}
		text3 = @string;
		goto IL_00db;
		IL_0310:
		object builder;
		object string3;
		object string4;
		string text4;
		((StringBuilder)builder).AppendLine(string.Format((string)string3, string4, text4));
		localClosure.Builder.AppendLine(string.Format(LocalizationService.GetString("IFEO_PreviewKeyValue"), LocalizationService.GetString("IFEO_MonitorProcessLabel"), editableEntry.SilentExit.MonitorProcess ?? string.Empty));
		localClosure.Builder.AppendLine(string.Format(LocalizationService.GetString("IFEO_PreviewKeyValue"), LocalizationService.GetString("IFEO_DebuggerTitle"), editableEntry.SilentExit.Debugger ?? string.Empty));
		goto IL_038d;
		IL_03ec:
		object builder2;
		object string5;
		string text5;
		((StringBuilder)builder2).AppendLine(string.Format((string)string5, "CPU priority", text5));
		StringBuilder builder3 = localClosure.Builder;
		string string6 = LocalizationService.GetString("IFEO_PreviewKeyValue");
		CpuPriorityModel perfOptions = editableEntry.PerfOptions;
		string text6;
		if (perfOptions != null)
		{
			text6 = perfOptions.IoPriority;
			if (text6 != null)
			{
				goto IL_0424;
			}
		}
		text6 = string2;
		goto IL_0424;
		IL_0424:
		builder3.AppendLine(string.Format(string6, "I/O priority", text6));
		StringBuilder builder4 = localClosure.Builder;
		string string7 = LocalizationService.GetString("IFEO_PreviewKeyValue");
		CpuPriorityModel perfOptions2 = editableEntry.PerfOptions;
		string text7;
		if (perfOptions2 != null)
		{
			text7 = perfOptions2.PagePriority;
			if (text7 != null)
			{
				goto IL_045c;
			}
		}
		text7 = string2;
		goto IL_045c;
		IL_0467:
		if (IsNewEntry)
		{
			localClosure.Builder.Insert(0, string.Format(LocalizationService.GetString("IFEO_PreviewCreatingEntry"), editableEntry.ExecutableName) + "\n");
		}
		else if (!string.Equals(editableEntry.ExecutableName, _originalExecutableName?.ExecutableName, StringComparison.OrdinalIgnoreCase) || editableEntry.IsFromWow6432Node != _originalExecutableName?.IsFromWow6432Node)
		{
			localClosure.Builder.Insert(0, string.Format(LocalizationService.GetString("IFEO_PreviewRename"), _originalExecutableName?.ExecutableName, editableEntry.ExecutableName) + "\n");
		}
		if (localClosure.Builder.Length == 0)
		{
			localClosure.Builder.AppendLine(LocalizationService.GetString("IFEO_PreviewNoChanges"));
		}
		return localClosure.Builder.ToString();
		IL_00db:
		string text8;
		BuildTextString("IFEO_GlobalFlagTitle", (string)text8, text3, ref localClosure);
		if (!IsValidDepEnableModel(editableEntry.Mitigations, originalExecutableName?.Mitigations))
		{
			localClosure.Builder.AppendLine(LocalizationService.GetString("IFEO_PreviewMitigationsTitle"));
			localClosure.Builder.AppendLine(string.Format(LocalizationService.GetString("IFEO_PreviewKeyValue"), LocalizationService.GetString("IFEO_MitigationDep"), FormatText(editableEntry.Mitigations.DepEnable)));
			localClosure.Builder.AppendLine(string.Format(LocalizationService.GetString("IFEO_PreviewKeyValue"), LocalizationService.GetString("IFEO_MitigationBottomUpAslr"), FormatText(editableEntry.Mitigations.BottomUpAslr)));
			localClosure.Builder.AppendLine(string.Format(LocalizationService.GetString("IFEO_PreviewKeyValue"), LocalizationService.GetString("IFEO_MitigationHighEntropy"), FormatText(editableEntry.Mitigations.HighEntropyAslr)));
			localClosure.Builder.AppendLine(string.Format(LocalizationService.GetString("IFEO_PreviewKeyValue"), LocalizationService.GetString("IFEO_MitigationCfg"), FormatText(editableEntry.Mitigations.ControlFlowGuard)));
			localClosure.Builder.AppendLine(string.Format(LocalizationService.GetString("IFEO_PreviewKeyValue"), LocalizationService.GetString("IFEO_AuditOnlyLabel"), editableEntry.Mitigations.AuditOnly ? LocalizationService.GetString("YES") : LocalizationService.GetString("NO")));
		}
		if (!MatchesIsEnabledModel(editableEntry.SilentExit, originalExecutableName?.SilentExit))
		{
			localClosure.Builder.AppendLine(LocalizationService.GetString("IFEO_PreviewSilentExitTitle"));
			StringBuilder builder5 = localClosure.Builder;
			string string8 = LocalizationService.GetString("IFEO_PreviewKeyValue");
			string string9 = LocalizationService.GetString("Enabled");
			IsEnabledModel silentExit = editableEntry.SilentExit;
			builder5.AppendLine(string.Format(string8, string9, (silentExit != null && silentExit.IsEnabled) ? LocalizationService.GetString("YES") : LocalizationService.GetString("NO")));
			IsEnabledModel silentExit2 = editableEntry.SilentExit;
			if (silentExit2 != null && silentExit2.IsEnabled)
			{
				builder = localClosure.Builder;
				string3 = LocalizationService.GetString("IFEO_PreviewKeyValue");
				string4 = LocalizationService.GetString("IFEO_ReportingModeLabel");
				int? reportingMode = editableEntry.SilentExit.ReportingMode;
				if (reportingMode.HasValue)
				{
					text4 = reportingMode.GetValueOrDefault().ToString();
					if (text4 != null)
					{
						goto IL_0310;
					}
				}
				text4 = @string;
				goto IL_0310;
			}
		}
		goto IL_038d;
		IL_006d:
		BuildTextString("IFEO_DebuggerTitle", text, text2, ref localClosure);
		globalFlag = editableEntry.GlobalFlag;
		if (globalFlag.HasValue)
		{
			text8 = globalFlag.GetValueOrDefault().ToString("X");
			if (text8 != null)
			{
				goto IL_00a7;
			}
		}
		text8 = @string;
		goto IL_00a7;
		IL_045c:
		builder4.AppendLine(string.Format(string7, "Page priority", text7));
		goto IL_0467;
		IL_038d:
		if (!MatchesCpuPriorityModel(editableEntry.PerfOptions, originalExecutableName?.PerfOptions))
		{
			localClosure.Builder.AppendLine(LocalizationService.GetString("IFEO_PreviewTuningTitle"));
			builder2 = localClosure.Builder;
			string5 = LocalizationService.GetString("IFEO_PreviewKeyValue");
			CpuPriorityModel perfOptions3 = editableEntry.PerfOptions;
			if (perfOptions3 != null)
			{
				text5 = perfOptions3.CpuPriority;
				if (text5 != null)
				{
					goto IL_03ec;
				}
			}
			text5 = string2;
			goto IL_03ec;
		}
		goto IL_0467;
	}

	public void SetIsNewEntry()
	{
		_originalExecutableName = EditableEntry?.GetExecutableNameModel();
		IsNewEntry = false;
		SetIsDirty();
	}

	public bool Validate2()
	{
		if (EditableEntry == null)
		{
			DebuggerValidationMessage = string.Empty;
			return false;
		}
		string debugger = EditableEntry.Debugger;
		if (string.IsNullOrWhiteSpace(debugger))
		{
			DebuggerValidationMessage = LocalizationService.GetString("IFEO_DebuggerNotSet");
			return false;
		}
		string text = debugger.Trim();
		if (text.StartsWith("\""))
		{
			int num = text.IndexOf('"', 1);
			if (num > 1)
			{
				text = text.Substring(1, num - 1);
			}
		}
		else
		{
			int num2 = text.IndexOf(' ');
			if (num2 > 0)
			{
				text = text.Substring(0, num2);
			}
		}
		string text2 = Environment.ExpandEnvironmentVariables(text);
		bool flag = File.Exists(text2);
		DebuggerValidationMessage = (flag ? LocalizationService.GetString("IFEO_FileFound") : string.Format(LocalizationService.GetString("IFEO_FileNotFound"), text2));
		return flag;
	}

	private void RunAction3()
	{
		if (EditableEntry != null)
		{
			ExecutableNameModel editableEntry = EditableEntry;
			if (editableEntry.Mitigations == null)
			{
				editableEntry.Mitigations = new DepEnableModel();
			}
			editableEntry = EditableEntry;
			if (editableEntry.SilentExit == null)
			{
				editableEntry.SilentExit = new IsEnabledModel();
			}
			editableEntry = EditableEntry;
			if (editableEntry.PerfOptions == null)
			{
				editableEntry.PerfOptions = new CpuPriorityModel();
			}
		}
	}

	private void ApplyExecutableNameModel2(ExecutableNameModel executableNameModel)
	{
		if (executableNameModel != null)
		{
			executableNameModel.PropertyChanged += OnPropertyChanged;
			executableNameModel.Mitigations.PropertyChanged += OnPropertyChanged;
			executableNameModel.SilentExit.PropertyChanged += OnPropertyChanged;
			executableNameModel.PerfOptions.PropertyChanged += OnPropertyChanged;
		}
	}

	private void ApplyExecutableNameModel3(ExecutableNameModel executableNameModel)
	{
		if (executableNameModel != null)
		{
			executableNameModel.PropertyChanged -= OnPropertyChanged;
			executableNameModel.Mitigations.PropertyChanged -= OnPropertyChanged;
			executableNameModel.SilentExit.PropertyChanged -= OnPropertyChanged;
			executableNameModel.PerfOptions.PropertyChanged -= OnPropertyChanged;
		}
	}

	private void OnPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (sender is ExecutableNameModel && e.PropertyName == "Debugger")
		{
			OnPropertyChanged("HasDebugger");
			RunAction4();
		}
		if (sender is ExecutableNameModel && e.PropertyName == "ExecutableName")
		{
			OnPropertyChanged("RegistryPath");
		}
		if (sender is ExecutableNameModel && e.PropertyName == "IsFromWow6432Node")
		{
			OnPropertyChanged("RegistryPath");
			if (!_isEnabled4)
			{
				_eventHandler?.Invoke(this, EditableEntry?.IsFromWow6432Node ?? false);
			}
		}
		if (sender is ExecutableNameModel && e.PropertyName == "GlobalFlag")
		{
			ApplyUInt64((EditableEntry?.GlobalFlag).GetValueOrDefault());
			RunAction5();
			CleanupResources();
		}
		if (!_isEnabled3 && sender is IsEnabledModel && e.PropertyName == "IsEnabled")
		{
			ExecutableNameModel editableEntry = EditableEntry;
			RunActionBoolean(editableEntry != null && (editableEntry.SilentExit?.IsEnabled).GetValueOrDefault());
		}
		SetIsDirty();
	}

	private void RunAction4()
	{
		OnPropertyChanged("BlockExecutionPreset");
		OnPropertyChanged("LoggingPreset");
	}

	private string GetText()
	{
		if (EditableEntry != null && !string.IsNullOrWhiteSpace(EditableEntry.ExecutableName))
		{
			string text = (EditableEntry.IsFromWow6432Node ? "SOFTWARE\\WOW6432Node\\Microsoft\\Windows NT\\CurrentVersion\\Image File Execution Options" : "SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\Image File Execution Options");
			return "HKEY_LOCAL_MACHINE\\" + text + "\\" + EditableEntry.ExecutableName;
		}
		return string.Empty;
	}

	private void SetIsDirty()
	{
		bool flag = IsNewEntry || !Matches(EditableEntry, _originalExecutableName);
		if (IsDirty != flag)
		{
			IsDirty = flag;
			OnPropertyChanged("IsDirty");
		}
	}

	private void RunAction5()
	{
		if (EditableEntry == null)
		{
			_isEnabled = true;
			GlobalFlagText = string.Empty;
			_isEnabled = false;
		}
		else
		{
			_isEnabled = true;
			GlobalFlagText = (EditableEntry.GlobalFlag.HasValue ? UInt64Helper.FormatText(EditableEntry.GlobalFlag.Value) : string.Empty);
			_isEnabled = false;
		}
	}

	private void CleanupResources()
	{
		if (EditableEntry == null)
		{
			foreach (MaskModel globalFlagOption in GlobalFlagOptions)
			{
				globalFlagOption.IsChecked = false;
			}
			return;
		}
		_isEnabled2 = true;
		ulong valueOrDefault = EditableEntry.GlobalFlag.GetValueOrDefault();
		CleanupResourcesUInt64(valueOrDefault);
		_isEnabled2 = false;
	}

	private void RunAction6()
	{
		_isEnabled5 = true;
		SelectedCpuPriority = ResolveDisplayNameModel16(CpuPriorityOptions, EditableEntry?.PerfOptions?.CpuPriority);
		SelectedIoPriority = ResolveDisplayNameModel16(IoPriorityOptions, EditableEntry?.PerfOptions?.IoPriority);
		SelectedPagePriority = ResolveDisplayNameModel16(PagePriorityOptions, EditableEntry?.PerfOptions?.PagePriority);
		_isEnabled5 = false;
	}

	private void RunAction7()
	{
		if (_isEnabled5 || EditableEntry == null)
		{
			return;
		}
		ExecutableNameModel editableEntry = EditableEntry;
		if (editableEntry.PerfOptions == null)
		{
			editableEntry.PerfOptions = new CpuPriorityModel();
		}
		CpuPriorityModel perfOptions = EditableEntry.PerfOptions;
		DisplayNameModel16 selectedCpuPriority = SelectedCpuPriority;
		string text;
		if (selectedCpuPriority != null)
		{
			text = selectedCpuPriority.RegistryValue;
			if (text != null)
			{
				goto IL_0056;
			}
		}
		text = string.Empty;
		goto IL_0056;
		IL_00ac:
		object perfOptions2;
		string text2;
		((CpuPriorityModel)perfOptions2).PagePriority = (string)text2;
		return;
		IL_0081:
		object perfOptions3;
		string text3;
		((CpuPriorityModel)perfOptions3).IoPriority = (string)text3;
		perfOptions2 = EditableEntry.PerfOptions;
		DisplayNameModel16 selectedPagePriority = SelectedPagePriority;
		if (selectedPagePriority != null)
		{
			text2 = selectedPagePriority.RegistryValue;
			if (text2 != null)
			{
				goto IL_00ac;
			}
		}
		text2 = string.Empty;
		goto IL_00ac;
		IL_0056:
		perfOptions.CpuPriority = text;
		perfOptions3 = EditableEntry.PerfOptions;
		DisplayNameModel16 selectedIoPriority = SelectedIoPriority;
		if (selectedIoPriority != null)
		{
			text3 = selectedIoPriority.RegistryValue;
			if (text3 != null)
			{
				goto IL_0081;
			}
		}
		text3 = string.Empty;
		goto IL_0081;
	}

	private void CleanupResourcesUInt64(ulong value)
	{
		foreach (MaskModel globalFlagOption in GlobalFlagOptions)
		{
			globalFlagOption.IsChecked = UInt64Helper.IsValidUInt64(value, globalFlagOption.Mask);
		}
	}

	private void ApplyUInt64(ulong value)
	{
		if (EditableEntry?.SilentExit != null)
		{
			bool flag = UInt64Helper.IsValidUInt64(value, 512uL);
			if (EditableEntry.SilentExit.IsEnabled != flag)
			{
				_isEnabled3 = true;
				EditableEntry.SilentExit.IsEnabled = flag;
				_isEnabled3 = false;
				OnPropertyChanged("SilentExit");
			}
		}
	}

	private void RunActionBoolean(bool enabled)
	{
		if (EditableEntry != null)
		{
			ulong valueOrDefault = EditableEntry.GlobalFlag.GetValueOrDefault();
			ulong num = UInt64Helper.CalculateValue(valueOrDefault, 512uL, enabled);
			if (num != valueOrDefault)
			{
				EditableEntry.GlobalFlag = ((num == 0L) ? null : new ulong?(num));
			}
		}
	}

	private static DisplayNameModel16 ResolveDisplayNameModel16(IEnumerable<DisplayNameModel16> items, string text)
	{
		if (!string.IsNullOrWhiteSpace(text))
		{
			DisplayNameModel16 displayNameModel = items.FirstOrDefault((DisplayNameModel16 displayNameMod2) => string.Equals(displayNameMod2.RegistryValue, text, StringComparison.OrdinalIgnoreCase));
			if (displayNameModel != null)
			{
				return displayNameModel;
			}
		}
		return items.FirstOrDefault();
	}

	private void OnPropertyChanged2(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName != "IsChecked" || _isEnabled2 || EditableEntry == null)
		{
			return;
		}
		ulong num = 0uL;
		foreach (MaskModel globalFlagOption in GlobalFlagOptions)
		{
			num |= globalFlagOption.Mask;
		}
		ulong num2 = EditableEntry.GlobalFlag.GetValueOrDefault() & ~num;
		foreach (MaskModel globalFlagOption2 in GlobalFlagOptions)
		{
			num2 = UInt64Helper.CalculateValue(num2, globalFlagOption2.Mask, globalFlagOption2.IsChecked);
		}
		_isEnabled = true;
		EditableEntry.GlobalFlag = ((num2 == 0L) ? null : new ulong?(num2));
		GlobalFlagText = ((num2 == 0L) ? string.Empty : UInt64Helper.FormatText(num2));
		_isEnabled = false;
		SetIsDirty();
	}

	private static bool Matches(ExecutableNameModel executableNameModel, ExecutableNameModel executableNameModel2)
	{
		if (executableNameModel == null && executableNameModel2 == null)
		{
			return true;
		}
		if (executableNameModel != null && executableNameModel2 != null)
		{
			if (string.Equals(executableNameModel.ExecutableName, executableNameModel2.ExecutableName, StringComparison.OrdinalIgnoreCase) && string.Equals(executableNameModel.Debugger, executableNameModel2.Debugger, StringComparison.OrdinalIgnoreCase) && Nullable.Equals(executableNameModel.GlobalFlag, executableNameModel2.GlobalFlag) && executableNameModel.IsFromWow6432Node == executableNameModel2.IsFromWow6432Node && IsValidDepEnableModel(executableNameModel.Mitigations, executableNameModel2.Mitigations) && MatchesIsEnabledModel(executableNameModel.SilentExit, executableNameModel2.SilentExit))
			{
				return MatchesCpuPriorityModel(executableNameModel.PerfOptions, executableNameModel2.PerfOptions);
			}
			return false;
		}
		return false;
	}

	private static bool IsValidDepEnableModel(DepEnableModel depEnableModel, DepEnableModel depEnableModel2)
	{
		if (depEnableModel == null && depEnableModel2 == null)
		{
			return true;
		}
		if (depEnableModel != null && depEnableModel2 != null)
		{
			if (depEnableModel.DepEnable == depEnableModel2.DepEnable && depEnableModel.DepAtlThunkDisable == depEnableModel2.DepAtlThunkDisable && depEnableModel.SehopEnable == depEnableModel2.SehopEnable && depEnableModel.ForceRelocateImages == depEnableModel2.ForceRelocateImages && depEnableModel.BottomUpAslr == depEnableModel2.BottomUpAslr && depEnableModel.HighEntropyAslr == depEnableModel2.HighEntropyAslr && depEnableModel.StrictHandleChecks == depEnableModel2.StrictHandleChecks && depEnableModel.DisableWin32k == depEnableModel2.DisableWin32k && depEnableModel.DisableExtensionPoints == depEnableModel2.DisableExtensionPoints && depEnableModel.DisableDynamicCode == depEnableModel2.DisableDynamicCode && depEnableModel.ControlFlowGuard == depEnableModel2.ControlFlowGuard)
			{
				return depEnableModel.AuditOnly == depEnableModel2.AuditOnly;
			}
			return false;
		}
		return false;
	}

	private static bool MatchesIsEnabledModel(IsEnabledModel isEnabledModel, IsEnabledModel isEnabledModel2)
	{
		if (isEnabledModel == null && isEnabledModel2 == null)
		{
			return true;
		}
		if (isEnabledModel != null && isEnabledModel2 != null)
		{
			if (isEnabledModel.IsEnabled == isEnabledModel2.IsEnabled && isEnabledModel.ReportingMode == isEnabledModel2.ReportingMode && string.Equals(isEnabledModel.MonitorProcess, isEnabledModel2.MonitorProcess, StringComparison.OrdinalIgnoreCase) && string.Equals(isEnabledModel.Debugger, isEnabledModel2.Debugger, StringComparison.OrdinalIgnoreCase) && isEnabledModel.TimeoutSeconds == isEnabledModel2.TimeoutSeconds)
			{
				return string.Equals(isEnabledModel.DumpFolder, isEnabledModel2.DumpFolder, StringComparison.OrdinalIgnoreCase);
			}
			return false;
		}
		return false;
	}

	private static bool MatchesCpuPriorityModel(CpuPriorityModel cpuPriorityModel, CpuPriorityModel cpuPriorityModel2)
	{
		if (cpuPriorityModel == null && cpuPriorityModel2 == null)
		{
			return true;
		}
		if (cpuPriorityModel != null && cpuPriorityModel2 != null)
		{
			if (string.Equals(cpuPriorityModel.CpuPriority, cpuPriorityModel2.CpuPriority, StringComparison.OrdinalIgnoreCase) && string.Equals(cpuPriorityModel.IoPriority, cpuPriorityModel2.IoPriority, StringComparison.OrdinalIgnoreCase))
			{
				return string.Equals(cpuPriorityModel.PagePriority, cpuPriorityModel2.PagePriority, StringComparison.OrdinalIgnoreCase);
			}
			return false;
		}
		return false;
	}

	private ExecutableNameModel GetExecutableNameModel2()
	{
		return new ExecutableNameModel
		{
			ExecutableName = string.Empty,
			Debugger = string.Empty,
			Mitigations = new DepEnableModel(),
			SilentExit = new IsEnabledModel(),
			PerfOptions = new CpuPriorityModel()
		};
	}

	private string GetText2()
	{
		if (EditableEntry != null)
		{
			return "taskkill.exe";
		}
		return string.Empty;
	}

	private string GetText3()
	{
		ExecutableNameModel editableEntry = EditableEntry;
		object obj;
		if (editableEntry != null)
		{
			obj = editableEntry.ExecutableName;
			if (obj != null)
			{
				goto IL_001c;
			}
		}
		obj = "<exe>";
		goto IL_001c;
		IL_001c:
		string text = (string)obj;
		return "%ProgramFiles%\\BoosterX\\Tools\\IfeoLogger.exe --log \"" + text + "\"";
	}

	internal static void BuildTextString(string value, string text, string text2, ref LocalClosure localClosure)
	{
		if (!string.Equals(text ?? string.Empty, text2 ?? string.Empty, StringComparison.OrdinalIgnoreCase))
		{
			localClosure.Builder.AppendLine(LocalizationService.GetString(value) + ":");
			localClosure.Builder.AppendLine(string.Format(LocalizationService.GetString("IFEO_PreviewDiffOriginal"), text2));
			localClosure.Builder.AppendLine(string.Format(LocalizationService.GetString("IFEO_PreviewDiffCurrent"), text));
		}
	}

	internal static string FormatText(bool enabled)
	{
		if (!enabled)
		{
			return LocalizationService.GetString("Off");
		}
		return LocalizationService.GetString("On");
	}
}
