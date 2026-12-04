using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using BoosterX.Core;
using BoosterX.Modules.Common.Utils.UI;
using BoosterX.Modules.Settings;

namespace BoosterX.Modules.ParentalControl;

internal sealed class ParentalControlViewModel : ObservableViewModelBase
{
	private bool _isRemoveMode;

	private string _statusText;

	private SolidColorBrush _statusBrush = VisualUtils.mainColor;

	private bool _isBusy;

	public bool IsRemoveMode
	{
		get
		{
			return _isRemoveMode;
		}
		private set
		{
			if (_isRemoveMode != value)
			{
				_isRemoveMode = value;
				OnPropertyChanged("IsRemoveMode");
				OnPropertyChanged("SetupVisibility");
				OnPropertyChanged("RemoveVisibility");
				CommandManager.InvalidateRequerySuggested();
			}
		}
	}

	public Visibility SetupVisibility
	{
		get
		{
			if (!IsRemoveMode)
			{
				return Visibility.Visible;
			}
			return Visibility.Collapsed;
		}
	}

	public Visibility RemoveVisibility
	{
		get
		{
			if (!IsRemoveMode)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public string StatusText
	{
		get
		{
			return _statusText;
		}
		set
		{
			_statusText = value;
			OnPropertyChanged("StatusText");
		}
	}

	public SolidColorBrush StatusBrush
	{
		get
		{
			return _statusBrush;
		}
		set
		{
			_statusBrush = value;
			OnPropertyChanged("StatusBrush");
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
			if (_isBusy != value)
			{
				_isBusy = value;
				OnPropertyChanged("IsBusy");
				CommandManager.InvalidateRequerySuggested();
			}
		}
	}

	public string FirstPin { get; set; } = string.Empty;


	public string SecondPin { get; set; } = string.Empty;


	public RelayCommand SaveCommand { get; }

	public RelayCommand DeleteCommand { get; }

	public RelayCommand BackCommand { get; }

	public ParentalControlViewModel()
	{
		SaveCommand = new RelayCommand(ExecuteSave, CanExecuteSave);
		DeleteCommand = new RelayCommand(ExecuteDelete, CanExecuteDelete);
		BackCommand = new RelayCommand(ExecuteBack);
	}

	public void SetStatus(ParentalControlOption parentalControlOption)
	{
		IsRemoveMode = parentalControlOption == (ParentalControlOption)1;
		StatusText = string.Empty;
		StatusBrush = VisualUtils.mainColor;
		FirstPin = string.Empty;
		SecondPin = string.Empty;
		OnPropertyChanged("ApplyMode");
	}

	private async Task SaveAsync()
	{
		if (IsBusy)
		{
			return;
		}
		IsBusy = true;
		try
		{
			string firstPin = FirstPin;
			if (firstPin != null && firstPin.Length == 4)
			{
				string secondPin = SecondPin;
				if (secondPin != null && secondPin.Length == 4)
				{
					if (IsDigitsOnly(FirstPin) && IsDigitsOnly(SecondPin))
					{
						if (FirstPin != SecondPin)
						{
							ShowError("ParentalControlPinMismatch");
							return;
						}
						ParentalControlPinService.SavePin(FirstPin);
						StatusBrush = VisualUtils.greenColor;
						StatusText = LocalizationService.GetString("ParentalControlPinSaved");
						await Task.Delay(600);
						Back();
					}
					else
					{
						ShowError("ParentalControlPinDigitsError");
					}
					return;
				}
			}
			ShowError("ParentalControlPinLengthError");
		}
		finally
		{
			IsBusy = false;
		}
	}

	private async Task DeleteAsync()
	{
		if (IsBusy)
		{
			return;
		}
		IsBusy = true;
		try
		{
			ParentalControlPinService.RemovePin();
			StatusBrush = VisualUtils.greenColor;
			StatusText = LocalizationService.GetString("ParentalControlPinRemoved");
			await Task.Delay(600);
			Back();
		}
		finally
		{
			IsBusy = false;
		}
	}

	private void ShowError(string value)
	{
		StatusBrush = VisualUtils.redColor;
		StatusText = LocalizationService.GetString(value);
	}

	private static bool IsDigitsOnly(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return false;
		}
		int num = 0;
		while (true)
		{
			if (num < value.Length)
			{
				if (!char.IsDigit(value[num]))
				{
					break;
				}
				num++;
				continue;
			}
			return true;
		}
		return false;
	}

	private void Back()
	{
		NavigationService.GetInstance().Navigate<SettingsPage>(NavigationService.GetInstance().GetFrame(), flag: true);
	}

	private async void ExecuteSave(object value)
	{
		await SaveAsync();
	}

	private bool CanExecuteSave(object value)
	{
		if (!IsRemoveMode)
		{
			return !IsBusy;
		}
		return false;
	}

	private async void ExecuteDelete(object value)
	{
		await DeleteAsync();
	}

	private bool CanExecuteDelete(object value)
	{
		if (IsRemoveMode)
		{
			return !IsBusy;
		}
		return false;
	}

	private void ExecuteBack(object value)
	{
		Back();
	}
}
