using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using BoosterX.Core;
using BoosterX.UI;
using Microsoft.Win32;

namespace BoosterX.Modules.AppFeatures.Modules.Ifeo;

public sealed class IfeoViewModel : ObservableViewModelBase, IDisposable
{
	private readonly IReadOnlyListProvider3 _readOnlyListProvider3;

	private readonly CancellationTokenSource _cts = new CancellationTokenSource();

	private readonly Dispatcher _dispatcher;

	private string _statusMessage;

	private bool _isBusy;

	private ExecutableNameModel _executableNameModel;

	private ExecutableNameModel _executableNameModel2;

	private ExecutableNameModel _executableNameModel3;

	private ExecutableNameModel _executableNameModel4;

	public EntriesViewModel ListViewModel { get; }

	public GlobalFlagOptionsModel DetailViewModel { get; }

	public RelayCommand RefreshCommand { get; }

	public RelayCommand CreateCommand { get; }

	public RelayCommand DeleteCommand { get; }

	public RelayCommand ApplyCommand { get; }

	public RelayCommand OpenRegistryCommand { get; }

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

	public bool IsBusy
	{
		get
		{
			return _isBusy;
		}
		private set
		{
			SetProperty(ref _isBusy, value, "IsBusy", null, Array.Empty<string>());
		}
	}

	public IfeoViewModel(IReadOnlyListProvider3 readOnlyListProvider3)
	{
		_readOnlyListProvider3 = readOnlyListProvider3 ?? throw new ArgumentNullException("service");
		Application current = Application.Current;
		Dispatcher dispatcher;
		if (current != null)
		{
			dispatcher = current.Dispatcher;
			if (dispatcher != null)
			{
				goto IL_0043;
			}
		}
		dispatcher = Dispatcher.CurrentDispatcher;
		goto IL_0043;
		IL_0043:
		_dispatcher = dispatcher;
		_dispatcher.VerifyAccess();
		ListViewModel = new EntriesViewModel();
		DetailViewModel = new GlobalFlagOptionsModel();
		ListViewModel.Subscribe(RunAction2);
		DetailViewModel.PropertyChanged += OnPropertyChanged;
		DetailViewModel.Subscribe(ExecuteRefresh);
		RefreshCommand = new RelayCommand(RunAction5);
		CreateCommand = new RelayCommand(RunAction6, (object value43) => LicenseStateStore.IsProActive());
		DeleteCommand = new RelayCommand(ExecuteDelete, CanExecuteDelete);
		ApplyCommand = new RelayCommand(ExecuteApply, CanExecuteApply);
		OpenRegistryCommand = new RelayCommand(ExecuteOpenRegistry, CanExecuteOpenRegistry);
	}

	public async Task UpdateAsync3()
	{
		await UpdateUiAsync(SetIsBusy);
		try
		{
			IReadOnlyList<ExecutableNameModel> list = await _readOnlyListProvider3.ResolveReadOnlyListAsync(_cts.Token).ConfigureAwait(continueOnCapturedContext: false);
			await UpdateUiAsync(delegate
			{
				ListViewModel.ResetState(list);
				ExecutableNameModel executableNameModel = null;
				foreach (object item in ListViewModel.EntriesView)
				{
					if (item is ExecutableNameModel executableNameModel2)
					{
						executableNameModel = executableNameModel2;
						break;
					}
				}
				if (executableNameModel != null)
				{
					ListViewModel.SelectedEntry = executableNameModel;
				}
				else
				{
					DetailViewModel.RunAction2();
					RunAction4();
				}
				StatusMessage = string.Format(LocalizationService.GetString("IFEO_StatusLoaded"), list.Count);
			});
		}
		catch (Exception ex)
		{
			Exception exception = ex;
			await UpdateUiAsync2(() => StatusMessage = string.Format(LocalizationService.GetString("IFEO_StatusLoadError"), exception.Message));
		}
		finally
		{
			await UpdateUiAsync(SetIsBusy2);
		}
	}

	private async Task UpdateAsync4()
	{
		if (!LicenseStateStore.IsProActive())
		{
			StatusMessage = LocalizationService.GetString("prorequired");
			return;
		}
		try
		{
			ExecutableNameModel executableNameModel = new ExecutableNameModel
			{
				ExecutableName = LocalizationService.GetString("IFEO_NewExecutablePlaceholder"),
				IsFromWow6432Node = false,
				Mitigations = new DepEnableModel(),
				SilentExit = new IsEnabledModel(),
				PerfOptions = new CpuPriorityModel()
			};
			await UpdateUiAsync(delegate
			{
				ListViewModel.SelectedEntry = null;
				DetailViewModel.ApplyExecutableNameModel(executableNameModel, null, flag2: true);
				_executableNameModel = null;
				_executableNameModel2 = null;
				_executableNameModel3 = executableNameModel.GetExecutableNameModel();
				_executableNameModel4 = null;
				RunActionString(executableNameModel.ExecutableName);
				StatusMessage = LocalizationService.GetString("IFEO_FillParametersHint");
			});
		}
		catch (Exception ex)
		{
			Exception exception = ex;
			await UpdateUiAsync2(() => StatusMessage = string.Format(LocalizationService.GetString("IFEO_CreateError"), exception.Message));
		}
	}

	private async Task DeleteAsync(ExecutableNameModel executableNameModel)
	{
		if (executableNameModel == null)
		{
			return;
		}
		await UpdateUiAsync(delegate
		{
			IsBusy = true;
			DetailViewModel.IsBusy = true;
		});
		try
		{
			await _readOnlyListProvider3.UpdateAsync(executableNameModel.ExecutableName, executableNameModel.IsFromWow6432Node, _cts.Token).ConfigureAwait(continueOnCapturedContext: false);
			await UpdateUiAsync(delegate
			{
				ListViewModel.RemoveEntry(executableNameModel.ExecutableName, executableNameModel.IsFromWow6432Node);
				DetailViewModel.RunAction2();
				RunAction4();
				StatusMessage = LocalizationService.GetString("IFEO_EntryDeleted");
			});
		}
		catch (Exception ex)
		{
			Exception exception = ex;
			await UpdateUiAsync2(() => StatusMessage = string.Format(LocalizationService.GetString("IFEO_DeleteError"), exception.Message));
		}
		finally
		{
			await UpdateUiAsync(delegate
			{
				DetailViewModel.IsBusy = false;
				IsBusy = false;
			});
		}
	}

	private async Task ApplyAsync()
	{
		if (!LicenseStateStore.IsProActive())
		{
			StatusMessage = LocalizationService.GetString("prorequired");
			return;
		}
		ExecutableNameModel executableNameModel = await UpdateUiAsync2(() => DetailViewModel.GetExecutableNameModel());
		if (executableNameModel == null)
		{
			return;
		}
		if (!MatchPattern(executableNameModel.ExecutableName))
		{
			await UpdateUiAsync2(() => StatusMessage = LocalizationService.GetString("IFEO_CheckExecutableName"));
			return;
		}
		bool flag = await UpdateUiAsync2(() => !DetailViewModel.IsNewEntry && !string.Equals(executableNameModel.ExecutableName, DetailViewModel.OriginalExecutableName, StringComparison.OrdinalIgnoreCase));
		if (flag && await UpdateUiAsync2(() => ListViewModel.CreateExecutableNameModel(executableNameModel.ExecutableName, executableNameModel.IsFromWow6432Node) != null))
		{
			await UpdateUiAsync2(() => StatusMessage = LocalizationService.GetString("IFEO_NameExists"));
			return;
		}
		await UpdateUiAsync(delegate
		{
			IsBusy = true;
			DetailViewModel.IsBusy = true;
		});
		try
		{
			bool flag2 = await UpdateUiAsync2(() => DetailViewModel.IsNewEntry);
			string text = await UpdateUiAsync2(() => DetailViewModel.OriginalExecutableName);
			bool isEnabled = await UpdateUiAsync2(() => DetailViewModel.OriginalWowFlag);
			if (!flag2 && text != null)
			{
				await _readOnlyListProvider3.ResolveExecutableNameModelAsync(text, isEnabled, _cts.Token).ConfigureAwait(continueOnCapturedContext: false);
			}
			await _readOnlyListProvider3.ApplyExecutableNameModelAsync(executableNameModel, _cts.Token).ConfigureAwait(continueOnCapturedContext: false);
			if (flag && text != null)
			{
				await _readOnlyListProvider3.UpdateAsync(text, isEnabled, _cts.Token).ConfigureAwait(continueOnCapturedContext: false);
				await UpdateUiAsync(delegate
				{
					ListViewModel.RemoveEntry(text, isEnabled);
				});
			}
			await UpdateUiAsync(delegate
			{
				ListViewModel.AddEntryExecutableNameModel(executableNameModel);
				ListViewModel.SelectedEntry = ListViewModel.ResolveExecutableNameModel(executableNameModel.ExecutableName);
				DetailViewModel.SetIsNewEntry();
				ApplyExecutableNameModel2(executableNameModel);
				StatusMessage = LocalizationService.GetString("IFEO_ChangesApplied");
				CommandManager.InvalidateRequerySuggested();
			});
		}
		catch (Exception ex)
		{
			Exception exception = ex;
			await UpdateUiAsync2(() => StatusMessage = string.Format(LocalizationService.GetString("IFEO_ApplyError"), exception.Message));
		}
		finally
		{
			await UpdateUiAsync(delegate
			{
				DetailViewModel.IsBusy = false;
				IsBusy = false;
			});
		}
	}

	private void OpenRegistry()
	{
		_dispatcher.VerifyAccess();
		string registryPath = DetailViewModel.RegistryPath;
		if (string.IsNullOrWhiteSpace(registryPath))
		{
			StatusMessage = LocalizationService.GetString("IFEO_RegistryPathUndefined");
			return;
		}
		try
		{
			using RegistryKey registryKey = Registry.CurrentUser.CreateSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Applets\\Regedit");
			registryKey?.SetValue("LastKey", registryPath, RegistryValueKind.String);
			Process.Start(new ProcessStartInfo
			{
				FileName = "regedit.exe",
				UseShellExecute = true
			});
			StatusMessage = string.Format(LocalizationService.GetString("IFEO_OpeningRegistry"), registryPath);
		}
		catch (Exception ex)
		{
			StatusMessage = string.Format(LocalizationService.GetString("IFEO_RegistryOpenError"), ex.Message);
		}
	}

	private void RunAction2(object value, ExecutableNameModel executableNameModel)
	{
		_dispatcher.VerifyAccess();
		if (executableNameModel == null)
		{
			DetailViewModel.RunAction2();
			RunAction4();
		}
		else
		{
			ApplyExecutableNameModel(executableNameModel);
		}
		CommandManager.InvalidateRequerySuggested();
	}

	private void ApplyExecutableNameModel(ExecutableNameModel executableNameModel)
	{
		if (executableNameModel == null)
		{
			return;
		}
		ExecutableNameModel executableNameModel2 = ListViewModel.CreateExecutableNameModel(executableNameModel.ExecutableName, flag: false);
		ExecutableNameModel executableNameModel3 = ListViewModel.CreateExecutableNameModel(executableNameModel.ExecutableName, flag: true);
		_executableNameModel = executableNameModel2?.GetExecutableNameModel();
		_executableNameModel2 = executableNameModel3?.GetExecutableNameModel();
		_executableNameModel3 = _executableNameModel?.GetExecutableNameModel();
		_executableNameModel4 = _executableNameModel2?.GetExecutableNameModel();
		bool flag;
		if (!(flag = executableNameModel.IsFromWow6432Node) && _executableNameModel3 == null && _executableNameModel4 != null)
		{
			flag = true;
		}
		ExecutableNameModel executableNameModel4 = (flag ? _executableNameModel4 : _executableNameModel3);
		ExecutableNameModel executableNameModel5 = (flag ? _executableNameModel2 : _executableNameModel);
		if (executableNameModel4 == null)
		{
			executableNameModel4 = ResolveExecutableNameModel(executableNameModel.ExecutableName, flag);
			if (flag)
			{
				_executableNameModel4 = executableNameModel4;
			}
			else
			{
				_executableNameModel3 = executableNameModel4;
			}
		}
		RunActionString(executableNameModel.ExecutableName);
		DetailViewModel.ApplyExecutableNameModel(executableNameModel4, executableNameModel5, executableNameModel5 == null);
	}

	private void ExecuteRefresh(object value, bool flag)
	{
		_dispatcher.VerifyAccess();
		RunAction3();
		ExecutableNameModel editableEntry = DetailViewModel.EditableEntry;
		string text;
		if (editableEntry != null)
		{
			text = editableEntry.ExecutableName;
			if (text != null)
			{
				goto IL_005d;
			}
		}
		ExecutableNameModel executableNameModel = _executableNameModel3;
		if (executableNameModel != null)
		{
			text = executableNameModel.ExecutableName;
			if (text != null)
			{
				goto IL_005d;
			}
		}
		ExecutableNameModel executableNameModel2 = _executableNameModel4;
		if (executableNameModel2 != null)
		{
			text = executableNameModel2.ExecutableName;
			if (text != null)
			{
				goto IL_005d;
			}
		}
		text = string.Empty;
		goto IL_005d;
		IL_005d:
		string value2 = text;
		RunActionString(value2);
		ExecutableNameModel executableNameModel3 = (flag ? _executableNameModel4 : _executableNameModel3);
		ExecutableNameModel executableNameModel4 = (flag ? _executableNameModel2 : _executableNameModel);
		if (executableNameModel3 == null)
		{
			executableNameModel3 = ResolveExecutableNameModel(value2, flag);
			if (flag)
			{
				_executableNameModel4 = executableNameModel3;
			}
			else
			{
				_executableNameModel3 = executableNameModel3;
			}
		}
		DetailViewModel.ApplyExecutableNameModel(executableNameModel3, executableNameModel4, executableNameModel4 == null);
	}

	private void RunAction3()
	{
		ExecutableNameModel executableNameModel = DetailViewModel.GetExecutableNameModel();
		if (executableNameModel != null)
		{
			if (executableNameModel.IsFromWow6432Node)
			{
				_executableNameModel4 = executableNameModel;
			}
			else
			{
				_executableNameModel3 = executableNameModel;
			}
			RunActionString(executableNameModel.ExecutableName);
		}
	}

	private void RunActionString(string value)
	{
		if (_executableNameModel3 != null)
		{
			_executableNameModel3.ExecutableName = value;
			_executableNameModel3.IsFromWow6432Node = false;
		}
		if (_executableNameModel4 != null)
		{
			_executableNameModel4.ExecutableName = value;
			_executableNameModel4.IsFromWow6432Node = true;
		}
	}

	private static ExecutableNameModel ResolveExecutableNameModel(string value, bool flag)
	{
		return new ExecutableNameModel
		{
			ExecutableName = (value ?? string.Empty),
			IsFromWow6432Node = flag,
			Mitigations = new DepEnableModel(),
			SilentExit = new IsEnabledModel(),
			PerfOptions = new CpuPriorityModel()
		};
	}

	private void RunAction4()
	{
		_executableNameModel = null;
		_executableNameModel2 = null;
		_executableNameModel3 = null;
		_executableNameModel4 = null;
	}

	private void ApplyExecutableNameModel2(ExecutableNameModel executableNameModel)
	{
		if (executableNameModel != null)
		{
			ExecutableNameModel executableNameModel2 = executableNameModel.GetExecutableNameModel();
			ExecutableNameModel executableNameModel3 = executableNameModel.GetExecutableNameModel();
			if (executableNameModel.IsFromWow6432Node)
			{
				_executableNameModel2 = executableNameModel2;
				_executableNameModel4 = executableNameModel3;
			}
			else
			{
				_executableNameModel = executableNameModel2;
				_executableNameModel3 = executableNameModel3;
			}
			RunActionString(executableNameModel.ExecutableName);
		}
	}

	private void OnPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "HasEntry" || e.PropertyName == "IsDirty")
		{
			_dispatcher.Invoke(delegate
			{
				CommandManager.InvalidateRequerySuggested();
			});
		}
	}

	private static bool MatchPattern(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return false;
		}
		if (!value.Contains("\\") && !value.Contains("/"))
		{
			return Regex.IsMatch(value, "^[A-Za-z0-9_.-]+\\.exe$", RegexOptions.IgnoreCase);
		}
		return false;
	}

	private Task UpdateUiAsync(Action callback)
	{
		return _dispatcher.InvokeAsync(callback, DispatcherPriority.Send).Task;
	}

	private Task<T> UpdateUiAsync2<T>(Func<T> selector)
	{
		return _dispatcher.InvokeAsync(selector, DispatcherPriority.Send).Task;
	}

	public void Dispose()
	{
		_cts.Cancel();
		_cts.Dispose();
	}

	void IDisposable.Dispose()
	{

		this.Dispose();
	}

	private async void RunAction5(object value)
	{
		await UpdateAsync3();
	}

	private async void RunAction6(object value)
	{
		await UpdateAsync4();
	}

	private async void ExecuteDelete(object value)
	{
		await DeleteAsync((value as ExecutableNameModel) ?? ListViewModel.SelectedEntry);
	}

	private bool CanExecuteDelete(object value)
	{
		if (!(value is ExecutableNameModel))
		{
			return ListViewModel.SelectedEntry != null;
		}
		return true;
	}

	private async void ExecuteApply(object value)
	{
		await ApplyAsync();
	}

	private bool CanExecuteApply(object value)
	{
		if (LicenseStateStore.IsProActive())
		{
			return DetailViewModel.HasEntry;
		}
		return false;
	}

	private void ExecuteOpenRegistry(object value)
	{
		OpenRegistry();
	}

	private bool CanExecuteOpenRegistry(object value)
	{
		return DetailViewModel.HasEntry;
	}

	private void SetIsBusy()
	{
		IsBusy = true;
		DetailViewModel.IsBusy = true;
	}

	private void SetIsBusy2()
	{
		DetailViewModel.IsBusy = false;
		IsBusy = false;
	}
}
