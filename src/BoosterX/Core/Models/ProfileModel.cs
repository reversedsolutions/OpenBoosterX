using System;
using System.Windows;

namespace BoosterX.Core;

internal sealed class ProfileModel : ObservableViewModelBase
{
	private readonly HistoryService2 _selectionBadge;

	private bool _isSelected;

	public HistoryService Profile { get; }

	public bool IsCurrent { get; }

	public string Identity
	{
		get
		{
			object obj;
			if (!IsCurrent)
			{
				HistoryService profile = Profile;
				if (profile != null)
				{
					obj = profile.GetText();
					if (obj != null)
					{
						goto IL_002a;
					}
				}
				return string.Empty;
			}
			obj = "current";
			goto IL_002a;
			IL_002a:
			return (string)obj;
		}
	}

	public DateTime CreationDate
	{
		get
		{
			if (!IsCurrent)
			{
				return Profile?.GetDateTime() ?? DateTime.MinValue;
			}
			return DateTime.MaxValue;
		}
	}

	public string DateCreated
	{
		get
		{
			string text;
			if (!IsCurrent)
			{
				HistoryService profile = Profile;
				if (profile != null)
				{
					text = profile.DateCreated;
					if (text != null)
					{
						goto IL_002f;
					}
				}
				return string.Empty;
			}
			text = LocalizationService.GetString("HistoryCapturedOnStart");
			goto IL_002f;
			IL_002f:
			return text;
		}
	}

	public bool CanSelect
	{
		get
		{
			if (!IsCurrent)
			{
				return Profile?.GetFlag() ?? false;
			}
			return true;
		}
	}

	public bool IsNameReadOnly
	{
		get
		{
			if (!IsCurrent)
			{
				return Profile?.IsNameReadOnly ?? true;
			}
			return true;
		}
	}

	public Visibility RenameVisibility
	{
		get
		{
			if (!IsNameReadOnly)
			{
				return Visibility.Visible;
			}
			return Visibility.Collapsed;
		}
	}

	public string ValidationText
	{
		get
		{
			if (!CanSelect)
			{
				return LocalizationService.GetString("HistoryCorruptedBackup");
			}
			return string.Empty;
		}
	}

	public string Name
	{
		get
		{
			string text;
			if (!IsCurrent)
			{
				HistoryService profile = Profile;
				if (profile != null)
				{
					text = profile.Name;
					if (text != null)
					{
						goto IL_002f;
					}
				}
				return string.Empty;
			}
			text = LocalizationService.GetString("HistoryCurrent");
			goto IL_002f;
			IL_002f:
			return text;
		}
		set
		{
			if (!IsCurrent && Profile != null)
			{
				Profile.Name = value;
				OnPropertyChanged("Name");
			}
		}
	}

	public bool IsSelected
	{
		get
		{
			return _isSelected;
		}
		private set
		{
			_isSelected = value;
			OnPropertyChanged("IsSelected");
			OnPropertyChanged("SelectionButtonText");
			OnPropertyChanged("SelectionBadge");
			OnPropertyChanged("SelectionBadgeVisibility");
		}
	}

	public string SelectionButtonText
	{
		get
		{
			if (!IsSelected)
			{
				return LocalizationService.GetString("HistoryAddToComparison");
			}
			return LocalizationService.GetString("HistoryRemoveFromComparison");
		}
	}

	public string SelectionBadge
	{
		get
		{
			if (!IsSelected)
			{
				return string.Empty;
			}
			return _selectionBadge.CalculateValue(this).ToString();
		}
	}

	public Visibility SelectionBadgeVisibility
	{
		get
		{
			if (!IsSelected)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public RelayCommand ToggleSelectionCommand => new RelayCommand(ExecuteToggleSelection, CanExecuteToggleSelection);

	public RelayCommand RenameCommand => new RelayCommand(ExecuteRename, CanExecuteRename);

	public ProfileModel(HistoryService2 historyService2, HistoryService historyService, bool flag2)
	{
		_selectionBadge = historyService2;
		Profile = historyService;
		IsCurrent = flag2;
	}

	internal bool Validate2()
	{
		return IsSelected;
	}

	internal void SetIsSelected(bool enabled)
	{
		IsSelected = enabled;
	}

	internal void RunAction2()
	{
		OnPropertyChanged("SelectionBadge");
		OnPropertyChanged("SelectionButtonText");
		OnPropertyChanged("SelectionBadgeVisibility");
	}

	private void ExecuteToggleSelection(object value)
	{
		_selectionBadge.ApplyProfileModel(this);
	}

	private bool CanExecuteToggleSelection(object value)
	{
		return CanSelect;
	}

	private void ExecuteRename(object value)
	{
		Profile?.Rename?.Execute(null);
	}

	private bool CanExecuteRename(object value)
	{
		return !IsNameReadOnly;
	}
}
