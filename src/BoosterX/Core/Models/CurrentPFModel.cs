using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using BoosterX.Modules.AppFeatures.Modules.GameReadyX;
using BoosterX.Modules.AppFeatures.Modules.GameReadyX.Modules.PagefileChecker;
using BoosterX.Modules.Common.Utils.UI;
using Material.Icons;

namespace BoosterX.Core;

public sealed class CurrentPFModel : ObservableViewModelBase
{
	public sealed class LetterItem
	{
		public string Letter { get; set; }

		public string Details { get; set; }

		public string Notice { get; set; }

		public SolidColorBrush NoticeColor => VisualUtils.yellowColor;
	}

	private readonly Func<string, string> _factory;

	public string CurrentPF { get; private set; } = "-";


	public SolidColorBrush CurrentPFColor { get; private set; } = VisualUtils.yellowColor;


	public string CurrentPFExistency { get; private set; } = "-";


	public SolidColorBrush CurrentPFExistsColor { get; private set; } = VisualUtils.yellowColor;


	public string CurrentPFFreeSpace { get; private set; } = "-";


	public SolidColorBrush CurrentPFFreeSpacesColor => Brushes.White;

	public Visibility PageFileNotSetWarnVisibility => Visibility.Collapsed;

	public Visibility FreeSpaceOnDisksWarnVisibility => Visibility.Collapsed;

	public string PFRecomendationText { get; private set; }

	public string MemoryDetails { get; private set; }

	public string HeaderText { get; private set; }

	public SolidColorBrush HeaderColor { get; private set; } = VisualUtils.mainColor;


	public MaterialIconKind HeaderIcon { get; private set; } = MaterialIconKind.InformationOutline;


	public bool HasProblem { get; private set; }

	public bool IsBusy { get; private set; }

	public Visibility EnableButtonVisibility
	{
		get
		{
			if (!IsBusy && HasProblem)
			{
				return Visibility.Visible;
			}
			return Visibility.Collapsed;
		}
	}

	public string StatusText { get; private set; }

	public SolidColorBrush StatusColor => VisualUtils.redColor;

	public double StatusOpacity => (!string.IsNullOrEmpty(StatusText)) ? 1 : 0;

	public ICommand EnableCmd { get; }

	public ICommand RefreshCommand { get; }

	public ObservableCollection<LetterItem> Disks { get; } = new ObservableCollection<LetterItem>();


	public CurrentPFModel(PagefileCheckerUc pagefileCheckerUc)
		: this(LocalizationService.GetString)
	{
	}

	internal CurrentPFModel(Func<string, string> selector)
	{
		_factory = selector;
		HeaderText = _factory("PageFileDiagnosticLoading");
		EnableCmd = new RelayCommand(ExecuteEnableCmd, CanExecuteEnableCmd);
		RefreshCommand = new RelayCommand(ExecuteRefresh, CanExecuteRefresh);
	}

	public async Task RefreshAsync()
	{
		if (IsBusy)
		{
			return;
		}
		IsBusy = true;
		HeaderText = _factory("PageFileDiagnosticLoading");
		HeaderColor = VisualUtils.mainColor;
		HeaderIcon = MaterialIconKind.InformationOutline;
		StatusText = null;
		RunAction2();
		try
		{
			ResetState(await Task.Run((Func<WmiQueryHelper8.DisksItem>)WmiQueryHelper8.QueryWmi));
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("Failed to load page file diagnostics", exception);
			ResetState(new WmiQueryHelper8.DisksItem());
		}
		finally
		{
			IsBusy = false;
			RunAction2();
		}
	}

	internal void ResetState(WmiQueryHelper8.DisksItem disksItem)
	{
		HealthyModeEntry healthyModeEntry = GameReadyXHelper.ResolveHealthyModeEntry(disksItem);
		HasProblem = healthyModeEntry.Validate();
		HeaderText = _factory("PageFileDiagnostic" + healthyModeEntry.GetHealthyMode());
		HeaderColor = healthyModeEntry.GetHealthyMode() switch
		{
			HealthyMode.Problem => VisualUtils.redColor, 
			HealthyMode.Healthy => VisualUtils.greenColor2, 
			_ => VisualUtils.yellowColor, 
		};
		HeaderIcon = ((healthyModeEntry.GetHealthyMode() == HealthyMode.Healthy) ? MaterialIconKind.ThumbUp : MaterialIconKind.InformationOutline);
		Func<string, string> factory = _factory;
		bool? nullable = disksItem.GetNullable();
		string arg = ((!nullable.HasValue) ? "PageFileDiagnosticUnknownMode" : ((!nullable.GetValueOrDefault()) ? "PageFileDiagnosticCustom" : "PageFileDiagnosticAuto"));
		CurrentPF = factory(arg);
		CurrentPFColor = (disksItem.GetNullable().HasValue ? VisualUtils.greenColor2 : VisualUtils.yellowColor);
		List<string> list = disksItem.GetList()?.Select((WmiQueryHelper8.PathItem pathItem9) => Path.GetPathRoot(pathItem9.Path)?.TrimEnd('\\')).Where((string value10) => !string.IsNullOrWhiteSpace(value10)).Distinct(StringComparer.OrdinalIgnoreCase)
			.ToList();
		CurrentPFExistency = ((list == null) ? "-" : ((list.Count == 0) ? _factory("Absent") : string.Join(", ", list)));
		CurrentPFExistsColor = ((list == null) ? VisualUtils.yellowColor : ((list.Count == 0) ? VisualUtils.redColor : VisualUtils.greenColor2));
		List<WmiQueryHelper8.NameItem> list2 = disksItem.Disks?.GroupBy((WmiQueryHelper8.NameItem nameItem11) => nameItem11.Name, StringComparer.OrdinalIgnoreCase).Select((IGrouping<string, WmiQueryHelper8.NameItem> grouping12) => grouping12.First()).ToList();
		List<WmiQueryHelper8.NameItem> list3 = list2?.Where((WmiQueryHelper8.NameItem nameItem19) => list?.Contains(nameItem19.Name, StringComparer.OrdinalIgnoreCase) ?? false).ToList();
		List<string> list4 = list;
		CurrentPFFreeSpace = ((list4 == null || list4.Count <= 0 || list3?.Count != list.Count || !list3.All((WmiQueryHelper8.NameItem nameItem13) => nameItem13.GetNumber() >= 0L)) ? "-" : FormatText(list3.Sum((WmiQueryHelper8.NameItem nameItem14) => nameItem14.GetNumber())));
		PFRecomendationText = string.Join(Environment.NewLine, healthyModeEntry.GetList().Select((CoreItem37 coreItem3720) => string.Format(_factory(coreItem3720.GetText()), coreItem3720.GetReadOnlyList().ToArray())));
		MemoryDetails = ((!disksItem.GetNullable2().HasValue || !(disksItem.GetNullable3() > 0L)) ? _factory("PageFileDiagnosticMemoryUnavailable") : string.Format(_factory("PageFileDiagnosticMemoryFormat"), FormatText(disksItem.GetNullable2().Value), FormatText(disksItem.GetNullable3().Value), FormatText(Math.Max(0L, disksItem.GetNullable3().Value - disksItem.GetNullable2().Value)), disksItem.GetNullable4().HasValue ? FormatText(disksItem.GetNullable4().Value) : "-"));
		MemoryDetails = MemoryDetails + Environment.NewLine + _factory("PageFileDiagnosticGrowthInfo");
		Disks.Clear();
		if (list2 != null)
		{
			foreach (WmiQueryHelper8.NameItem nameItem20 in list2)
			{
				List<WmiQueryHelper8.PathItem> list5 = disksItem.GetList()?.Where((WmiQueryHelper8.PathItem pathItem4) => string.Equals(Path.GetPathRoot(pathItem4.Path)?.TrimEnd('\\'), nameItem20.Name, StringComparison.OrdinalIgnoreCase)).ToList();
				bool flag = list5 != null && list5.Count > 0;
				bool flag2 = healthyModeEntry.GetHashSet().Contains(nameItem20.Name);
				string text = string.Format(_factory("PageFileDiagnosticDiskFormat"), (nameItem20.GetNumber() >= 0L) ? FormatText(nameItem20.GetNumber()) : "-", (nameItem20.GetNumber2() <= 0L || nameItem20.GetNumber() < 0L) ? "-" : ((double)nameItem20.GetNumber() * 100.0 / (double)nameItem20.GetNumber2()).ToString("0.#"));
				text = text + Environment.NewLine + ((list5 == null) ? _factory("PageFileDiagnosticUnavailable") : ((!flag) ? _factory("PageFileDiagnosticNotOnDisk") : string.Format(_factory("PageFileDiagnosticUsageFormat"), FormatText(list5.Sum((WmiQueryHelper8.PathItem pathItem15) => pathItem15.GetNumber())), FormatText(list5.Sum((WmiQueryHelper8.PathItem pathItem16) => pathItem16.GetNumber2())), FormatText(list5.Sum((WmiQueryHelper8.PathItem pathItem17) => pathItem17.GetNumber3())))));
				Disks.Add(new LetterItem
				{
					Letter = nameItem20.Name,
					Details = text,
					Notice = (flag2 ? _factory("PageFileDiagnosticLowDiskNotice") : null)
				});
			}
		}
		RunAction2();
	}

	private string FormatText(long value)
	{
		return string.Format(_factory("GigabytesFormat"), Math.Round((double)value / 1073741824.0, 1));
	}

	private void EnableCmd2()
	{
		try
		{
			Process.Start(new ProcessStartInfo(Path.Combine(Environment.SystemDirectory, "SystemPropertiesAdvanced.exe"))
			{
				UseShellExecute = true
			});
			StatusText = null;
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("Failed to open Windows page file settings", exception);
			StatusText = _factory("PageFileDiagnosticSettingsError");
		}
		RunAction2();
	}

	private void RunAction2()
	{
		OnPropertyChanged(string.Empty);
		OnPropertyChanged("HasProblem");
		CommandManager.InvalidateRequerySuggested();
	}

	private void ExecuteEnableCmd(object value)
	{
		EnableCmd2();
	}

	private bool CanExecuteEnableCmd(object value)
	{
		return !IsBusy;
	}

	private async void ExecuteRefresh(object value)
	{
		await RefreshAsync();
	}

	private bool CanExecuteRefresh(object value)
	{
		return !IsBusy;
	}
}
