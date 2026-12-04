using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using BoosterX.Core;
using BoosterX.Modules.Common.Utils.UI;

namespace BoosterX.Modules.Common.Utils.GameFinder;

internal sealed class GroupsModel : ObservableViewModelBase
{
	private readonly SystemManagerService _systemManagerService = new SystemManagerService();

	private Int64Handler2 _installationSummary;

	private string _shortcutName = "Steam Strip";

	private string _text2;

	public ObservableCollection<OptionsModel> Groups { get; }

	public ObservableCollection<DescriptionModel2> Options { get; }

	public RelayCommand OptimalCommand { get; }

	public RelayCommand MaximumCommand { get; }

	public RelayCommand RefreshCommand { get; }

	public RelayCommand CreateCommand { get; }

	public string ShortcutName
	{
		get
		{
			return _shortcutName;
		}
		set
		{
			if (SetProperty(ref _shortcutName, value, "ShortcutName", null, Array.Empty<string>()))
			{
				RunAction2();
			}
		}
	}

	public string Arguments => string.Join(" ", Options.Select((DescriptionModel2 descriptionMod6) => descriptionMod6.GetText()).Where((string value7) => !string.IsNullOrWhiteSpace(value7)));

	public string InstallationSummary
	{
		get
		{
			Int64Handler2 installationSummary = _installationSummary;
			if (installationSummary == null || !installationSummary.Validate())
			{
				return LocalizationService.GetString("SteamOptimizationNotFound");
			}
			string @string = LocalizationService.GetString("SteamLauncherInstallation");
			string text = _installationSummary.GetText3();
			long? nullable = _installationSummary.GetNullable();
			object obj;
			if (nullable.HasValue)
			{
				obj = nullable.GetValueOrDefault().ToString(CultureInfo.InvariantCulture);
				if (obj != null)
				{
					goto IL_006c;
				}
			}
			obj = "?";
			goto IL_006c;
			IL_006c:
			return string.Format(@string, text, obj, _installationSummary.GetText2());
		}
	}

	public string CommandPreview
	{
		get
		{
			Int64Handler2 installationSummary = _installationSummary;
			object obj;
			if (installationSummary != null)
			{
				obj = installationSummary.GetText2();
				if (obj != null)
				{
					goto IL_001b;
				}
			}
			obj = "steam.exe";
			goto IL_001b;
			IL_001b:
			string text = (string)obj;
			if (!string.IsNullOrEmpty(Arguments))
			{
				return "\"" + text + "\" " + Arguments;
			}
			return "\"" + text + "\"";
		}
	}

	public string FeedbackMessage
	{
		get
		{
			if (!CanCreate)
			{
				return GetText();
			}
			return GetText2();
		}
	}

	public Brush FeedbackForeground
	{
		get
		{
			if (!CanCreate)
			{
				return VisualUtils.yellowColor;
			}
			return Brushes.White;
		}
	}

	public Visibility FeedbackVisibility
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(FeedbackMessage))
			{
				return Visibility.Visible;
			}
			return Visibility.Collapsed;
		}
	}

	public bool CanCreate
	{
		get
		{
			Int64Handler2 installationSummary = _installationSummary;
			if (installationSummary != null && installationSummary.Validate() && _systemManagerService.ResolveCoreController27(ShortcutName).GetFlag())
			{
				return _systemManagerService.MatchPattern(Arguments).GetFlag();
			}
			return false;
		}
	}

	internal GroupsModel()
	{
		Options = new ObservableCollection<DescriptionModel2>(SteamLauncherOptionsCatalog.GetMaterialIconKindManager2().Where((MaterialIconKindManager2 materialIconKi3) => materialIconKi3.Validate2()).Select(CreateDescriptionModel2));
		Groups = new ObservableCollection<OptionsModel>(Options.GroupBy((DescriptionModel2 descriptionMod4) => descriptionMod4.GetMaterialIconKindManager2().GetText3()).Select((IGrouping<string, DescriptionModel2> grouping5) => new OptionsModel(LocalizationService.GetString(grouping5.Key), grouping5)));
		OptimalCommand = new RelayCommand(ExecuteOptimal, CanExecuteOptimal);
		MaximumCommand = new RelayCommand(ExecuteMaximum, CanExecuteMaximum);
		RefreshCommand = new RelayCommand(ExecuteRefresh);
		CreateCommand = new RelayCommand(ExecuteCreate, CanExecuteCreate);
	}

	private string GetText()
	{
		Int64Handler2 installationSummary = _installationSummary;
		if (installationSummary == null || !installationSummary.Validate())
		{
			return LocalizationService.GetString("SteamOptimizationNotFound");
		}
		CoreController27 coreController = _systemManagerService.ResolveCoreController27(ShortcutName);
		if (coreController.GetFlag())
		{
			coreController = _systemManagerService.MatchPattern(Arguments);
		}
		if (!coreController.GetFlag())
		{
			return FormatText(coreController.GetText(), coreController.GetText2());
		}
		return string.Empty;
	}

	private string GetText2()
	{
		return _text2;
	}

	private void RunActionString(string value)
	{
		SetProperty(ref _text2, value, "StatusMessage", RunAction3, Array.Empty<string>());
	}

	internal void CleanupResources(Int64Handler2 int64Handler2)
	{
		_installationSummary = int64Handler2;
		foreach (DescriptionModel2 option in Options)
		{
			option.ApplyInt64Handler2(int64Handler2);
		}
		Refresh();
		RunActionString(new string[1] { "InstallationSummary" });
	}

	private void Optimal(bool enabled)
	{
		foreach (DescriptionModel2 option in Options)
		{
			option.RunActionBoolean(enabled);
		}
		RunActionString(null);
		RunAction2();
	}

	private void Refresh()
	{
		foreach (DescriptionModel2 option in Options)
		{
			option.RunAction2();
		}
		RunActionString(null);
		RunAction2();
	}

	private void Create()
	{
		CoreController35 coreController = _systemManagerService.ResolveCoreController35(_installationSummary, ShortcutName, Arguments);
		RunActionString(coreController.GetFlag() ? string.Format(LocalizationService.GetString("SteamLauncherCreated"), coreController.GetText()) : FormatText(coreController.GetText2(), coreController.GetText3()));
		RunActionString(new string[1] { "CanCreate" });
	}

	private void RunAction2()
	{
		RunActionString(null);
		RunActionString(new string[6] { "Arguments", "CommandPreview", "FeedbackMessage", "FeedbackForeground", "FeedbackVisibility", "CanCreate" });
		CommandManager.InvalidateRequerySuggested();
	}

	private static string FormatText(string value, string text)
	{
		string @string = LocalizationService.GetString(value ?? "SteamLauncherCreateFailed");
		if (text != null)
		{
			return string.Format(@string, text);
		}
		return @string;
	}

	private DescriptionModel2 CreateDescriptionModel2(MaterialIconKindManager2 materialIconKindManager2)
	{
		return new DescriptionModel2(materialIconKindManager2, RunAction2);
	}

	private void ExecuteOptimal(object value)
	{
		Optimal(enabled: false);
	}

	private bool CanExecuteOptimal(object value)
	{
		return Options.Count > 0;
	}

	private void ExecuteMaximum(object value)
	{
		Optimal(enabled: true);
	}

	private bool CanExecuteMaximum(object value)
	{
		return Options.Count > 0;
	}

	private void ExecuteRefresh(object value)
	{
		Refresh();
	}

	private void ExecuteCreate(object value)
	{
		Create();
	}

	private bool CanExecuteCreate(object value)
	{
		return CanCreate;
	}

	private void RunAction3()
	{
		RunActionString(new string[3] { "FeedbackMessage", "FeedbackForeground", "FeedbackVisibility" });
	}
}
