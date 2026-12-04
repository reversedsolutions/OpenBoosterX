using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using BoosterX.Core;

namespace BoosterX.Modules.Tweaking.Modules.Bios;

public sealed class BiostweakingViewModel : ObservableViewModelBase
{
	private readonly BiosService6 _biosService6;

	private bool _isBusy;

	public ObservableCollection<DisplayNameModel13> Definitions { get; }

	public RelayCommand ReloadCommand { get; }

	public RelayCommand ApplyRecommendedCommand { get; }

	public bool IsBusy
	{
		get
		{
			return _isBusy;
		}
		private set
		{
			if (SetProperty(ref _isBusy, value, "IsBusy", null, Array.Empty<string>()))
			{
				CommandManager.InvalidateRequerySuggested();
			}
		}
	}

	public BiostweakingViewModel(BiosService6 biosService6 = null)
	{
		_biosService6 = biosService6 ?? new BiosService6();
		Definitions = new ObservableCollection<DisplayNameModel13>();
		ReloadCommand = new RelayCommand(ExecuteReload, CanExecuteReload);
		ApplyRecommendedCommand = new RelayCommand(ExecuteApplyRecommended, CanExecuteApplyRecommended);
	}

	public Task ReloadAsync()
	{
		if (IsBusy)
		{
			return Task.CompletedTask;
		}
		IsBusy = true;
		try
		{
			IReadOnlyList<DisplayNameModel13> displayNameModel = _biosService6.GetDisplayNameModel13();
			Definitions.Clear();
			foreach (DisplayNameModel13 item in displayNameModel)
			{
				Definitions.Add(item);
			}
		}
		catch (Exception)
		{
		}
		finally
		{
			IsBusy = false;
		}
		return Task.CompletedTask;
	}

	public void RunActionString(string value, string text)
	{
		DisplayNameModel13 displayNameModel = _biosService6.ResolveDisplayNameModel13(value);
		if (displayNameModel != null)
		{
			IdModel idModel = new IdModel();
			idModel.Id = displayNameModel.Id;
			idModel.SetText(displayNameModel.BiosKey);
			idModel.SetTextString(text);
			IdModel idModel2 = idModel;
			if (_biosService6.TryGetValue(idModel2, out var _))
			{
				string value2 = FormatText(displayNameModel.Id);
				TweakQueueManager.GetInstance().ComputeString(value2, CreateBiosServiceNameModel, idModel2, flag3: true, flag4: true);
			}
		}
	}

	public void RunAction2(string value)
	{
		string value2 = FormatText(value);
		TweakQueueManager.GetInstance().ValidateString<BiosServiceNameModel>(value2);
	}

	private async Task ApplyRecommendedAsync()
	{
		if (IsBusy)
		{
			return;
		}
		IsBusy = true;
		try
		{
			if (Definitions.Count == 0)
			{
				await ReloadAsync();
			}
			foreach (DisplayNameModel13 item in Definitions.Where((DisplayNameModel13 displayNameMod7) => !string.IsNullOrWhiteSpace(displayNameMod7.RecommendedValue)))
			{
				RunActionString(item.Id, item.RecommendedValue);
			}
		}
		finally
		{
			IsBusy = false;
		}
	}

	private static string FormatText(string value)
	{
		return "BIOS_SAFE::" + value;
	}

	private async void ExecuteReload(object value)
	{
		await ReloadAsync();
	}

	private bool CanExecuteReload(object value)
	{
		return !IsBusy;
	}

	private async void ExecuteApplyRecommended(object value)
	{
		await ApplyRecommendedAsync();
	}

	private bool CanExecuteApplyRecommended(object value)
	{
		return !IsBusy;
	}

	private BiosServiceNameModel CreateBiosServiceNameModel()
	{
		return new BiosServiceNameModel(_biosService6);
	}
}
