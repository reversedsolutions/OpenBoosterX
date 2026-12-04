using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using BoosterX.Core;
using BoosterX.Modules.Common.Utils.GameFinder;

namespace BoosterX.Modules.AppFeatures.Modules.Steam;

internal sealed class SteamoptimizationViewModel : ObservableViewModelBase
{
	private readonly BoosterX.Modules.Common.Utils.GameFinder.SteamService _steamService = new BoosterX.Modules.Common.Utils.GameFinder.SteamService();

	private Int64Handler2Manager _accountSelectionVisibility;

	private bool _isBusy;

	private bool _isSettingsSelected = true;

	private string _statusMessage;

	private NameModel22 _selectedAccount;

	public ObservableCollection<SettingsModel> Groups { get; } = new ObservableCollection<SettingsModel>();


	public ObservableCollection<BoosterX.Modules.Common.Utils.GameFinder.DescriptionModel> Settings { get; } = new ObservableCollection<BoosterX.Modules.Common.Utils.GameFinder.DescriptionModel>();


	public ObservableCollection<NameModel22> Accounts { get; } = new ObservableCollection<NameModel22>();


	public GroupsModel Launcher { get; } = new GroupsModel();


	public RelayCommand ApplyCommand { get; }

	public RelayCommand RefreshCommand { get; }

	public RelayCommand DefaultCommand { get; }

	public RelayCommand OptimalCommand { get; }

	public RelayCommand MaximumCommand { get; }

	public bool IsSettingsSelected
	{
		get
		{
			return _isSettingsSelected;
		}
		set
		{
			SetProperty(ref _isSettingsSelected, value, "IsSettingsSelected", null, Array.Empty<string>());
		}
	}

	public bool IsLauncherSelected
	{
		get
		{
			return !_isSettingsSelected;
		}
		set
		{
			if (value)
			{
				IsSettingsSelected = false;
			}
		}
	}

	public Visibility EmptyVisibility
	{
		get
		{
			if (Settings.Count != 0)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility SettingsListVisibility
	{
		get
		{
			if (Settings.Count != 0)
			{
				return Visibility.Visible;
			}
			return Visibility.Collapsed;
		}
	}

	public Visibility AccountSelectionVisibility
	{
		get
		{
			Int64Handler2Manager accountSelectionVisibility = _accountSelectionVisibility;
			if (accountSelectionVisibility == null || accountSelectionVisibility.GetList().Count <= 1)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public NameModel22 SelectedAccount
	{
		get
		{
			return _selectedAccount;
		}
		set
		{
			if (!SetProperty(ref _selectedAccount, value, "SelectedAccount", null, Array.Empty<string>()))
			{
				return;
			}
			foreach (BoosterX.Modules.Common.Utils.GameFinder.DescriptionModel setting in Settings)
			{
				setting.RunActionString(value?.GetText());
			}
			StatusMessage = (CanApply ? LocalizationService.GetString("SteamOptimizationPendingChanges") : GetText());
		}
	}

	public bool IsBusy
	{
		get
		{
			return _isBusy;
		}
		private set
		{
			if (SetProperty(ref _isBusy, value, "IsBusy", null, new string[1] { "CanApply" }))
			{
				CommandManager.InvalidateRequerySuggested();
			}
		}
	}

	public bool CanApply
	{
		get
		{
			if (!IsBusy)
			{
				Int64Handler2Manager accountSelectionVisibility = _accountSelectionVisibility;
				if (accountSelectionVisibility != null && (accountSelectionVisibility.GetInt64Handler2()?.Validate()).GetValueOrDefault())
				{
					return Settings.Any((BoosterX.Modules.Common.Utils.GameFinder.DescriptionModel descriptionMod7) => descriptionMod7.HasPendingChanges);
				}
			}
			return false;
		}
	}

	public string StatusMessage
	{
		get
		{
			return _statusMessage;
		}
		private set
		{
			SetProperty(ref _statusMessage, value, "StatusMessage", null, Array.Empty<string>());
		}
	}

	internal SteamoptimizationViewModel()
	{
		ApplyCommand = new RelayCommand(ExecuteApply, CanExecuteApply);
		RefreshCommand = new RelayCommand(ExecuteRefresh, CanExecuteRefresh);
		DefaultCommand = new RelayCommand(ExecuteDefault, CanExecuteDefault);
		OptimalCommand = new RelayCommand(ExecuteOptimal, CanExecuteOptimal);
		MaximumCommand = new RelayCommand(ExecuteMaximum, CanExecuteMaximum);
		Refresh();
	}

	private void Refresh()
	{
		IsBusy = true;
		try
		{
			string value = SelectedAccount?.GetText();
			_accountSelectionVisibility = _steamService.GetInt64Handler2Manager();
			Launcher.CleanupResources(_accountSelectionVisibility.GetInt64Handler2());
			ResetState(value);
			ResetState2();
			StatusMessage = GetText();
			RunActionString(new string[4] { "EmptyVisibility", "SettingsListVisibility", "AccountSelectionVisibility", "CanApply" });
		}
		finally
		{
			IsBusy = false;
		}
	}

	private void ResetState(string value)
	{
		Accounts.Clear();
		Accounts.Add(new NameModel22(null, LocalizationService.GetString("SteamOptimizationAllAccounts")));
		if (_accountSelectionVisibility != null)
		{
			foreach (DictionaryManager6 item in _accountSelectionVisibility.GetList())
			{
				Accounts.Add(new NameModel22(item.GetText(), string.IsNullOrWhiteSpace(item.GetText2()) ? LocalizationService.GetString("SteamOptimizationUnnamedAccount") : item.GetText2()));
			}
		}
		_selectedAccount = Accounts.FirstOrDefault((NameModel22 nameModel2213) => string.Equals(nameModel2213.GetText(), value, StringComparison.OrdinalIgnoreCase)) ?? Accounts[0];
		RunActionString(new string[1] { "SelectedAccount" });
	}

	private void ResetState2()
	{
		Settings.Clear();
		Groups.Clear();
		Int64Handler2Manager accountSelectionVisibility = _accountSelectionVisibility;
		if (accountSelectionVisibility == null || !(accountSelectionVisibility.GetInt64Handler2()?.Validate()).GetValueOrDefault())
		{
			return;
		}
		foreach (MaterialIconKindManager item in SteamLibrarySettingsCatalog.GetMaterialIconKindManager().Where(ContainsItem))
		{
			BoosterX.Modules.Common.Utils.GameFinder.DescriptionModel descriptionModel = new BoosterX.Modules.Common.Utils.GameFinder.DescriptionModel(item, _accountSelectionVisibility, SetStatusMessage);
			descriptionModel.RunActionString(SelectedAccount?.GetText());
			Settings.Add(descriptionModel);
		}
		foreach (IGrouping<string, BoosterX.Modules.Common.Utils.GameFinder.DescriptionModel> item2 in Settings.GroupBy((BoosterX.Modules.Common.Utils.GameFinder.DescriptionModel descriptionMod8) => descriptionMod8.GetMaterialIconKindManager().GetText3()))
		{
			Groups.Add(new SettingsModel(LocalizationService.GetString(item2.Key), item2));
		}
	}

	private void Default(OptimalMode optimalMode)
	{
		if (Settings.Count == 0)
		{
			return;
		}
		Dictionary<string, Dictionary<string, ExistsModel>> dictionary = ResolveDictionary(optimalMode);
		foreach (BoosterX.Modules.Common.Utils.GameFinder.DescriptionModel setting in Settings)
		{
			setting.ApplyDictionary(dictionary[setting.GetMaterialIconKindManager().GetText()], SelectedAccount?.GetText());
		}
		StatusMessage = (CanApply ? LocalizationService.GetString("SteamOptimizationPendingChanges") : LocalizationService.GetString("SteamOptimizationNoChanges"));
		RunActionString(new string[1] { "CanApply" });
		CommandManager.InvalidateRequerySuggested();
	}

	private Dictionary<string, Dictionary<string, ExistsModel>> ResolveDictionary(OptimalMode optimalMode)
	{
		Dictionary<string, Dictionary<string, ExistsModel>> dictionary = new Dictionary<string, Dictionary<string, ExistsModel>>(StringComparer.OrdinalIgnoreCase);
		foreach (BoosterX.Modules.Common.Utils.GameFinder.DescriptionModel setting in Settings)
		{
			Dictionary<string, ExistsModel> dictionary2 = new Dictionary<string, ExistsModel>(StringComparer.OrdinalIgnoreCase);
			if (setting.GetMaterialIconKindManager().GetBoosterXOptionKind31() != 0)
			{
				if (_accountSelectionVisibility.GetDictionary2().TryGetValue(setting.GetMaterialIconKindManager().GetText(), out var value))
				{
					ExistsModel existsModel = (setting.GetMaterialIconKindManager().Validate4() ? ResolveExistsModel(setting.GetMaterialIconKindManager(), optimalMode, value) : value);
					dictionary2["@global"] = existsModel.CreateExistsModel();
				}
				dictionary[setting.GetMaterialIconKindManager().GetText()] = dictionary2;
				continue;
			}
			foreach (DictionaryManager6 item in _accountSelectionVisibility.GetList())
			{
				if (item.GetDictionary2().TryGetValue(setting.GetMaterialIconKindManager().GetText(), out var value2))
				{
					ExistsModel existsModel2 = value2;
					if (setting.GetMaterialIconKindManager().Validate4())
					{
						existsModel2 = ResolveExistsModel(setting.GetMaterialIconKindManager(), optimalMode, value2);
					}
					dictionary2[item.GetText()] = existsModel2.CreateExistsModel();
				}
			}
			dictionary[setting.GetMaterialIconKindManager().GetText()] = dictionary2;
		}
		return dictionary;
	}

	private void SetStatusMessage()
	{
		StatusMessage = (CanApply ? LocalizationService.GetString("SteamOptimizationPendingChanges") : LocalizationService.GetString("SteamOptimizationNoChanges"));
		RunActionString(new string[1] { "CanApply" });
		CommandManager.InvalidateRequerySuggested();
	}

	internal static ExistsModel ResolveExistsModel(MaterialIconKindManager materialIconKindManager, OptimalMode optimalMode, ExistsModel existsModel)
	{
		string value = optimalMode.ToString().ToLowerInvariant();
		if (!materialIconKindManager.ValidateString(value))
		{
			return existsModel;
		}
		ExistsModel existsModel2 = existsModel;
		if (optimalMode == OptimalMode.Default)
		{
			if (materialIconKindManager.Validate2() && !string.IsNullOrWhiteSpace(materialIconKindManager.GetText5()))
			{
				existsModel2 = materialIconKindManager.ResolveExistsModelString(materialIconKindManager.GetText5());
			}
			else if (materialIconKindManager.GetNullable3().HasValue)
			{
				existsModel2 = materialIconKindManager.ResolveExistsModel(materialIconKindManager.GetNullable3().Value);
			}
		}
		else if (materialIconKindManager.Validate2())
		{
			string value2 = ((optimalMode == OptimalMode.Optimal) ? materialIconKindManager.GetText6() : materialIconKindManager.GetText7());
			if (!string.IsNullOrWhiteSpace(value2))
			{
				existsModel2 = materialIconKindManager.ResolveExistsModelString(value2);
			}
		}
		else
		{
			bool? flag = ((optimalMode == OptimalMode.Optimal) ? materialIconKindManager.GetNullable() : materialIconKindManager.GetNullable2());
			if (flag.HasValue)
			{
				existsModel2 = materialIconKindManager.ResolveExistsModel(flag.Value);
			}
		}
		if (!Matches(materialIconKindManager, existsModel, existsModel2))
		{
			return existsModel2;
		}
		return existsModel;
	}

	private static bool Matches(MaterialIconKindManager materialIconKindManager, ExistsModel existsModel, ExistsModel existsModel2)
	{
		if (materialIconKindManager.Validate2())
		{
			if (materialIconKindManager.TryGetValueExistsModel(existsModel, out var text) && materialIconKindManager.TryGetValueExistsModel(existsModel2, out var text2))
			{
				return string.Equals(text, text2, StringComparison.Ordinal);
			}
			return false;
		}
		if (materialIconKindManager.TryGetValue(existsModel, out var flag) && materialIconKindManager.TryGetValue(existsModel2, out var flag2))
		{
			return flag == flag2;
		}
		return false;
	}

	private async Task ApplyAsync()
	{
		if (!CanApply)
		{
			StatusMessage = LocalizationService.GetString("SteamOptimizationNoChanges");
			return;
		}
		if (BoosterX.Modules.Common.Utils.GameFinder.SteamService.Validate())
		{
			StatusMessage = LocalizationService.GetString("SteamOptimizationCloseSteam");
			return;
		}
		IsBusy = true;
		try
		{
			StatusMessage = LocalizationService.GetString("SteamOptimizationApplying");
			Dictionary<string, IReadOnlyDictionary<string, ExistsModel>> cache = ((IEnumerable<BoosterX.Modules.Common.Utils.GameFinder.DescriptionModel>)Settings).ToDictionary((Func<BoosterX.Modules.Common.Utils.GameFinder.DescriptionModel, string>)((BoosterX.Modules.Common.Utils.GameFinder.DescriptionModel descriptionMod9) => descriptionMod9.GetMaterialIconKindManager().GetText()), (Func<BoosterX.Modules.Common.Utils.GameFinder.DescriptionModel, IReadOnlyDictionary<string, ExistsModel>>)((BoosterX.Modules.Common.Utils.GameFinder.DescriptionModel descriptionMod10) => descriptionMod10.GetDictionary()), (IEqualityComparer<string>)StringComparer.OrdinalIgnoreCase);
			DictionaryEntry7 dictionaryEntry = await Task.Run(() => _steamService.ResolveDictionaryEntry7(_accountSelectionVisibility, cache));
			Int64Handler2Manager int64Handler2Manager = (_accountSelectionVisibility = await Task.Run((Func<Int64Handler2Manager>)GetInt64Handler2Manager));
			foreach (BoosterX.Modules.Common.Utils.GameFinder.DescriptionModel setting in Settings)
			{
				dictionaryEntry.GetDictionary().TryGetValue(setting.GetMaterialIconKindManager().GetText(), out var value);
				setting.CleanupResources(int64Handler2Manager, cache[setting.GetMaterialIconKindManager().GetText()], dictionaryEntry.GetHashSet().Contains(setting.GetMaterialIconKindManager().GetText()), value);
			}
			StatusMessage = ((!string.IsNullOrEmpty(dictionaryEntry.GetText())) ? LocalizationService.GetString(dictionaryEntry.GetText()) : (dictionaryEntry.Validate() ? LocalizationService.GetString("SteamOptimizationApplySuccess") : LocalizationService.GetString("SteamOptimizationPartialFailure")));
			RunActionString(new string[1] { "CanApply" });
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("Steam optimization apply failed.", exception);
			StatusMessage = LocalizationService.GetString("SteamOptimizationApplyFailed");
		}
		finally
		{
			IsBusy = false;
		}
	}

	private string GetText()
	{
		Int64Handler2Manager accountSelectionVisibility = _accountSelectionVisibility;
		if (accountSelectionVisibility == null || !(accountSelectionVisibility.GetInt64Handler2()?.Validate()).GetValueOrDefault())
		{
			return LocalizationService.GetString("SteamOptimizationNotFound");
		}
		if (!string.IsNullOrWhiteSpace(_accountSelectionVisibility.GetText()))
		{
			return LocalizationService.GetString(_accountSelectionVisibility.GetText());
		}
		if (_accountSelectionVisibility.GetList().Count == 0 && _accountSelectionVisibility.GetDictionary2().Count == 0)
		{
			return LocalizationService.GetString("SteamOptimizationNoAccounts");
		}
		if (_accountSelectionVisibility.GetList().Any((DictionaryManager6 dictionaryMana11) => dictionaryMana11.GetText3() != null))
		{
			return LocalizationService.GetString("SteamOptimizationSomeAccountsUnavailable");
		}
		if (BoosterX.Modules.Common.Utils.GameFinder.SteamService.Validate())
		{
			return LocalizationService.GetString("SteamOptimizationCloseSteam");
		}
		return LocalizationService.GetString("SteamOptimizationReady");
	}

	private async void ExecuteApply(object value)
	{
		await ApplyAsync();
	}

	private bool CanExecuteApply(object value)
	{
		return CanApply;
	}

	private void ExecuteRefresh(object value)
	{
		Refresh();
	}

	private bool CanExecuteRefresh(object value)
	{
		return !IsBusy;
	}

	private void ExecuteDefault(object value)
	{
		Default(OptimalMode.Default);
	}

	private bool CanExecuteDefault(object value)
	{
		if (!IsBusy)
		{
			return Settings.Count > 0;
		}
		return false;
	}

	private void ExecuteOptimal(object value)
	{
		Default(OptimalMode.Optimal);
	}

	private bool CanExecuteOptimal(object value)
	{
		if (!IsBusy)
		{
			return Settings.Count > 0;
		}
		return false;
	}

	private void ExecuteMaximum(object value)
	{
		Default(OptimalMode.Maximum);
	}

	private bool CanExecuteMaximum(object value)
	{
		if (!IsBusy)
		{
			return Settings.Count > 0;
		}
		return false;
	}

	private bool ContainsItem(MaterialIconKindManager materialIconKindManager)
	{
		if (materialIconKindManager.Validate3())
		{
			if (materialIconKindManager.GetBoosterXOptionKind31() != 0)
			{
				return _accountSelectionVisibility.GetDictionary2().ContainsKey(materialIconKindManager.GetText());
			}
			return _accountSelectionVisibility.GetList().Any((DictionaryManager6 dictionaryMana17) => dictionaryMana17.GetDictionary2().ContainsKey(materialIconKindManager.GetText()));
		}
		return false;
	}

	private Int64Handler2Manager GetInt64Handler2Manager()
	{
		return _steamService.GetInt64Handler2Manager();
	}
}
