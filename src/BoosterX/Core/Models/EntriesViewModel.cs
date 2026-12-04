using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Threading;
using System.Windows.Data;
using BoosterX.UI;

namespace BoosterX.Core;

public sealed class EntriesViewModel : ObservableViewModelBase
{
	private readonly ObservableCollection<ExecutableNameModel> _entries = new ObservableCollection<ExecutableNameModel>();

	private readonly ICollectionView _entriesView;

	private string _searchText;

	private ExecutableNameModel _selectedEntry;

	private bool _hideDefaultExecutables;

	private EventHandler<ExecutableNameModel> _eventHandler;

	public ICollectionView EntriesView => _entriesView;

	public ObservableCollection<ExecutableNameModel> Entries => _entries;

	public ObservableCollection<string> DefaultExecutables { get; } = new ObservableCollection<string>();


	public string SearchText
	{
		get
		{
			return _searchText;
		}
		set
		{
			if (SetProperty(ref _searchText, value, "SearchText", null, Array.Empty<string>()))
			{
				_entriesView.Refresh();
			}
		}
	}

	public ExecutableNameModel SelectedEntry
	{
		get
		{
			return _selectedEntry;
		}
		set
		{
			if (SetProperty(ref _selectedEntry, value, "SelectedEntry", null, Array.Empty<string>()))
			{
				_eventHandler?.Invoke(this, value);
			}
		}
	}

	public bool HideDefaultExecutables
	{
		get
		{
			return _hideDefaultExecutables;
		}
		set
		{
			if (SetProperty(ref _hideDefaultExecutables, value, "HideDefaultExecutables", null, Array.Empty<string>()))
			{
				_entriesView.Refresh();
			}
		}
	}

	public RelayCommand ToggleHideDefaultExecutablesCommand { get; }

	public EntriesViewModel()
	{
		_entriesView = CollectionViewSource.GetDefaultView(_entries);
		_entriesView.Filter = Validate2;
		DefaultExecutables.CollectionChanged += OnNotifyCollectionChanged;
		ToggleHideDefaultExecutablesCommand = new RelayCommand(RunAction2);
		AddEntry();
		SearchText = string.Empty;
	}

	private void AddEntry()
	{
		DefaultExecutables.Add("{ApplicationVerifierGlobalSettings}");
		DefaultExecutables.Add("ADR.exe");
		DefaultExecutables.Add("'AggregatorHost.exe'");
		DefaultExecutables.Add("BitlockerTool.exe");
		DefaultExecutables.Add("'CompatTelRunner.exe'");
		DefaultExecutables.Add("Defrag.exe");
		DefaultExecutables.Add("Defrager.exe");
		DefaultExecutables.Add("'DeviceCensus.exe'");
		DefaultExecutables.Add("DupFiles.exe");
		DefaultExecutables.Add("ExtExport.exe");
		DefaultExecutables.Add("GoogleUpdate.exe");
		DefaultExecutables.Add("LSASS.exe");
		DefaultExecutables.Add("MRT.exe");
		DefaultExecutables.Add("MicrosoftEdgeUpdate.exe");
		DefaultExecutables.Add("MsMpEng.exe");
		DefaultExecutables.Add("MsSense.exe");
		DefaultExecutables.Add("PartAssist.exe");
		DefaultExecutables.Add("PresentationHost.exe");
		DefaultExecutables.Add("PrintDialog.exe");
		DefaultExecutables.Add("PrintIsolationHost.exe");
		DefaultExecutables.Add("SystemSettings.exe");
		DefaultExecutables.Add("UninstallFB.exe");
		DefaultExecutables.Add("VBoxHeadless.exe");
		DefaultExecutables.Add("VBoxNetDHCP.exe");
		DefaultExecutables.Add("VirtualBox.exe");
		DefaultExecutables.Add("VirtualBoxVM.exe");
		DefaultExecutables.Add("Wintogo.exe");
		DefaultExecutables.Add("appverif.exe");
		DefaultExecutables.Add("clview.exe");
		DefaultExecutables.Add("dismhost.exe");
		DefaultExecutables.Add("eucloneserver.exe");
		DefaultExecutables.Add("excel.exe");
		DefaultExecutables.Add("excelcnv.exe");
		DefaultExecutables.Add("graph.exe");
		DefaultExecutables.Add("ida.exe");
		DefaultExecutables.Add("idat.exe");
		DefaultExecutables.Add("ie4uinit.exe");
		DefaultExecutables.Add("ieUnatt.exe");
		DefaultExecutables.Add("ieinstal.exe");
		DefaultExecutables.Add("ielowutil.exe");
		DefaultExecutables.Add("iexplore.exe");
		DefaultExecutables.Add("mobsync.exe");
		DefaultExecutables.Add("mscorsvw.exe");
		DefaultExecutables.Add("msfeedssync.exe");
		DefaultExecutables.Add("mshta.exe");
		DefaultExecutables.Add("msoadfsb.exe");
		DefaultExecutables.Add("msoasb.exe");
		DefaultExecutables.Add("msohtmed.exe");
		DefaultExecutables.Add("msosrec.exe");
		DefaultExecutables.Add("msoxmled.exe");
		DefaultExecutables.Add("msqry32.exe");
		DefaultExecutables.Add("ngen.exe");
		DefaultExecutables.Add("ngentask.exe");
		DefaultExecutables.Add("notepad.exe");
		DefaultExecutables.Add("runtimebroker.exe");
		DefaultExecutables.Add("splwow64.exe");
		DefaultExecutables.Add("spoolsv.exe");
		DefaultExecutables.Add("svchost.exe");
		DefaultExecutables.Add("taskmgr.exe");
		DefaultExecutables.Add("windows10universal.exe");
		DefaultExecutables.Add("wpr.exe");
		DefaultExecutables.Add("wprui.exe");
		DefaultExecutables.Add("wordconv.exe");
		DefaultExecutables.Add("winword.exe");
		DefaultExecutables.Add("setlang.exe");
		DefaultExecutables.Add("selfcert.exe");
		DefaultExecutables.Add("sdxhelper.exe");
		DefaultExecutables.Add("powerpnt.exe");
		DefaultExecutables.Add("orgchart.exe");
	}

	public void Subscribe(EventHandler<ExecutableNameModel> eventHandler)
	{
		EventHandler<ExecutableNameModel> eventHandler2 = _eventHandler;
		EventHandler<ExecutableNameModel> eventHandler3;
		do
		{
			eventHandler3 = eventHandler2;
			EventHandler<ExecutableNameModel> value = (EventHandler<ExecutableNameModel>)Delegate.Combine(eventHandler3, eventHandler);
			eventHandler2 = Interlocked.CompareExchange(ref _eventHandler, value, eventHandler3);
		}
		while ((object)eventHandler2 != eventHandler3);
	}

	public void Unsubscribe(EventHandler<ExecutableNameModel> eventHandler)
	{
		EventHandler<ExecutableNameModel> eventHandler2 = _eventHandler;
		EventHandler<ExecutableNameModel> eventHandler3;
		do
		{
			eventHandler3 = eventHandler2;
			EventHandler<ExecutableNameModel> value = (EventHandler<ExecutableNameModel>)Delegate.Remove(eventHandler3, eventHandler);
			eventHandler2 = Interlocked.CompareExchange(ref _eventHandler, value, eventHandler3);
		}
		while ((object)eventHandler2 != eventHandler3);
	}

	public void ResetState(IEnumerable<ExecutableNameModel> items)
	{
		_entries.Clear();
		if (items == null)
		{
			return;
		}
		foreach (ExecutableNameModel item in items.OrderBy((ExecutableNameModel executableName5) => executableName5.ExecutableName, StringComparer.OrdinalIgnoreCase))
		{
			_entries.Add(item.GetExecutableNameModel());
		}
		_entriesView.Refresh();
	}

	public void AddEntryExecutableNameModel(ExecutableNameModel executableNameModel)
	{
		ExecutableNameModel executableNameModel2 = CreateExecutableNameModel(executableNameModel.ExecutableName, executableNameModel.IsFromWow6432Node);
		if (executableNameModel2 == null)
		{
			_entries.Add(executableNameModel.GetExecutableNameModel());
		}
		else
		{
			executableNameModel2.ApplyExecutableNameModel(executableNameModel);
		}
		_entriesView.Refresh();
	}

	public void RemoveEntry(string value, bool flag)
	{
		ExecutableNameModel executableNameModel = CreateExecutableNameModel(value, flag);
		if (executableNameModel != null)
		{
			_entries.Remove(executableNameModel);
		}
	}

	public ExecutableNameModel CreateExecutableNameModel(string value, bool flag)
	{
		return _entries.FirstOrDefault((ExecutableNameModel executableName2) => string.Equals(executableName2.ExecutableName, value, StringComparison.OrdinalIgnoreCase) && executableName2.IsFromWow6432Node == flag);
	}

	public ExecutableNameModel ResolveExecutableNameModel(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return null;
		}
		return CreateExecutableNameModel(value, flag: false) ?? CreateExecutableNameModel(value, flag: true);
	}

	private bool Validate2(object value)
	{
		if (!(value is ExecutableNameModel executableNameModel))
		{
			return false;
		}
		if (executableNameModel.IsFromWow6432Node && IsValidExecutableNameModel(executableNameModel))
		{
			return false;
		}
		if (HideDefaultExecutables && ValidateString(executableNameModel.ExecutableName))
		{
			return false;
		}
		if (string.IsNullOrWhiteSpace(SearchText))
		{
			return true;
		}
		string executableName = executableNameModel.ExecutableName;
		if (executableName == null)
		{
			return false;
		}
		return executableName.IndexOf(SearchText, StringComparison.OrdinalIgnoreCase) >= 0;
	}

	private bool ValidateString(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return false;
		}
		return DefaultExecutables.Any((string value7) => string.Equals(value7, value, StringComparison.OrdinalIgnoreCase));
	}

	private bool IsValidExecutableNameModel(ExecutableNameModel executableNameModel)
	{
		if (executableNameModel == null)
		{
			return false;
		}
		return _entries.Any((ExecutableNameModel executableName9) => !executableName9.IsFromWow6432Node && executableName9 != executableNameModel && string.Equals(executableName9.ExecutableName, executableNameModel.ExecutableName, StringComparison.OrdinalIgnoreCase));
	}

	private void OnNotifyCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		_entriesView.Refresh();
	}

	private void RunAction2(object value)
	{
		if (value is bool hideDefaultExecutables)
		{
			HideDefaultExecutables = hideDefaultExecutables;
		}
		else if (value is bool hideDefaultExecutables2)
		{
			HideDefaultExecutables = hideDefaultExecutables2;
		}
		else
		{
			HideDefaultExecutables = !HideDefaultExecutables;
		}
	}
}
